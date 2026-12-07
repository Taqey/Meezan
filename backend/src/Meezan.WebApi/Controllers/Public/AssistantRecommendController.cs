using MediatR;
using Meezan.Application.Common.Interfaces.Repositories.Funds;
using Meezan.Application.Features.Funds.Listing.Dtos;
using Meezan.Application.Features.Funds.Listing.Queries.GetFunds;
using Meezan.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace Meezan.WebApi.Controllers.Public;

[ApiController]
[Route("api/public/assistant")]
public class AssistantRecommendController : ControllerBase
{
    private const string SectorShariahReviewNote =
        "ملحوظة شرعية: لم يُذكر رسمياً في بيانات الصناديق القطاعية ما إذا كانت متوافقة مع الشريعة أم لا — يُرجى مراجعة شرعية هذا الصندوق مع مختص شرعي قبل الشراء.";

    private readonly ISender _sender;
    private readonly IFundPriceHistoryRepository _historyRepo;
    private readonly IMemoryCache _cache;

    public AssistantRecommendController(
        ISender sender,
        IFundPriceHistoryRepository historyRepo,
        IMemoryCache cache)
    {
        _sender = sender;
        _historyRepo = historyRepo;
        _cache = cache;
    }

    public sealed record RecommendFundsRequest(List<string> Buckets, bool HalalOnly = true);

    private sealed record CandidateRaw(
        FundListItemDto Fund,
        List<FundPriceHistory> History,
        DateTime? EarliestDate,
        DateTime? LatestDate,
        decimal? LatestPrice,
        decimal? YtdReturnPct,
        decimal? OneYearReturnPct,
        decimal? ThreeYearReturnPct,
        decimal? SinceInceptionReturnPct,
        int AgeDays);

    private sealed record ScoredCandidate(
        CandidateRaw Raw,
        decimal? MajorityPeriodReturnPct,
        decimal FairScore,
        string LongTermLabelAr,
        decimal? LongTermReturnPct,
        bool IsNewFund);

    /// <summary>
    /// Recommends a distinct #1 ranked fund (plus a #2 alternative) for each requested portfolio bucket
    /// using Available-Horizon Peer Percentile (40% YTD + 30% 1Y + 30% Long-Term) with Empirical Bayes
    /// shrinkage so neither established funds nor high-performing new funds are penalized unfairly.
    /// </summary>
    [HttpPost("recommend-funds")]
    public async Task<IActionResult> RecommendFunds([FromBody] RecommendFundsRequest req, CancellationToken ct)
    {
        var requested = req.Buckets?
            .Where(b => !string.IsNullOrWhiteSpace(b))
            .Select(b => b.Trim().ToLowerInvariant())
            .Distinct()
            .Take(10)
            .ToList() ?? new List<string>();

        if (requested.Count == 0)
            return Ok(new { recommendations = Array.Empty<object>() });

        var allFunds = new List<FundListItemDto>(200);
        for (var page = 1; page <= 3; page++)
        {
            var res = await _sender.Send(new GetFundsQuery
            {
                IsIslamic = null,
                SortBy = "return1Y",
                SortDir = "desc",
                Page = page,
                PageSize = 100
            }, ct);

            if (!res.IsSuccess || res.Value.Items.Count == 0)
                break;

            allFunds.AddRange(res.Value.Items);
            if (allFunds.Count >= res.Value.TotalCount || res.Value.Items.Count < 100)
                break;
        }

        if (allFunds.Count == 0)
            return Ok(new { recommendations = Array.Empty<object>() });

        var usedIds = new HashSet<int>();
        var output = new List<object>();

        foreach (var bucket in requested)
        {
            var pick = await PickForBucketAsync(bucket, allFunds, req.HalalOnly, usedIds, ct);
            if (pick.Primary is not null)
            {
                usedIds.Add(pick.Primary.Raw.Fund.Id);
                var firstAlt = pick.Alternatives.FirstOrDefault();
                output.Add(new
                {
                    bucket,
                    fund = pick.Primary.Raw.Fund,
                    alternative = firstAlt?.Raw.Fund,
                    ytdReturnPct = pick.Primary.Raw.YtdReturnPct,
                    longTermLabelAr = pick.Primary.LongTermLabelAr,
                    longTermReturnPct = pick.Primary.LongTermReturnPct,
                    isNewFund = pick.Primary.IsNewFund,
                    fairScore = Math.Round(pick.Primary.FairScore, 1),
                    altYtdReturnPct = firstAlt?.Raw.YtdReturnPct,
                    alternatives = pick.Alternatives.Select((alt, idx) => new
                    {
                        rank = idx + 2,
                        fund = alt.Raw.Fund,
                        ytdReturnPct = alt.Raw.YtdReturnPct,
                        oneYearReturnPct = alt.Raw.OneYearReturnPct,
                        longTermLabelAr = alt.LongTermLabelAr,
                        longTermReturnPct = alt.LongTermReturnPct,
                        isNewFund = alt.IsNewFund,
                        fairScore = Math.Round(alt.FairScore, 1),
                        shariahReviewNote = bucket == "sat" && req.HalalOnly && !alt.Raw.Fund.IsIslamic
                            ? SectorShariahReviewNote
                            : null
                    }).ToList(),
                    reasonAr = pick.ReasonAr,
                    shariahReviewNote = pick.ShariahReviewNote
                });
            }
        }

        return Ok(new { recommendations = output });
    }

