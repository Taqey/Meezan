using Meezan.Application.Features.Assistant.Enums;
using Meezan.Application.Features.Assistant.Models.Buckets;
using Meezan.Application.Features.Funds.Listing.Dtos;

namespace Meezan.Application.Features.Assistant.Queries.RecommendFunds.Helpers;

public static class FundBucketCandidateFilter
{
    public static BucketCandidatesSelection SelectCandidates(
        string bucket,
        IReadOnlyList<FundListItemDto> allFunds,
        bool halalOnly)
    {
        var halalPool = halalOnly
            ? allFunds.Where(f => f.IsIslamic).ToList()
            : allFunds.ToList();

        List<FundListItemDto> candidates;
        string reasonAr;

        switch (FundRecommendationBucketParser.Parse(bucket))
        {
            case FundRecommendationBucket.FixedIncome:
                candidates = halalPool
                    .Where(f => string.Equals(f.TypeSlug, "money_market", StringComparison.OrdinalIgnoreCase)
                             || string.Equals(f.TypeSlug, "fixed_income", StringComparison.OrdinalIgnoreCase))
                    .ToList();
                reasonAr = halalOnly
                    ? "الأعلى في التقييم المتوازن (العام الحالي + آخر سنة + المدى الطويل) بين الصناديق النقدية والدخل الثابت الشرعية."
                    : "الأعلى في التقييم المتوازن (العام الحالي + آخر سنة + المدى الطويل) بين الصناديق النقدية والدخل الثابت.";
                break;

            case FundRecommendationBucket.CapitalPreservation:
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

            case FundRecommendationBucket.Balanced:
                candidates = halalPool
                    .Where(f => string.Equals(f.TypeSlug, "balanced", StringComparison.OrdinalIgnoreCase))
                    .ToList();
                reasonAr = halalOnly
                    ? "أفضل صندوق متوازن شرعي يجمع بين الأسهم والدخل الثابت عبر الفترات الزمنية."
                    : "أفضل صندوق متوازن يجمع بين النمو والدخل الثابت مع إعادة توازن تلقائية.";
                break;

            case FundRecommendationBucket.Gold:
                candidates = halalPool
                    .Where(f => string.Equals(f.TypeSlug, "gold", StringComparison.OrdinalIgnoreCase))
                    .ToList();
                reasonAr = "أفضل صندوق ذهب شرعي للتحوط ضد التضخم بمقارنة عادلة للقديم والحديث.";
                if (!halalOnly)
                    reasonAr = "أفضل صندوق ذهب للتحوط ضد التضخم بمقارنة عادلة للقديم والحديث.";
                break;

            case FundRecommendationBucket.Core:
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

            case FundRecommendationBucket.Satellite:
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
            candidates = halalPool.Count > 0 ? halalPool : allFunds.ToList();

        return new BucketCandidatesSelection(candidates, reasonAr);
    }
}
