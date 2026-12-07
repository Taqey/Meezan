using MediatR;
using Meezan.Application.Features.Funds.Listing.Dtos;
using Meezan.Application.Features.Funds.Listing.Queries.GetFunds;
using Microsoft.AspNetCore.Mvc;

namespace Meezan.WebApi.Controllers.Public;

[ApiController]
[Route("api/public/assistant")]
public class AssistantRecommendController : ControllerBase
{
    private const string SectorShariahReviewNote =
        "ملحوظة شرعية: لم يُذكر رسمياً في بيانات الصناديق القطاعية ما إذا كانت متوافقة مع الشريعة أم لا — يُرجى مراجعة شرعية هذا الصندوق مع مختص شرعي قبل الشراء.";

    private readonly ISender _sender;

    public AssistantRecommendController(ISender sender)
    {
        _sender = sender;
    }

    public sealed record RecommendFundsRequest(List<string> Buckets, bool HalalOnly = true);

    /// <summary>
    /// Recommends a distinct #1 ranked fund (plus a #2 alternative) for each requested portfolio bucket
    /// (fi, capital_preservation, balanced, gold, core, sat) without duplicating #1 picks across buckets.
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

        // Fetch full catalog in pages of 100 (PageSize validator enforces 1..100).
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
            var pick = PickForBucket(bucket, allFunds, req.HalalOnly, usedIds);
            if (pick.Primary is not null)
            {
                usedIds.Add(pick.Primary.Id);
                output.Add(new
                {
                    bucket,
                    fund = pick.Primary,
                    alternative = pick.Alternative,
                    reasonAr = pick.ReasonAr,
                    shariahReviewNote = pick.ShariahReviewNote
                });
            }
        }

        return Ok(new { recommendations = output });
    }

    private static (FundListItemDto? Primary, FundListItemDto? Alternative, string ReasonAr, string? ShariahReviewNote) PickForBucket(
        string bucket,
        List<FundListItemDto> allFunds,
        bool halalOnly,
        HashSet<int> usedIds)
    {
        static decimal RankScore(FundListItemDto f) =>
            (f.TotalScore ?? 0m) * 10m + (f.Return1Y ?? -999m);

        var halalPool = halalOnly ? allFunds.Where(f => f.IsIslamic).ToList() : allFunds;
        List<FundListItemDto> candidates;
        string reasonAr;
        string? shariahReviewNote = null;

        switch (bucket)
        {
            case "fi":
                candidates = halalPool
                    .Where(f => string.Equals(f.TypeSlug, "money_market", StringComparison.OrdinalIgnoreCase)
                             || string.Equals(f.TypeSlug, "fixed_income", StringComparison.OrdinalIgnoreCase))
                    .ToList();
                reasonAr = halalOnly
                    ? "الأعلى تقييماً وعائداً بين الصناديق النقدية والدخل الثابت المتوافقة مع الشريعة."
                    : "الأعلى تقييماً وعائداً بين الصناديق النقدية والدخل الثابت للسيولة والأمان.";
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
                    reasonAr = "أعلى صندوق في فئة الحفاظ على رأس المال لحماية أصل الاستثمار.";
                }
                break;

            case "balanced":
                candidates = halalPool
                    .Where(f => string.Equals(f.TypeSlug, "balanced", StringComparison.OrdinalIgnoreCase))
                    .ToList();
                reasonAr = halalOnly
                    ? "أفضل صندوق متوازن متوافق مع الشريعة يجمع بين الأسهم والدخل الثابت."
                    : "أفضل صندوق متوازن يجمع بين النمو والدخل الثابت مع إعادة توازن تلقائية.";
                break;

            case "gold":
                candidates = halalPool
                    .Where(f => string.Equals(f.TypeSlug, "gold", StringComparison.OrdinalIgnoreCase))
                    .ToList();
                reasonAr = halalOnly
                    ? "أعلى صندوق ذهب متوافق مع الشريعة للتحوط ضد التضخم."
                    : "أعلى صندوق ذهب للتحوط ضد التضخم وتقلبات العملة.";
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
                    ? "أفضل صندوق مؤشر/أسهم رئيسي متوافق مع الشريعة للنمو طويل الأجل."
                    : "أفضل صندوق مؤشر أسهم رئيسي للنمو طويل الأجل.";
                break;

            case "sat":
                // Sector funds in Egypt are not formally tagged Islamic; allow sector-* even when halalOnly
                // and attach an explicit Shariah review advisory when the picked fund is not tagged IsIslamic.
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

                reasonAr = "أعلى صندوق قطاعي/نمو تقييماً لتعزيز العائد على الأفق الطويل.";
                break;

            default:
                candidates = halalPool;
                reasonAr = "أعلى صندوق تقييماً في الفئة المختارة.";
                break;
        }

        if (candidates.Count == 0)
            candidates = halalPool.Count > 0 ? halalPool : allFunds;

        var ranked = candidates
            .OrderByDescending(f => f.Return1Y.HasValue || f.TotalScore.HasValue ? 1 : 0)
            .ThenByDescending(RankScore)
            .ToList();

        var primary = ranked.FirstOrDefault(f => !usedIds.Contains(f.Id)) ?? ranked.FirstOrDefault();
        var alternative = primary is null
            ? null
            : ranked.FirstOrDefault(f => f.Id != primary.Id && !usedIds.Contains(f.Id));

        if (bucket == "sat" && halalOnly && primary is not null && !primary.IsIslamic)
        {
            shariahReviewNote = SectorShariahReviewNote;
        }

        return (primary, alternative, reasonAr, shariahReviewNote);
    }
}