    private async Task<(ScoredCandidate? Primary, List<ScoredCandidate> Alternatives, string ReasonAr, string? ShariahReviewNote)> PickForBucketAsync(
        string bucket,
        List<FundListItemDto> allFunds,
        bool halalOnly,
        HashSet<int> usedIds,
        CancellationToken ct)
    {
        var halalPool = halalOnly ? allFunds.Where(f => f.IsIslamic).ToList() : allFunds;
        List<FundListItemDto> candidates;
        string reasonAr;

        switch (bucket)
        {
            case "fi":
                candidates = halalPool
                    .Where(f => string.Equals(f.TypeSlug, "money_market", StringComparison.OrdinalIgnoreCase)
                             || string.Equals(f.TypeSlug, "fixed_income", StringComparison.OrdinalIgnoreCase))
                    .ToList();
                reasonAr = halalOnly
                    ? "الأعلى في التقييم المتوازن (العام الحالي + آخر سنة + المدى الطويل) بين الصناديق النقدية والدخل الثابت الشرعية."
                    : "الأعلى في التقييم المتوازن (العام الحالي + آخر سنة + المدى الطويل) بين الصناديق النقدية والدخل الثابت.";
                break;

            case "capital_preservation":
                candidates = halalPool
                    .Where(f => string.Equals(f.TypeSlug, "capital_preservation", StringComparison.OrdinalIgnoreCase))
                    .ToList();
                if (candidates.Count == 0 && halalOnly)
                {
                    candidates = halalPool
                        .Where(f => string.Equals(f.TypeSlug, "money_market", StringComparison.OrdinalIgnoreCase)
                                 || string.Equals(f.TypeSlug, "fixed_income", StringComparison.OrdinalIgnoreCase))
                        .ToList();
                    reasonAr = "أقرب بديل متوافق مع الشريعة لحفظ رأس المال (نقدي/دخل ثابت شرعي لعدم توفر صناديق حفظ رأس مال شرعية حالياً).";
                }
                else
                {
                    reasonAr = "الأعلى أداءً واستقراراً في فئة الحفاظ على رأس المال.";
                }
                break;

            case "balanced":
                candidates = halalPool
                    .Where(f => string.Equals(f.TypeSlug, "balanced", StringComparison.OrdinalIgnoreCase))
                    .ToList();
                reasonAr = halalOnly
                    ? "أفضل صندوق متوازن شرعي يجمع بين الأسهم والدخل الثابت عبر الفترات الزمنية."
                    : "أفضل صندوق متوازن يجمع بين النمو والدخل الثابت مع إعادة توازن تلقائية.";
                break;

            case "gold":
                candidates = halalPool
                    .Where(f => string.Equals(f.TypeSlug, "gold", StringComparison.OrdinalIgnoreCase))
                    .ToList();
                reasonAr = halalOnly
                    ? "أفضل صندوق ذهب شرعي للتحوط ضد التضخم بمقارنة عادلة للقديم والحديث."
                    : "أفضل صندوق ذهب للتحوط ضد التضخم بمقارنة عادلة للقديم والحديث.";
                break;

            case "core":
                candidates = halalPool
                    .Where(f =>
                    {
                        var leaf = f.EffectiveClassification?.LeafSlug ?? string.Empty;
                        return leaf.StartsWith("index-", StringComparison.OrdinalIgnoreCase)
                            || leaf.StartsWith("tracks-", StringComparison.OrdinalIgnoreCase);
                    })
                    .ToList();
                if (candidates.Count == 0)
                {
                    candidates = halalPool
                        .Where(f => string.Equals(f.TypeSlug, "equity", StringComparison.OrdinalIgnoreCase))
                        .ToList();
                }
                reasonAr = halalOnly
                    ? "الأعلى في التقييم المتوازن بين صناديق المؤشرات الشرعية (العام الحالي + الأداء التراكمي)."
                    : "الأعلى في التقييم المتوازن بين صناديق المؤشرات الرئيسية.";
                break;

            case "sat":
                var sectorCandidates = allFunds
                    .Where(f => (f.EffectiveClassification?.LeafSlug ?? string.Empty)
                        .StartsWith("sector-", StringComparison.OrdinalIgnoreCase))
                    .ToList();
                var activeIslamic = halalOnly
                    ? halalPool.Where(f =>
                        string.Equals(f.EffectiveClassification?.LeafSlug, "active", StringComparison.OrdinalIgnoreCase)
                        || string.Equals(f.TypeSlug, "equity", StringComparison.OrdinalIgnoreCase)).ToList()
                    : new List<FundListItemDto>();

                candidates = sectorCandidates.Count > 0
                    ? sectorCandidates
                    : (activeIslamic.Count > 0
                        ? activeIslamic
                        : allFunds.Where(f => string.Equals(f.TypeSlug, "equity", StringComparison.OrdinalIgnoreCase)).ToList());

                reasonAr = "الأعلى تقييماً بين الصناديق القطاعية في العام الحالي والمدى المتاح.";
                break;

            default:
                candidates = halalPool;
                reasonAr = "الأعلى أداءً واستقراراً في الفئة المختارة.";
                break;
        }

        if (candidates.Count == 0)
            candidates = halalPool.Count > 0 ? halalPool : allFunds;

        var shortlist = candidates
            .OrderByDescending(f => (f.TotalScore ?? 0m) * 10m + (f.Return1Y ?? -999m))
            .Take(15)
            .ToList();

        var rawList = new List<CandidateRaw>(shortlist.Count);
        foreach (var fund in shortlist)
        {
            var hist = await GetCachedHistoryAsync(fund.Id, ct);
            DateTime? earliest = hist.Count > 0 ? hist[0].Date.Date : null;
            DateTime? latest = hist.Count > 0 ? hist[^1].Date.Date : null;
            decimal? latestPrice = hist.Count > 0 ? hist[^1].Price : fund.CurrentPrice;
            var ageDays = earliest.HasValue && latest.HasValue
                ? Math.Max(0, (int)(latest.Value - earliest.Value).TotalDays)
                : 0;

            var ytd = ComputeYtdReturn(hist, latest, latestPrice);
            decimal? oneYear = fund.Return1Y.HasValue ? Math.Round(fund.Return1Y.Value, 1) : null;
            decimal? threeYear = fund.Return3Y.HasValue ? Math.Round(fund.Return3Y.Value, 1) : null;
            var sinceInc = ComputeReturnSince(hist, earliest ?? DateTime.UtcNow.Date, latestPrice);

            rawList.Add(new CandidateRaw(fund, hist, earliest, latest, latestPrice, ytd, oneYear, threeYear, sinceInc, ageDays));
        }

        // Compute majority 75%-coverage start date for newer categories lacking 3Y history
        var eligibleStarts = rawList
            .Where(r => r.EarliestDate.HasValue && r.AgeDays >= 45)
            .Select(r => r.EarliestDate!.Value)
            .OrderBy(d => d)
            .ToList();

        DateTime? majorityStart = null;
        if (eligibleStarts.Count > 0)
        {
            var idx75 = Math.Min(eligibleStarts.Count - 1, (int)Math.Floor((eligibleStarts.Count - 1) * 0.75));
            majorityStart = eligibleStarts[idx75];
        }

        var majorityReturns = rawList.ToDictionary(
            r => r.Fund.Id,
            r => majorityStart.HasValue ? ComputeReturnSince(r.History, majorityStart.Value, r.LatestPrice) : null
        );

        var ytdValues = rawList.Where(r => r.YtdReturnPct.HasValue).Select(r => r.YtdReturnPct!.Value).ToList();
        var oneYearValues = rawList.Where(r => r.OneYearReturnPct.HasValue).Select(r => r.OneYearReturnPct!.Value).ToList();
        var threeYearValues = rawList.Where(r => r.ThreeYearReturnPct.HasValue).Select(r => r.ThreeYearReturnPct!.Value).ToList();
        var majorityValues = majorityReturns.Values.Where(v => v.HasValue).Select(v => v!.Value).ToList();
        bool use3YForLongTerm = threeYearValues.Count >= 2;

        var scored = rawList.Select(r =>
        {
            var ytdRank = r.YtdReturnPct.HasValue
                ? ComputePercentileRank(r.YtdReturnPct.Value, ytdValues)
                : 50m;

            // Empirical Bayes shrinkage for 1Y if fund is younger than 1 year
            var oneYearRank = r.OneYearReturnPct.HasValue
                ? ComputePercentileRank(r.OneYearReturnPct.Value, oneYearValues)
                : 50m + 0.35m * (ytdRank - 50m);

            decimal longTermRank;
            if (use3YForLongTerm)
            {
                longTermRank = r.ThreeYearReturnPct.HasValue
                    ? ComputePercentileRank(r.ThreeYearReturnPct.Value, threeYearValues)
                    : 50m + 0.25m * (ytdRank - 50m);
            }
            else if (majorityReturns[r.Fund.Id].HasValue && majorityValues.Count >= 2)
            {
                longTermRank = ComputePercentileRank(majorityReturns[r.Fund.Id]!.Value, majorityValues);
            }
            else
            {
                longTermRank = oneYearRank;
            }

            var fairScore = 0.40m * ytdRank
                          + 0.30m * oneYearRank
                          + 0.30m * longTermRank
                          + 0.001m * (r.Fund.TotalScore ?? 0m);

            string longTermLabelAr;
            decimal? longTermReturnPct;
            bool isNewFund;

            if (r.ThreeYearReturnPct.HasValue)
            {
                longTermLabelAr = "آخر 3 سنوات";
                longTermReturnPct = r.ThreeYearReturnPct.Value;
                isNewFund = false;
            }
            else if (r.OneYearReturnPct.HasValue)
            {
                longTermLabelAr = "آخر سنة";
                longTermReturnPct = r.OneYearReturnPct.Value;
                isNewFund = false;
            }
            else
            {
                var incYear = r.EarliestDate?.Year;
                longTermLabelAr = incYear.HasValue ? $"منذ التأسيس ({incYear.Value})" : "منذ التأسيس";
                longTermReturnPct = r.SinceInceptionReturnPct;
                isNewFund = r.AgeDays < 365;
            }

            return new ScoredCandidate(r, majorityReturns[r.Fund.Id], fairScore, longTermLabelAr, longTermReturnPct, isNewFund);
        })
        .OrderByDescending(s => s.FairScore)
        .ToList();

        var primary = scored.FirstOrDefault(s => !usedIds.Contains(s.Raw.Fund.Id)) ?? scored.FirstOrDefault();
        var alternatives = primary is null
            ? new List<ScoredCandidate>()
            : scored
                .Where(s => s.Raw.Fund.Id != primary.Raw.Fund.Id)
                .OrderBy(s => usedIds.Contains(s.Raw.Fund.Id) ? 1 : 0)
                .ThenByDescending(s => s.FairScore)
                .Take(5)
                .ToList();

        string? shariahReviewNote = null;
        if (bucket == "sat" && halalOnly && primary is not null && !primary.Raw.Fund.IsIslamic)
        {
            shariahReviewNote = SectorShariahReviewNote;
        }

        return (primary, alternatives, reasonAr, shariahReviewNote);
    }

