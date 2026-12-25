using Meezan.Application.Common.Models;
using Meezan.Application.Features.DataSources.Common.Helpers;
using Meezan.Domain.Entities.Funds;
using Meezan.Domain.Enums.Funds;
using Meezan.Domain.Services.Funds;
using Meezan.Infrastructure.Persistence.Mongo;
using Meezan.Infrastructure.Persistence.Mongo.Documents;
using Meezan.Infrastructure.Persistence.Sql;
using Meezan.Seed.Reference;
using Microsoft.EntityFrameworkCore;
using MongoDB.Driver;
using System.Text.Json;

namespace Meezan.Seed.Market;

internal sealed class FundSeeder(MeezanDbContext sql, MeezanMongoContext mongo, PriceSeriesStore prices, SourceFiles files, SeedLog log, DateTime now)
{
    /// <summary>Files that hold another firm's logo, so the first letter is shown until they are replaced.</summary>
    private static readonly HashSet<string> WrongLogos = ["/logos/managers/hc.png", "/logos/managers/acumen.png", "/logos/managers/bfi.png", "/logos/managers/aem.png", "/logos/banks/nasser.png"];

    /// <summary>The source mixes prices in pounds and in piasters for these.</summary>
    private static readonly HashSet<string> MixedUnits = ["HEF", "HFU", "HGF", "HSE", "HMM", "ZST"];

    /// <summary>Types whose price never moves more than a little in a day.</summary>
    private static readonly string[] SteadyCategories = ["money-market", "fixed-income-egp", "fixed-income-usd", "fixed-income-eur", "sukuk"];

    /// <summary>Equity funds without a class wait here for a person.</summary>
    private const string Unsorted = "equity";
    private const string PassiveGroup = "equity-passive";

    /// <summary>The index behind a class of the source. The first five are the leaves of the passive funds; the last is an active fund that tries to beat its index.</summary>
    private static readonly Dictionary<string, string> IndexOfClass = new()
    {
        ["index-egx30"] = "EGX30",
        ["index-egx33"] = "EGX33",
        ["index-egx35"] = "EGX35-LV",
        ["index-egx70"] = "EGX70",
        ["index-egx100"] = "EGX100",
        ["tracks-egx33"] = "EGX33",
    };

    /// <param name="onlyAdded">Only the funds of added-funds.json, over a database that already has the others.</param>
    public async Task RunAsync(bool onlyAdded, CancellationToken cancellationToken)
    {
        var added = files.Repository("backend", "data", "seed", "added-funds.json").Items("funds");
        var sources = (onlyAdded ? [] : files.Folder("fd").Select(x => x.Data)).Concat(added).DistinctBy(x => x.RequiredText("code")).ToList();
        var names = files.Repository("backend", "data", "seed", "display-names.json").Items("funds").ToDictionary(x => x.RequiredText("code"));
        var logos = files.Repository("web", "src", "data", "fund-display-meta.json").GetProperty("funds");
        var categories = await MapCategoriesAsync(cancellationToken);
        var indices = await sql.Indices.ToDictionaryAsync(x => x.Code, x => x.Id, cancellationToken);
        var managers = await SeedManagersAsync(sources, cancellationToken);
        var known = await sql.Funds.Include(x => x.Performance).Include(x => x.Category).ToDictionaryAsync(x => x.Code, cancellationToken);
        var gap = FundPriceGap.Read(files.Root);
        var points = 0;

        foreach (var data in sources)
        {
            var code = data.RequiredText("code");
            if (!known.TryGetValue(code, out var fund))
            {
                fund = known[code] = new Fund { Code = code, OfficialNameAr = "", IsActive = data.Flag("isListed") != false };
                sql.Add(fund);
            }

            var leaf = data.Text("classificationSlug") ?? data.Text("typeSlug");
            int? category = data.Text("category") is { } own ? IdOf(own) : leaf is null ? null : categories[leaf];
            fund.AssetManagerId = managers[data.RequiredText("assetManagerCode")];
            FillFund(fund, data, names.GetValueOrDefault(code), data.Text("logo") ?? (data.Text("slug") is { } slug ? logos.Find(slug)?.Text("logoPath") : null), leaf, indices);
            if (category is { } place) FundPlacement.Place(fund, place, leaf is null || data.Text("classificationSource") == "Manual", now);
            var history = CleanHistory(fund, data, category is { } kind && SteadyCategories.Contains(_slugs[kind]));
            history = FundPrices.WithNewer(history, await prices.ReadAsync(PriceSeriesKind.Fund, code, DateOnly.MinValue, DateOnly.MaxValue, cancellationToken));
            history = gap.Fill(code, history);
            if (history.Count > 0) FillPerformance(fund, data, history);
            await mongo.PriceSeries.DeleteManyAsync(x => x.Kind == "fund" && x.Code == code, cancellationToken);
            await prices.UpsertAsync(PriceSeriesKind.Fund, code, history, cancellationToken);
            points += history.Count;
        }

        if (!onlyAdded)
        {
            PlaceChosen(known);
            DividePassive(known.Values, categories, indices);
        }

        await sql.SaveChangesAsync(cancellationToken);
        await WriteDetailsAsync(sources, files.Repository("backend", "data", "seed", "fund-policies.json").Items("funds").ToDictionary(x => x.RequiredText("code")), cancellationToken);
        log.Count("asset managers", managers.Count);
        log.Count("funds", known.Count);
        log.Count("funds shariah", known.Values.Count(x => x.IsShariah));
        log.Count("fund price days", points);
        log.Count("fund returns 1Y, ours", known.Values.Count(x => x.Performance?.Return1YSource == ReturnSource.History));
        log.Count("fund returns 1Y, provider", known.Values.Count(x => x.Performance?.Return1YSource == ReturnSource.Provider));
    }

