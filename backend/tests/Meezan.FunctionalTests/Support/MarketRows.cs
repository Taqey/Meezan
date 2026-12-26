using Meezan.Domain.Constants;
using Meezan.Domain.Entities.Assistant;
using Meezan.Domain.Entities.Funds;
using Meezan.Domain.Entities.Indices;
using Meezan.Domain.Entities.Platform;
using Meezan.Domain.Entities.Shariah;
using Meezan.Domain.Entities.Stocks;
using Meezan.Domain.Enums.Shariah;
using Meezan.Domain.Services.Stocks;
using Meezan.Infrastructure.Persistence.Mongo;
using Meezan.Infrastructure.Persistence.Mongo.Documents;
using Meezan.Infrastructure.Persistence.Sql;

namespace Meezan.FunctionalTests.Support;

/// <summary>A small market: twelve stocks in two sectors, six funds, two indices, and prices for some of them.</summary>
public static class MarketRows
{
    public static readonly DateOnly LastDay = new(2026, 12, 23);
    private static readonly DateTime Now = new(2026, 12, 23, 13, 0, 0, DateTimeKind.Utc);

    /// <summary>Keeps a stock list to these two sectors, because admin tests add stocks of their own.</summary>
    public static string OnlyThese { get; private set; } = string.Empty;

    public static async Task AddAsync(MeezanDbContext sql, MeezanMongoContext mongo)
    {
        var food = new Sector { Slug = "food", NameAr = "أغذية", NameEn = "Food", Icon = "utensils" };
        var banks = new Sector { Slug = "banks", NameAr = "بنوك", NameEn = "Banks", Icon = "landmark", IsFinancial = true };
        var egx30 = new MarketIndex { Code = "EGX30", OfficialNameAr = "EGX 30", NameAr = "EGX 30", NameEn = "EGX 30", Value = 30000, ChangePct = 0.5m, AsOf = Now };
        var egx33 = new MarketIndex { Code = "EGX33", OfficialNameAr = "EGX 33", NameAr = "EGX 33", NameEn = "EGX 33" };
        sql.AddRange(food, banks, egx30, egx33);
        await sql.SaveChangesAsync();
        OnlyThese = $"&sectorId={food.Id}&sectorId={banks.Id}";

        for (var i = 0; i < 12; i++) sql.Add(Stock(i, i < 7 ? food.Id : banks.Id));
        AddFunds(sql, egx33);
        sql.AddRange(
            Assumption(AssumptionKeys.Inflation, 13.9m), Assumption(AssumptionKeys.ReferenceRate, 20), Assumption(AssumptionKeys.RiskFreeNet, 20),
            Assumption("return.core", 30), Assumption("return.sat", 30), Assumption("return.balanced", 25), Assumption("return.fi", 21), Assumption("return.capital_preservation", 21), Assumption("return.gold", 15), Assumption("bill.364", 26.5m), Assumption("fx.usd", 53.85m),
            new GoldQuote { Karat = 21, PricePerGram = 5600, PricedOn = LastDay, Source = "Test", UpdatedAt = Now });
        await sql.SaveChangesAsync();

        foreach (var stock in sql.Stocks.Local.Where(s => s.Ticker is "AAA0" or "AAA1" or "AAA7").ToList())
        {
            sql.Add(new IndexConstituent { IndexId = egx30.Id, StockId = stock.Id, WeightPct = 10 });
            sql.Add(new ShariahOpinion { StockId = stock.Id, Source = "Musaffa", State = OpinionState.Compliant, Note = "ملاحظة", FetchedAt = Now });
        }

        await sql.SaveChangesAsync();
        await AddDocumentsAsync(mongo);
    }

