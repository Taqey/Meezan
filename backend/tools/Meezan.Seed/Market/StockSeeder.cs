using Meezan.Domain.Entities.Indices;
using Meezan.Domain.Entities.Shariah;
using Meezan.Domain.Entities.Stocks;
using Meezan.Domain.Enums.Shariah;
using Meezan.Domain.Enums.Stocks;
using Meezan.Domain.Services.Shariah;
using Meezan.Domain.Services.Stocks;
using Meezan.Infrastructure.Persistence.Mongo;
using Meezan.Infrastructure.Persistence.Mongo.Documents;
using Meezan.Infrastructure.Persistence.Sql;
using Meezan.Seed.Reference;
using Microsoft.EntityFrameworkCore;
using MongoDB.Driver;
using System.Text.Json;

namespace Meezan.Seed.Market;

internal sealed class StockSeeder(MeezanDbContext sql, MeezanMongoContext mongo, SourceFiles files, SeedLog log, DateTime now)
{
    private const string Dollar = "USD";

    /// <summary>The source writes the name two ways; the owner uses this one.</summary>
    private static readonly Dictionary<string, string> SourceNames = new() { ["Osoul"] = "Ostoul" };

    public async Task RunAsync(CancellationToken cancellationToken)
    {
        var reference = ReferenceFile.Read();
        var sectorSlugs = reference.Items("sectors").ToDictionary(x => (int)x.Number("sourceId")!, x => x.RequiredText("slug"));
        var sectors = await sql.Sectors.ToDictionaryAsync(x => x.Slug, x => x.Id, cancellationToken);
        var names = files.Repository("backend", "data", "seed", "display-names.json").Items("stocks").ToDictionary(x => x.RequiredText("ticker"));
        var growth = files.Repository("web", "public", "data", "egx-growth-peg.json");
        var levels = files.Folder("sr").ToDictionary(x => x.Name, x => x.Data);
        var changes = new[] { "s1.json", "s2.json", "s3.json" }.SelectMany(file => files.Market(file).Items("items")).ToDictionary(x => x.RequiredText("ticker"), x => x.Number("changePct"));
        var known = await sql.Stocks.Include(x => x.Quote).Include(x => x.Fundamentals).Include(x => x.Valuation).Include(x => x.Levels).Include(x => x.Shariah)
            .AsSplitQuery().ToDictionaryAsync(x => x.Ticker, cancellationToken);
        var opinions = (await sql.ShariahOpinions.ToListAsync(cancellationToken)).ToLookup(x => x.StockId);
        var sources = files.Folder("sd").ToList();

        foreach (var (ticker, data) in sources)
        {
            if (!known.TryGetValue(ticker, out var stock))
            {
                stock = known[ticker] = new Stock { Ticker = ticker, OfficialNameAr = "" };
                sql.Add(stock);
            }

            var level = levels.TryGetValue(ticker, out var found) ? found : default;
            FillIdentity(stock, data, names.GetValueOrDefault(ticker));
            stock.SectorId = data.Number("sectorId") is { } id ? sectors[sectorSlugs[(int)id]] : null;
            FillQuote(stock, data, level.Number("changePct") ?? changes.GetValueOrDefault(ticker));
            FillFundamentals(stock, data, growth.GetProperty("stocks").Find(ticker), growth.Day("updatedAt"));
            FillValuation(stock);
            FillLevels(stock, level);
        }

        await sql.SaveChangesAsync(cancellationToken);
        foreach (var (ticker, data) in sources) FillShariah(known[ticker], data, opinions[known[ticker].Id].ToDictionary(x => x.Source));
        await sql.SaveChangesAsync(cancellationToken);
        await WriteReportsAsync(sources, cancellationToken);
        await SeedIndicesAsync(reference, sources, known, cancellationToken);

        log.Count("stocks", known.Count);
        log.Count("stocks compliant", known.Values.Count(x => x.Shariah?.State == ShariahState.Compliant));
        log.Count("stocks non-compliant", known.Values.Count(x => x.Shariah?.State == ShariahState.NonCompliant));
        log.Count("stocks without verdict", known.Values.Count(x => x.Shariah?.State == ShariahState.Unknown));
        log.Count("stocks valued by PEG", known.Values.Count(x => x.Valuation?.Method == FairMethod.Peg));
        log.Count("stocks valued by Graham", known.Values.Count(x => x.Valuation?.Method == FairMethod.Graham));
        log.Count("shariah opinions", await sql.ShariahOpinions.CountAsync(cancellationToken));
    }