    private readonly Dictionary<int, string> _slugs = [];

    private int IdOf(string slug) => _slugs.Single(x => x.Value == slug).Key;

    /// <summary>From the class names of the source to the node of our tree.</summary>
    private async Task<IReadOnlyDictionary<string, int>> MapCategoriesAsync(CancellationToken cancellationToken)
    {
        var ids = await sql.FundCategories.ToDictionaryAsync(x => x.Slug, x => x.Id, cancellationToken);
        foreach (var (slug, id) in ids) _slugs[id] = slug;
        return FundCategoryMap.Create(ids);
    }

    private async Task<Dictionary<string, int>> SeedManagersAsync(List<JsonElement> sources, CancellationToken cancellationToken)
    {
        var known = await sql.AssetManagers.ToDictionaryAsync(x => x.Code, cancellationToken);
        foreach (var data in sources.DistinctBy(x => x.RequiredText("assetManagerCode")))
        {
            var code = data.RequiredText("assetManagerCode");
            if (!known.TryGetValue(code, out var manager))
            {
                manager = known[code] = new AssetManager { Code = code, NameAr = "", NameEn = "" };
                sql.Add(manager);
            }

            (manager.NameAr, manager.NameEn) = (data.RequiredText("assetManagerName"), data.Text("assetManagerNameEn") ?? code);
        }

        await sql.SaveChangesAsync(cancellationToken);
        return known.ToDictionary(x => x.Key, x => x.Value.Id);
    }

    private void FillFund(Fund fund, JsonElement data, JsonElement name, string? logo, string? leaf, Dictionary<string, int> indices)
    {
        (fund.OfficialNameAr, fund.OfficialNameEn) = (data.RequiredText("nameAr"), data.Text("nameEn"));
        (fund.DisplayName, fund.DisplayNameEn) = (name.Text("displayName"), name.Text("displayNameEn"));
        fund.Currency = data.RequiredText("currency");
        fund.RiskLevel = (byte?)data.Number("riskLevel");
        fund.ManagementFeePct = data.Number("managementFee") is > 0 and var fee ? fee : null;
        (fund.MinimumAr, fund.MinimumEn) = MinimumInvestment.Read(data.Text("minimumInvestment"), fund.Currency);
        fund.InceptionOn = data.Day("inceptionDate");
        fund.TracksIndexId = leaf is not null && IndexOfClass.TryGetValue(leaf, out var index) ? indices[index] : null;

        var isShariah = data.Flag("isIslamic") == true;
        if (!isShariah && fund.TracksIndexId == indices["EGX33"])
        {
            isShariah = true;
            log.Reject($"Fund {fund.Code}: follows EGX 33 but the source says it is not Shariah; stored as Shariah.");
        }

        fund.IsShariah = isShariah;
        fund.Logo = logo is not null && !WrongLogos.Contains(logo) && files.IsPublicFile(logo) ? logo : null;
    }

    /// <summary>The owner's choices from reference.json. Any other fund without a class is named, never guessed.</summary>
    private void PlaceChosen(Dictionary<string, Fund> funds)
    {
        var unsorted = IdOf(Unsorted);
        foreach (var (code, categoryId) in FundCategoryMap.OwnerChoices(_slugs.ToDictionary(x => x.Value, x => x.Key)))
        {
            if (funds.TryGetValue(code, out var fund)) FundPlacement.Choose(fund, categoryId, unsorted, now);
        }

        foreach (var fund in funds.Values.Where(x => x.Category?.FundCategoryId == unsorted)) log.Reject($"Fund {fund.Code}: an equity fund without a class, so no list under stocks shows it. Give it a class in admin.");
    }

