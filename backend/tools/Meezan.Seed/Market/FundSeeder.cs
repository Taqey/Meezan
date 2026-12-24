using System.Text.Json;
using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Application.V1.Admin.Sync.Helpers;
using Meezan.Domain.Market;
using Meezan.Infrastructure.NoSqlV1;
using Meezan.Infrastructure.NoSqlV1.Documents;
using Meezan.Infrastructure.Persistence.Sql;
using Microsoft.EntityFrameworkCore;
using MongoDB.Driver;

namespace Meezan.Seed.Market;

internal sealed class FundSeeder(MeezanDbContext sql, MeezanMongoContext mongo, IPriceSeriesWriter prices, SourceFiles files, SeedLog log, DateTime now)
{
    /// <summary>Files that hold another firm's logo, so the first letter is shown until they are replaced.</summary>
    private static readonly HashSet<string> WrongLogos = ["/logos/managers/hc.png", "/logos/managers/acumen.png", "/logos/managers/bfi.png", "/logos/managers/aem.png", "/logos/banks/nasser.png"];

    /// <summary>The source mixes prices in pounds and in piasters for these.</summary>
    private static readonly HashSet<string> MixedUnits = ["HEF", "HFU", "HGF", "HSE", "HMM", "ZST"];

    /// <summary>Types whose price never moves more than a little in a day.</summary>
    private static readonly string[] SteadyCategories = ["money-market", "fixed-income-egp", "fixed-income-usd", "fixed-income-eur"];

    private static readonly DateOnly DownloadedOn = new(2026, 12, 23);

    public async Task RunAsync(CancellationToken cancellationToken)
    {
        var sources = files.Folder("fd").Select(x => x.Data).ToList();
        var names = files.Repository("backend", "data", "seed", "display-names.json").Items("funds").ToDictionary(x => x.RequiredText("code"));
        var logos = files.Repository("web", "src", "data", "fund-display-meta.json").GetProperty("funds");
        var categories = await MapCategoriesAsync(cancellationToken);
        var indices = await sql.Indices.ToDictionaryAsync(x => x.Code, x => x.Id, cancellationToken);
        var managers = await SeedManagersAsync(sources, cancellationToken);
        var known = await sql.Funds.Include(x => x.Performance).Include(x => x.Category).ToDictionaryAsync(x => x.Code, cancellationToken);
        var points = 0;

        foreach (var data in sources)
        {
            var code = data.RequiredText("code");
            if (!known.TryGetValue(code, out var fund))
            {
                fund = known[code] = new Fund { Code = code, OfficialNameAr = "" };
                sql.Add(fund);
            }

            var leaf = data.Text("classificationSlug") ?? data.RequiredText("typeSlug");
            fund.AssetManagerId = managers[data.RequiredText("assetManagerCode")];
            FillFund(fund, data, names.GetValueOrDefault(code), logos.Find(data.RequiredText("slug")), leaf, indices);
            FillCategory(fund, categories[leaf], data.Text("classificationSource") == "Manual");
            var history = CleanHistory(fund, data, SteadyCategories.Contains(SlugOf(categories, leaf)));
            FillPerformance(fund, data, history[^1].Day);
            await prices.UpsertAsync(PriceSeriesKind.Fund, code, history, cancellationToken);
            points += history.Count;
        }

        await sql.SaveChangesAsync(cancellationToken);
        await WriteDetailsAsync(sources, cancellationToken);
        log.Count("asset managers", managers.Count);
        log.Count("funds", known.Count);
        log.Count("funds shariah", known.Values.Count(x => x.IsShariah));
        log.Count("fund price days", points);
    }

    private readonly Dictionary<int, string> _slugs = [];

    private string SlugOf(Dictionary<string, int> categories, string leaf) => _slugs[categories[leaf]];