    private void FillIdentity(Stock stock, JsonElement data, JsonElement name)
    {
        var (arabic, english) = (data.Text("nameAr"), data.Text("nameEn"));
        if (arabic is null && english is null) log.Reject($"Stock {stock.Ticker}: the source has no name; the display name stands in for the official one.");
        (stock.DisplayName, stock.DisplayNameEn) = (name.Text("displayName"), name.Text("displayNameEn"));
        (stock.OfficialNameAr, stock.OfficialNameEn) = (arabic ?? stock.DisplayName ?? english ?? stock.Ticker, english);
        var logo = $"/logos/stocks/{stock.Ticker}.svg";
        stock.Logo = files.IsPublicFile(logo) ? logo : null;
        var currency = data.Text("currency");
        stock.Currency = currency == Dollar || currency?.Contains("دولار") == true ? Dollar : "EGP";
    }

    private static void FillQuote(Stock stock, JsonElement data, decimal? changePct)
    {
        if (data.Number("closingPrice") is not > 0) return;
        var source = data.Text("sourceLastUpdateText") == "TradingView" ? "TradingView" : "Mubasher";
        stock.Quote ??= new StockQuote { Source = source };
        (stock.Quote.Price, stock.Quote.ChangePct, stock.Quote.Source) = (data.Number("closingPrice")!.Value, changePct, source);
        (stock.Quote.Open, stock.Quote.High, stock.Quote.Low) = (data.Number("open"), data.Number("high"), data.Number("low"));
        (stock.Quote.MarketCap, stock.Quote.AsOf) = (data.Number("marketValue"), data.Time("fetchedAt")!.Value);
    }

    private static void FillFundamentals(Stock stock, JsonElement data, JsonElement? growth, DateOnly? growthDay)
    {
        stock.Fundamentals ??= new StockFundamentals { Source = "TradingView" };
        var numbers = stock.Fundamentals;
        (numbers.Eps, numbers.Bvps, numbers.Pe, numbers.Pb) = (data.Number("eps"), data.Number("bookValue"), data.Number("peRatio"), data.Number("pbRatio"));
        (numbers.SharesOutstanding, numbers.NominalValue, numbers.AsOf) = ((long?)data.Number("sharesOutstanding"), data.Number("nominalValue"), data.Day("fetchedAt")!.Value);
        (numbers.EarningsGrowthPct, numbers.RevenueGrowthPct) = (growth?.Number("earningsGrowthPct"), growth?.Number("revenueGrowthPct"));
        var hasGrowth = numbers.EarningsGrowthPct is not null || numbers.RevenueGrowthPct is not null;
        (numbers.GrowthAsOf, numbers.GrowthSource) = hasGrowth ? (growthDay, "Simply Wall St") : (null, null);

        // PEG = today's P/E ÷ growth. The ratio in the file was made with an older price.
        numbers.Peg = numbers is { Pe: > 0, EarningsGrowthPct: > 0 } ? decimal.Round(numbers.Pe.Value / numbers.EarningsGrowthPct.Value, 4) : null;
    }