    /// <summary>Every fund of the database, also the ones that arrived after the files were taken.</summary>
    private void DividePassive(IEnumerable<Fund> funds, IReadOnlyDictionary<string, int> categories, Dictionary<string, int> indices)
    {
        var group = IdOf(PassiveGroup);
        var leaves = IndexOfClass.Where(x => x.Key.StartsWith("index-", StringComparison.Ordinal)).ToDictionary(x => indices[x.Value], x => categories[x.Key]);
        foreach (var fund in funds.Where(x => !FundPlacement.Divide(x, group, leaves))) log.Reject($"Fund {fund.Code}: passive without a known index, so no index list shows it. Give it an index in admin.");
    }

    private void FillPerformance(Fund fund, JsonElement data, List<PricePoint> history)
    {
        var analysis = data.Find("analysis") ?? default;
        var numbers = fund.Performance ??= new FundPerformance();
        (numbers.Return1Y, numbers.Return3Y, numbers.Size) = (data.Number("return1Y"), data.Number("return3Y"), data.Number("aum") is > 0 and var size ? size : null);
        (numbers.Return1YSource, numbers.Return3YSource) = (Provided(numbers.Return1Y), Provided(numbers.Return3Y));
        (numbers.Volatility, numbers.MaxDrawdown, numbers.Consistency) = (analysis.Number("volatility"), analysis.Number("maxDrawdown"), analysis.Number("consistency"));
        FundNumbers.Refresh(numbers, [.. history.Select(x => x.Day)], [.. history.Select(x => x.Price)], now, fund.InceptionOn);

        static ReturnSource? Provided(decimal? value) => value is null ? null : ReturnSource.Provider;
    }

    private List<PricePoint> CleanHistory(Fund fund, JsonElement data, bool isSteady)
    {
        var raw = data.Items("priceHistory").Select(x => new PricePoint(x.Day("date")!.Value, x.Number("price")!.Value)).OrderBy(x => x.Day).ToList();
        if (raw.Count == 0) return raw;
        return FundPrices.Clean(raw, data.Number("currentPrice") ?? raw[^1].Price, MixedUnits.Contains(fund.Code), isSteady, reason => log.Reject($"Fund {fund.Code}: {reason}"));
    }

    private async Task WriteDetailsAsync(List<JsonElement> sources, Dictionary<string, JsonElement> policies, CancellationToken cancellationToken)
    {
        var writes = sources.Select(data =>
        {
            var analysis = data.Find("analysis") is { ValueKind: JsonValueKind.Object } found ? found : (JsonElement?)null;
            var policy = policies.GetValueOrDefault(data.RequiredText("code"));
            var (aboutAr, aboutEn) = (policy.Text("aboutAr"), policy.Text("aboutEn"));
            var document = new FundDetailsDocument
            {
                Id = data.RequiredText("code"),
                DescriptionAr = aboutAr ?? data.Text("descriptionAr"),
                DescriptionEn = aboutEn ?? data.Text("descriptionEn"),
                IsWrittenByHand = aboutAr is not null,
                Limits = [.. policy.Items("limits").Select(x => new FundLimit { NameAr = x.RequiredText("nameAr"), NameEn = x.RequiredText("nameEn"), Min = x.Double("min") ?? 0, Max = x.Double("max") ?? 100, IsDefensive = x.Flag("isDefensive") == true, NoteAr = x.Text("noteAr"), NoteEn = x.Text("noteEn") })],
                Rules = [.. policy.Items("rulesAr").Zip(policy.Items("rulesEn"), (ar, en) => new FundRule { Ar = ar.GetString()!, En = en.GetString()! })],
                Papers = [.. policy.Items("documents").Select(x => new FundPaper { Url = x.RequiredText("url"), NameAr = x.Text("nameAr"), NameEn = x.Text("nameEn") })],
                Similar = [.. data.Items("similarFunds").Select(x => x.Text("code")).OfType<string>()],
                UpdatedAt = data.Time("lastSyncedAt") ?? now,
                Analysis = analysis is not { } a ? null : new FundAnalysis
                {
                    Performance = a.Double("performanceScore"),
                    Risk = a.Double("riskScore"),
                    Cost = a.Double("costScore"),
                    Stability = a.Double("stabilityScore"),
                    Total = a.Double("totalScore"),
                    Cagr = a.Double("cagr"),
                    Sharpe = a.Double("sharpeRatio")
                }
            };
            return new ReplaceOneModel<FundDetailsDocument>(Builders<FundDetailsDocument>.Filter.Eq(x => x.Id, document.Id), document) { IsUpsert = true };
        }).ToList();
        await mongo.FundDetails.BulkWriteAsync(writes, cancellationToken: cancellationToken);
        log.Count("fund details", writes.Count);
        log.Count("funds with limits", policies.Values.Count(x => x.Items("limits").Any()));
    }
}
