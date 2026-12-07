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

    private sealed record FundPerfStats(
        FundListItemDto Fund,
        List<FundPriceHistory> History,
        DateTime? EarliestDate,
        DateTime? LatestDate,
        decimal? LatestPrice,
        decimal? YtdReturnPct,
        decimal? CommonPeriodReturnPct);

    /// <summary>
    /// Recommends a distinct #1 ranked fund (plus a #2 alternative) for each requested portfolio bucket
    /// ranked fairly by YTD return + Common-Period return starting from the newest peer's inception date.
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
                usedIds.Add(pick.Primary.Fund.Id);
                output.Add(new
                {
                    bucket,
                    fund = pick.Primary.Fund,
                    alternative = pick.Alternative?.Fund,
                    ytdReturnPct = pick.Primary.YtdReturnPct,
                    commonPeriodReturnPct = pick.Primary.CommonPeriodReturnPct,
                    commonStartYear = pick.CommonStartYear,
                    altYtdReturnPct = pick.Alternative?.YtdReturnPct,
                    altCommonPeriodReturnPct = pick.Alternative?.CommonPeriodReturnPct,
                    reasonAr = pick.ReasonAr,
                    shariahReviewNote = pick.ShariahReviewNote
                });
            }
        }

        return Ok(new { recommendations = output });
    }

    private async Task<(FundPerfStats? Primary, FundPerfStats? Alternative, int? CommonStartYear, string ReasonAr, string? ShariahReviewNote)> PickForBucketAsync(
        string bucket,
        List<FundListItemDto> allFunds,
        bool halalOnly,
        HashSet<int> usedIds,
        CancellationToken ct)
    {
        var halalPool = halalOnly ? allFunds.Where(f => f.IsIslamic).ToList() : allFunds;
        List<FundListItemDto> candidates;
        string baseReason;

        switch (bucket)
        {
            case "fi":
                candidates = halalPool
                    .Where(f => string.Equals(f.TypeSlug, "money_market", StringComparison.OrdinalIgnoreCase)
                             || string.Equals(f.TypeSlug, "fixed_income", StringComparison.OrdinalIgnoreCase))
                    .ToList();
                baseReason = halalOnly
                    ? "الأعلى في عائد العام الحالي والفترة المشتركة بين الصناديق النقدية والدخل الثابت الشرعية"
                    : "الأعلى في عائد العام الحالي والفترة المشتركة بين الصناديق النقدية والدخل الثابت";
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
                    baseReason = "أقرب بديل متوافق مع الشريعة لحفظ رأس المال (نقدي/دخل ثابت شرعي لعدم توفر صناديق حفظ رأس مال شرعية حالياً)";
                }
                else
                {
                    baseReason = "الأعلى أداءً في فئة الحفاظ على رأس المال";
                }
                break;

            case "balanced":
                candidates = halalPool
                    .Where(f => string.Equals(f.TypeSlug, "balanced", StringComparison.OrdinalIgnoreCase))
                    .ToList();
                baseReason = halalOnly
                    ? "أفضل صندوق متوازن شرعي يجمع بين الأسهم والدخل الثابت"
                    : "أفضل صندوق متوازن يجمع بين النمو والدخل الثابت مع إعادة توازن تلقائية";
                break;

            case "gold":
                candidates = halalPool
                    .Where(f => string.Equals(f.TypeSlug, "gold", StringComparison.OrdinalIgnoreCase))
                    .ToList();
                baseReason = halalOnly
                    ? "أفضل صندوق ذهب شرعي للتحوط ضد التضخم"
                    : "أفضل صندوق ذهب للتحوط ضد التضخم وتقلبات العملة";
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
                baseReason = halalOnly
                    ? "الأعلى أداءً في عائد العام الحالي والفترة المشتركة بين صناديق المؤشرات الشرعية"
                    : "الأعلى أداءً في عائد العام الحالي والفترة المشتركة بين صناديق المؤشرات الرئيسية";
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

                baseReason = "الأعلى أداءً في عائد العام الحالي والفترة المشتركة بين الصناديق القطاعية";
                break;

            default:
                candidates = halalPool;
                baseReason = "الأعلى أداءً في الفئة المختارة";
                break;
        }

        if (candidates.Count == 0)
            candidates = halalPool.Count > 0 ? halalPool : allFunds;

        // Limit history fetch to top 15 candidates by 1Y/TotalScore for speed
        var shortlist = candidates
            .OrderByDescending(f => (f.TotalScore ?? 0m) * 10m + (f.Return1Y ?? -999m))
            .Take(15)
            .ToList();

        var rawStats = new List<(FundListItemDto Fund, List<FundPriceHistory> History, DateTime? Earliest, DateTime? Latest, decimal? LatestPrice, decimal? Ytd)>();
        foreach (var fund in shortlist)
        {
            var hist = await GetCachedHistoryAsync(fund.Id, ct);
            DateTime? earliest = hist.Count > 0 ? hist[0].Date.Date : null;
            DateTime? latest = hist.Count > 0 ? hist[^1].Date.Date : null;
            decimal? latestPrice = hist.Count > 0 ? hist[^1].Price : fund.CurrentPrice;
            decimal? ytd = ComputeYtdReturn(hist, latest, latestPrice);
            rawStats.Add((fund, hist, earliest, latest, latestPrice, ytd));
        }

        // Common comparison start date = newest fund inception date among peers with >= 45 days of data
        var eligibleStarts = rawStats
            .Where(s => s.Earliest.HasValue && s.Latest.HasValue && (s.Latest.Value - s.Earliest.Value).TotalDays >= 45)
            .Select(s => s.Earliest!.Value)
            .ToList();

        DateTime? commonStart = eligibleStarts.Count > 0 ? eligibleStarts.Max() : null;
        int? commonStartYear = commonStart?.Year;

        var perfList = rawStats.Select(s =>
        {
            decimal? commonRet = commonStart.HasValue
                ? ComputeReturnSince(s.History, commonStart.Value, s.LatestPrice)
                : null;
            return new FundPerfStats(s.Fund, s.History, s.Earliest, s.Latest, s.LatestPrice, s.Ytd, commonRet);
        }).ToList();

        decimal CompositeScore(FundPerfStats p)
        {
            if (p.YtdReturnPct.HasValue && p.CommonPeriodReturnPct.HasValue)
                return 0.55m * p.YtdReturnPct.Value + 0.45m * p.CommonPeriodReturnPct.Value;
            if (p.YtdReturnPct.HasValue)
                return p.YtdReturnPct.Value;
            if (p.Fund.Return1Y.HasValue)
                return p.Fund.Return1Y.Value;
            return p.Fund.TotalScore ?? -999m;
        }

        var ranked = perfList
            .OrderByDescending(p => p.YtdReturnPct.HasValue || p.CommonPeriodReturnPct.HasValue ? 1 : 0)
            .ThenByDescending(CompositeScore)
            .ToList();

        var primary = ranked.FirstOrDefault(p => !usedIds.Contains(p.Fund.Id)) ?? ranked.FirstOrDefault();
        var alternative = primary is null
            ? null
            : ranked.FirstOrDefault(p => p.Fund.Id != primary.Fund.Id && !usedIds.Contains(p.Fund.Id));

        string? shariahReviewNote = null;
        if (bucket == "sat" && halalOnly && primary is not null && !primary.Fund.IsIslamic)
        {
            shariahReviewNote = SectorShariahReviewNote;
        }

        var reasonAr = commonStartYear.HasValue
            ? $"{baseReason} (مقارنة عادلة منذ {commonStartYear.Value})."
            : $"{baseReason}.";

        return (primary, alternative, commonStartYear, reasonAr, shariahReviewNote);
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