    /// <summary>From the class names of the source to the node of our tree.</summary>
    private async Task<Dictionary<string, int>> MapCategoriesAsync(CancellationToken cancellationToken)
    {
        var ids = await sql.FundCategories.ToDictionaryAsync(x => x.Slug, x => x.Id, cancellationToken);
        foreach (var (slug, id) in ids) _slugs[id] = slug;
        var map = new Dictionary<string, int>();
        Walk(files.Repository("backend", "tools", "Meezan.Seed", "Data", "reference.json").Items("fundCategories"));
        return map;

        void Walk(IEnumerable<JsonElement> level)
        {
            foreach (var node in level)
            {
                foreach (var source in node.Items("sourceSlugs")) map[source.GetString()!] = ids[node.RequiredText("slug")];
                Walk(node.Items("children"));
            }
        }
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

    private void FillFund(Fund fund, JsonElement data, JsonElement name, JsonElement? logo, string leaf, Dictionary<string, int> indices)
    {
        (fund.OfficialNameAr, fund.OfficialNameEn) = (data.RequiredText("nameAr"), data.Text("nameEn"));
        (fund.DisplayName, fund.DisplayNameEn) = (name.Text("displayName"), name.Text("displayNameEn"));
        fund.Currency = data.RequiredText("currency");
        fund.RiskLevel = (byte?)data.Number("riskLevel");
        fund.ManagementFeePct = data.Number("managementFee") is > 0 and var fee ? fee : null;
        (fund.MinimumAr, fund.MinimumEn) = MinimumInvestment.Read(data.Text("minimumInvestment"), fund.Currency);
        fund.InceptionOn = data.Day("inceptionDate");
        fund.TracksIndexId = leaf switch
        {
            "index-egx33" or "tracks-egx33" => indices["EGX33"],
            "index-egx30" => indices["EGX30"],
            "index-egx35" => indices["EGX35-LV"],
            "index-egx70" => indices["EGX70"],
            "index-egx100" => indices["EGX100"],
            _ => null
        };

        var isShariah = data.Flag("isIslamic") == true;
        if (!isShariah && fund.TracksIndexId == indices["EGX33"])
        {
            isShariah = true;
            log.Reject($"Fund {fund.Code}: follows EGX 33 but the source says it is not Shariah; stored as Shariah.");
        }

        fund.IsShariah = isShariah;
        var path = logo?.Text("logoPath");
        fund.Logo = path is not null && !WrongLogos.Contains(path) && files.IsPublicFile(path) ? path : null;
    }

    private void FillCategory(Fund fund, int categoryId, bool byHand)
    {
        fund.Category ??= new FundCategoryAssignment { AssignedAt = now };
        fund.Category.FundCategoryId = categoryId;
        fund.Category.Origin = byHand ? AssignmentOrigin.Manual : AssignmentOrigin.Auto;
    }

    private void FillPerformance(Fund fund, JsonElement data, DateOnly pricedOn)
    {
        var analysis = data.Find("analysis") ?? default;
        fund.Performance ??= new FundPerformance();
        var numbers = fund.Performance;
        (numbers.Price, numbers.ChangePct, numbers.PriceOn, numbers.UpdatedAt) = (data.Number("currentPrice")!.Value, data.Number("dailyChange"), pricedOn, now);
        (numbers.Return1M, numbers.Return3M, numbers.Return6M) = (data.Number("return1M"), data.Number("return3M"), data.Number("return6M"));
        (numbers.Return1Y, numbers.Return3Y, numbers.Size) = (data.Number("return1Y"), data.Number("return3Y"), data.Number("aum") is > 0 and var size ? size : null);
        (numbers.Volatility, numbers.MaxDrawdown) = (analysis.Number("volatility"), analysis.Number("maxDrawdown"));
        (numbers.Consistency, numbers.Score) = (analysis.Number("consistency"), analysis.Number("totalScore") ?? data.Number("totalScore"));
    }

    private List<PricePoint> CleanHistory(Fund fund, JsonElement data, bool isSteady)
    {
        var current = data.Number("currentPrice")!.Value;
        var raw = data.Items("priceHistory").Select(x => new PricePoint(x.Day("date")!.Value, x.Number("price")!.Value)).OrderBy(x => x.Day).ToList();

        // The price the API served on the day of the download, when it is newer than the last one in the history.
        if (raw[^1].Price != current && raw[^1].Day < DownloadedOn) raw.Add(new PricePoint(DownloadedOn, current));
        if (MixedUnits.Contains(fund.Code)) raw = PriceCleaner.FixUnits(raw, current, reason => log.Reject($"Fund {fund.Code}: {reason}"));
        var clean = PriceCleaner.DropSpikes(raw, isSteady ? PriceCleaner.SteadyLimit : PriceCleaner.MovingLimit, reason => log.Reject($"Fund {fund.Code}: {reason}"));
        PriceCleaner.ReportUnexplained(clean, PriceCleaner.MovingLimit, reason => log.Reject($"Fund {fund.Code}: {reason}"));
        return clean;
    }

    private async Task WriteDetailsAsync(List<JsonElement> sources, CancellationToken cancellationToken)
    {
        var writes = sources.Select(data =>
        {
            var analysis = data.Find("analysis") is { ValueKind: JsonValueKind.Object } found ? found : (JsonElement?)null;
            var document = new FundDetailsDocument
            {
                Id = data.RequiredText("code"), DescriptionAr = data.Text("descriptionAr"), DescriptionEn = data.Text("descriptionEn"),
                Similar = [.. data.Items("similarFunds").Select(x => x.Text("code")).OfType<string>()], UpdatedAt = data.Time("lastSyncedAt") ?? now,
                Analysis = analysis is not { } a ? null : new FundAnalysis
                {
                    Performance = a.Double("performanceScore"), Risk = a.Double("riskScore"), Cost = a.Double("costScore"), Stability = a.Double("stabilityScore"),
                    Total = a.Double("totalScore"), Cagr = a.Double("cagr"), Sharpe = a.Double("sharpeRatio")
                }
            };
            return new ReplaceOneModel<FundDetailsDocument>(Builders<FundDetailsDocument>.Filter.Eq(x => x.Id, document.Id), document) { IsUpsert = true };
        }).ToList();
        await mongo.FundDetails.BulkWriteAsync(writes, cancellationToken: cancellationToken);
        log.Count("fund details", writes.Count);
    }
}