    private static decimal ComputePercentileRank(decimal value, List<decimal> peers)
    {
        if (peers.Count <= 1) return 50m;
        var below = peers.Count(p => p < value);
        var equal = peers.Count(p => p == value);
        return ((below + 0.5m * Math.Max(0, equal - 1)) / (peers.Count - 1)) * 100m;
    }

    private async Task<List<FundPriceHistory>> GetCachedHistoryAsync(int fundId, CancellationToken ct)
    {
        var cacheKey = $"assistant_fund_hist_{fundId}";
        if (_cache.TryGetValue(cacheKey, out List<FundPriceHistory>? cached) && cached is not null)
            return cached;

        var list = await _historyRepo.GetByFundIdAsync(fundId, ct);
        var sorted = list
            .Where(h => h.Price > 0)
            .OrderBy(h => h.Date)
            .ToList();

        _cache.Set(cacheKey, sorted, TimeSpan.FromMinutes(15));
        return sorted;
    }

    private static decimal? ComputeYtdReturn(List<FundPriceHistory> hist, DateTime? latestDate, decimal? latestPrice)
    {
        if (hist.Count < 2 || !latestDate.HasValue || !latestPrice.HasValue || latestPrice.Value <= 0)
            return null;

        var targetYear = latestDate.Value.Year;
        var prevYearEnd = hist.LastOrDefault(h => h.Date.Year < targetYear);
        var basePoint = prevYearEnd ?? hist.FirstOrDefault(h => h.Date.Year == targetYear);
        if (basePoint is null || basePoint.Price <= 0 || basePoint.Date >= latestDate.Value)
            return null;

        return Math.Round(((latestPrice.Value - basePoint.Price) / basePoint.Price) * 100m, 1);
    }

    private static decimal? ComputeReturnSince(List<FundPriceHistory> hist, DateTime startDate, decimal? latestPrice)
    {
        if (hist.Count < 2 || !latestPrice.HasValue || latestPrice.Value <= 0)
            return null;

        var startPoint = hist.FirstOrDefault(h => h.Date.Date >= startDate)
                      ?? hist.LastOrDefault(h => h.Date.Date >= startDate.AddDays(-14));

        if (startPoint is null || startPoint.Price <= 0 || startPoint.Date.Date >= hist[^1].Date.Date)
            return null;

        return Math.Round(((latestPrice.Value - startPoint.Price) / startPoint.Price) * 100m, 1);
    }
}