    /// <summary>AAA0 is priced below fair value by PEG, AAA1 above it by Graham, AAA2 has a loss, AAA3 has no price.</summary>
    private static Stock Stock(int i, int sector)
    {
        var price = 10m + i;
        var (eps, growth) = i switch { 2 => (-1m, (decimal?)null), 0 => (1m, 20m), _ => (1m, null) };
        var pe = eps > 0 ? price / eps : (decimal?)null;
        var peg = growth > 0 ? pe / growth : null;
        var fair = FairValue.Calculate(new(price, pe, peg, growth, eps, 2, false));
        return new Stock
        {
            Ticker = $"AAA{i}",
            OfficialNameAr = $"شركة الأغذية رقم {i}",
            OfficialNameEn = $"Company {i}",
            DisplayName = i == 0 ? "أبو صفر" : null,
            SectorId = sector,
            Logo = i == 0 ? "/logos/stocks/AAA0.svg" : null,
            Quote = i == 3 ? null : new StockQuote { Price = price, ChangePct = i - 5, Open = price, High = price + 1, Low = price - 1, MarketCap = 500_000_000m * (decimal)Math.Pow(3, i % 5), AsOf = Now, Source = "Test" },
            Fundamentals = new StockFundamentals { Eps = eps, Bvps = 2, Pe = pe, Pb = price / 2, Peg = peg, EarningsGrowthPct = growth, AsOf = LastDay, Source = "Test" },
            Valuation = i == 3 || fair.Count == 0 ? null : new StockValuation { Method = fair[0].Method, Value = fair[0].Value, GapPct = fair[0].GapPct, ComputedAt = Now },
            Levels = i == 0 ? new StockLevels { S2 = 8, S1 = 9, Pivot = 10, R1 = 11, R2 = 12, AsOf = Now } : null,
            Shariah = new ShariahVerdict
            {
                State = i switch { 0 or 1 or 7 => ShariahState.Compliant, 2 => ShariahState.NonCompliant, _ => ShariahState.Unknown },
                DecidedBy = i is 0 or 1 or 7 ? ["Musaffa", "egx33"] : [],
                MusaffaRatePct = i == 0 ? 3 : null,
                ProhibitedIncomePct = i == 0 ? 2.5m : null,
                HasBoard = i == 1,
                DecidedAt = Now,
            },
        };
    }

    private static void AddFunds(MeezanDbContext sql, MarketIndex egx33)
    {
        var manager = new AssetManager { Code = "M", NameAr = "المدير", NameEn = "Manager" };
        var equity = new FundCategory { Slug = "equity", NameAr = "أسهم", NameEn = "Stocks", SortOrder = 1 };
        var money = new FundCategory { Slug = "money-market", NameAr = "سوق نقد", NameEn = "Money market", SortOrder = 2 };
        sql.AddRange(manager, equity, money);
        sql.SaveChanges();
        var active = new FundCategory { Slug = "equity-active", ParentId = equity.Id, NameAr = "نشطة", NameEn = "Active", NoteAr = "المدير بيختار", SortOrder = 1 };
        var passive = new FundCategory { Slug = "equity-passive", ParentId = equity.Id, NameAr = "سلبية", NameEn = "Passive", SortOrder = 2 };
        var sectorCon = new FundCategory { Slug = "sector-consumer", ParentId = equity.Id, NameAr = "استهلاكي", NameEn = "Consumer", SortOrder = 3 };
        var sectorFin = new FundCategory { Slug = "sector-financial", ParentId = equity.Id, NameAr = "مالي", NameEn = "Financial", SortOrder = 4 };
        sql.AddRange(active, passive, sectorCon, sectorFin);
        sql.SaveChanges();
        sql.Add(new FundCategory { Slug = "equity-passive-egx30", ParentId = passive.Id, NameAr = "EGX 30", NameEn = "EGX 30", SortOrder = 3 });
        sql.SaveChanges();
        Add("F1", active.Id, 50, 40, isShariah: true, tracks: egx33.Id);
        Add("F2", active.Id, 60, 70, isShariah: false);
        Add("F3", equity.Id, 40, 60, isShariah: true);
        Add("F4", money.Id, 22, 90, isShariah: true);
        Add("F5", money.Id, null, 95, isShariah: false);
        Add("F6", active.Id, 30, 10, isShariah: true, tracks: egx33.Id);
        Add("S1", sectorCon.Id, 35, 75, isShariah: false);
        Add("S2", sectorFin.Id, 45, 85, isShariah: false);

        void Add(string code, int category, decimal? year, decimal score, bool isShariah, int? tracks = null) => sql.Add(new Fund
        {
            Code = code,
            OfficialNameAr = $"صندوق {code}",
            OfficialNameEn = $"Fund {code}",
            AssetManagerId = manager.Id,
            IsShariah = isShariah,
            RiskLevel = 2,
            ManagementFeePct = 1.5m,
            TracksIndexId = tracks,
            InceptionOn = new(2015, 1, 1),
            MinimumAr = "وثيقة",
            MinimumEn = "One unit",
            Performance = new FundPerformance { Price = 100, ChangePct = 0.1m, ReturnYtd = year, Return1Y = year, MaxDrawdown = 10, Score = score, Size = 1_000_000, PriceOn = LastDay, UpdatedAt = Now },
            Category = new FundCategoryAssignment { FundCategoryId = category, AssignedAt = Now },
        });
    }