    private void FillValuation(Stock stock)
    {
        var numbers = stock.Fundamentals!;
        var input = new FairValueInput(stock.Quote?.Price, numbers.Pe, numbers.Peg, numbers.EarningsGrowthPct, numbers.Eps, numbers.Bvps, stock.Currency == Dollar);
        var values = FairValue.Calculate(input).Where(x => x.Value > 0).ToList();
        stock.Valuation ??= new StockValuation();
        stock.Valuation.PegValue = values.FirstOrDefault(x => x.Method == FairMethod.Peg)?.Value;
        stock.Valuation.GrahamValue = values.FirstOrDefault(x => x.Method == FairMethod.Graham)?.Value;
        (stock.Valuation.Method, stock.Valuation.Value, stock.Valuation.GapPct) = (values.FirstOrDefault()?.Method, values.FirstOrDefault()?.Value, values.FirstOrDefault()?.GapPct);
        stock.Valuation.ComputedAt = now;
    }

    private static void FillLevels(Stock stock, JsonElement level)
    {
        if (level.Number("pivot") is not { } pivot) return;
        stock.Levels ??= new StockLevels();
        (stock.Levels.S2, stock.Levels.S1, stock.Levels.Pivot) = (level.Number("s2")!.Value, level.Number("s1")!.Value, pivot);
        (stock.Levels.R1, stock.Levels.R2, stock.Levels.AsOf) = (level.Number("r1")!.Value, level.Number("r2")!.Value, level.Time("fetchedAt")!.Value);
    }

    private void FillShariah(Stock stock, JsonElement data, Dictionary<string, ShariahOpinion> known)
    {
        var views = new List<ShariahView>();
        foreach (var item in data.Items("shariahOpinions"))
        {
            var source = item.RequiredText("sourceKeyName");
            source = SourceNames.GetValueOrDefault(source, source);
            if (!known.TryGetValue(source, out var opinion))
            {
                opinion = known[source] = new ShariahOpinion { StockId = stock.Id, Source = source };
                sql.Add(opinion);
            }

            opinion.State = item.Text("status") switch { "compliant" => OpinionState.Compliant, "non_compliant" => OpinionState.NonCompliant, "mixed" => OpinionState.Mixed, _ => OpinionState.Unknown };
            (opinion.Percentage, opinion.Note, opinion.DocumentUrl) = (item.Number("percentage"), item.Text("note"), item.Text("pdfUrl"));
            (opinion.SourceUpdatedOn, opinion.FetchedAt) = (item.Day("sourceLastUpdated"), item.Time("fetchedAt") ?? now);
            views.Add(new ShariahView(source, opinion.State));
        }

        var standards = Standards(data).Select(x => new ShariahView(x.Key, x.Result switch { "pass" => OpinionState.Compliant, "fail" => OpinionState.NonCompliant, _ => OpinionState.Unknown })).ToList();
        var metrics = data.Find("shariahMetrics") ?? default;
        var activityOk = data.Flag("activityCompliant");
        var hasBoard = data.Flag("hasShariahBoard") == true || ShariahBoards.Has(stock.Ticker);
        var decision = ShariahDecision.Decide(views, standards, activityOk, hasBoard);
        var verdict = stock.Shariah;
        if (verdict is null) sql.Add(verdict = stock.Shariah = new ShariahVerdict { StockId = stock.Id });
        if (verdict.IsManual) return;

        (verdict.State, verdict.DecidedBy, verdict.ActivityOk, verdict.DecidedAt) = (decision.State, [.. decision.DecidedBy], activityOk, now);
        (verdict.ActivityAr, verdict.ActivityEn, verdict.HasBoard) = (data.Text("activityClassification"), metrics.Text("categoryEn"), hasBoard);
        // Its board follows these, so there is nothing to purify by our numbers.
        if (hasBoard) return;
        (verdict.ProhibitedIncomePct, verdict.InterestDebtPct) = (metrics.Number("spHaramEarningPercentage"), metrics.Number("loansPercentage"));
        (verdict.MusaffaRatePct, verdict.SpRatePct, verdict.AaoifiIncomePerShare) = (metrics.Number("haramEarningsPercentage"), metrics.Number("spHaramEarningPercentage"), metrics.Number("aaoifiHaramEarningPerShare"));
    }