    private const double IndexValue = 50806.12;

    private static async Task AddDocumentsAsync(MeezanMongoContext mongo)
    {
        await mongo.FundDetails.InsertOneAsync(new FundDetailsDocument { Id = "F1", DescriptionAr = "شرح", Limits = [new() { NameAr = "أسهم", NameEn = "Stocks", Min = 90, Max = 100 }, new() { NameAr = "سيولة", NameEn = "Cash", Max = 10, IsDefensive = true }], Rules = [new() { Ar = "15% للشركة", En = "At most 15% in one company" }], Papers = [new() { Url = "https://example.com/f1.pdf" }], UpdatedAt = Now });
        await mongo.ShariahReports.InsertManyAsync([Report(new(2026, 11, 1), "fail"), Report(new(2026, 12, 1), "pass")]);
        var days = Enumerable.Range(0, 1200).Select(back => LastDay.AddDays(-back)).Where(d => d.DayOfWeek is not (DayOfWeek.Friday or DayOfWeek.Saturday)).Order().ToList();
        var marketMoves = new Random(6);
        var marketReturns = days.Select(_ => (marketMoves.NextDouble() - 0.475) * 0.025).ToArray();
        foreach (var (kind, code, seed) in new[] { ("stock", "AAA0", 1), ("stock", "AAA1", 2), ("stock", "AAA7", 3), ("fund", "F1", 4), ("index", "EGX30", 5), ("index", "EGX100", 6) })
        {
            var random = new Random(seed);
            var price = 10d;
            var series = days.Select((day, idx) =>
            {
                var move = kind == "stock"
                    ? 0.0014 + (0.7 + seed * 0.15) * marketReturns[idx] + (random.NextDouble() - 0.5) * 0.02
                    : kind == "index" && code == "EGX100"
                        ? marketReturns[idx]
                        : (random.NextDouble() - 0.485) * 0.04;
                return (day, price: price = Math.Round(price * (1 + move), 4));
            }).ToList();
            // Another test records a value of today, which must continue this series.
            if (kind == "index") series = [.. series.Select(p => (p.day, Math.Round(p.price / price * IndexValue, 2)))];
            await mongo.PriceSeries.InsertManyAsync(series.GroupBy(p => p.day.Year).Select(year => new PriceSeriesDocument
            {
                Id = $"{kind}:{code}:{year.Key}",
                Kind = kind,
                Code = code,
                Year = year.Key,
                Days = [.. year.Select(p => new PriceDay { D = p.day.DayOfYear, V = p.price })],
            }));
        }

        static ShariahReportDocument Report(DateOnly day, string result) => new()
        {
            Id = $"AAA0:{day:yyyy-MM-dd}",
            Ticker = "AAA0",
            On = day.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc),
            Standards = [new ShariahStandardResult { Key = "egx33", Result = result, MaxIncome = 10, MaxDebt = 33 }],
        };
    }

    private static Assumption Assumption(string key, decimal value) => new() { Key = key, Value = value, AsOf = LastDay, UpdatedAt = Now };
}