    private async Task WriteReportsAsync(List<(string Name, JsonElement Data)> sources, CancellationToken cancellationToken)
    {
        var reports = new List<WriteModel<ShariahReportDocument>>();
        foreach (var (ticker, data) in sources)
        {
            var standards = Standards(data).ToList();
            if (standards.Count == 0) continue;
            var day = data.Day("fetchedAt")!.Value;
            var report = new ShariahReportDocument { Id = $"{ticker}:{day:yyyy-MM-dd}", Ticker = ticker, On = day.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc), Standards = standards };
            reports.Add(new ReplaceOneModel<ShariahReportDocument>(Builders<ShariahReportDocument>.Filter.Eq(x => x.Id, report.Id), report) { IsUpsert = true });
        }

        await mongo.ShariahReports.BulkWriteAsync(reports, cancellationToken: cancellationToken);
        log.Count("shariah reports", reports.Count);
    }

    private static IEnumerable<ShariahStandardResult> Standards(JsonElement data)
    {
        if (data.Text("verdictDetailsJson") is not { } json) yield break;
        using var document = JsonDocument.Parse(json);
        foreach (var item in document.RootElement.Items("criteria"))
        {
            var ratios = item.Items("ratios").Select(x => new ShariahRatio { Key = x.RequiredText("key"), Value = x.Double("value"), Max = x.Double("max"), Outcome = x.Text("outcome") ?? "skipped" }).ToList();
            yield return new ShariahStandardResult
            {
                Key = item.RequiredText("id"),
                Result = item.Flag("hasData") != true ? "noData" : item.Flag("passed") == true ? "pass" : "fail",
                MaxIncome = Limit("prohibitedRevenue"),
                MaxDebt = Limit("debt"),
                Ratios = ratios
            };

            // The source writes zero where a standard has no limit.
            double? Limit(string key) => ratios.FirstOrDefault(x => x.Key == key)?.Max is > 0 and var max ? max : null;
        }
    }

    private async Task SeedIndicesAsync(JsonElement reference, List<(string Name, JsonElement Data)> sources, Dictionary<string, Stock> stocks, CancellationToken cancellationToken)
    {
        var details = files.Market("ix.json").Items("items").ToDictionary(x => x.RequiredText("code"));
        var values = files.Market("snap.json").Items("items").Where(x => x.Text("kind") == "Index").ToDictionary(x => x.RequiredText("code"));
        var known = await sql.Indices.Include(x => x.Constituents).ToDictionaryAsync(x => x.Code, cancellationToken);
        foreach (var item in reference.Items("indices"))
        {
            var (source, code) = (item.RequiredText("source"), item.RequiredText("code"));
            if (!known.TryGetValue(code, out var index))
            {
                index = known[code] = new MarketIndex { Code = code, OfficialNameAr = "", NameAr = "", NameEn = "" };
                sql.Add(index);
            }

            (index.OfficialNameAr, index.NameAr, index.NameEn) = (details[source].RequiredText("nameAr"), item.RequiredText("ar"), item.RequiredText("en"));
            if (values.TryGetValue(source, out var value))
            {
                (index.Value, index.ChangePct, index.AsOf, index.Source) = (value.Number("value"), value.Number("changePct"), value.Time("fetchedAt"), value.Text("source"));
            }

            var members = (from stock in sources
                           from member in stock.Data.Items("indices")
                           where member.Text("code") == source
                           select (stocks[stock.Name].Id, Weight: member.Number("weight") is > 0 and var weight ? weight : (decimal?)null)).ToDictionary(x => x.Id, x => x.Weight);
            index.Constituents.RemoveAll(x => !members.ContainsKey(x.StockId));
            foreach (var (stockId, weight) in members)
            {
                var member = index.Constituents.Find(x => x.StockId == stockId);
                if (member is null) index.Constituents.Add(member = new IndexConstituent { StockId = stockId });
                member.WeightPct = weight;
            }
        }

        await sql.SaveChangesAsync(cancellationToken);
        log.Count("indices", known.Count);
        log.Count("index constituents", known.Values.Sum(x => x.Constituents.Count));
    }
}
