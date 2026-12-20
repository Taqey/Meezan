using Meezan.Domain.Entities;
using Meezan.Domain.Models;

namespace Meezan.Domain.Services;

public static class FundClassificationEvaluator
{
    public const string UnclassifiedSlug = "equity-unclassified";
    public const string SilverSlug = "silver";
    public const string CommoditiesSlug = "commodities";

    public static string MapSndukTopLevel(string? sndukType, FundType enumType)
    {
        var t = (sndukType ?? string.Empty).Trim().ToLowerInvariant();
        return t switch
        {
            "commodities" => SilverSlug,
            "index" => "equity",
            "equity" => "equity",
            "balanced" => "balanced",
            "fixed_income" => "fixed_income",
            "fixed_income_usd" => "fixed_income_usd",
            "money_market" => "money_market",
            "gold" => "gold",
            "silver" => SilverSlug,
            "capital_preservation" => "capital_preservation",
            _ => FundTypeCatalog.SlugFor(enumType) == "commodities" ? SilverSlug : FundTypeCatalog.SlugFor(enumType)
        };
    }

    public static string NormalizeAr(string? s)
        => FundTextNormalizer.NormalizeAr(s);

    public static bool KeywordHit(string normalizedText, string keyword)
        => FundTextNormalizer.KeywordHit(normalizedText, keyword);

    public static RuleShape? ParseRule(string? json)
        => FundTextNormalizer.ParseRule(json);

    public static string FundSearchText(Fund fund)
        => FundTextNormalizer.FundSearchText(fund);

    public static EffectiveClassification ResolveEffective(Fund fund, ClassificationContext ctx)
    {
        // 1. Manual assignment wins: latest manual Include.
        if (ctx.OverridesByFund.TryGetValue(fund.Id, out var list))
        {
            var manual = list.Where(o => o.Action == ClassificationOverrideAction.Include && !string.Equals(o.CreatedBy, "AutoSync", StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(o => o.CreatedAt).ThenByDescending(o => o.Id).FirstOrDefault();
            if (manual != null && ctx.ById.TryGetValue(manual.NodeId, out var mNode) && !mNode.IsDeleted)
            {
                var path = FundClassificationTreeEngine.BuildPath(mNode, ctx.ById);
                return new EffectiveClassification
                {
                    NodeId = mNode.Id,
                    Slug = mNode.Slug,
                    PathSlugs = path.Select(n => n.Slug).ToList(),
                    PathNamesAr = path.Select(n => n.NameAr).ToList(),
                    PathNamesEn = path.Select(n => n.NameEn).ToList(),
                    Source = "Manual",
                    Reason = "تعيين يدوي",
                    NeedsReview = mNode.RequiresChildSelection && !HasSelectedChild(fund.Id, mNode.Id, ctx),
                    ReviewReasons = mNode.RequiresChildSelection && !HasSelectedChild(fund.Id, mNode.Id, ctx)
                        ? new List<string> { "العقدة تتطلب اختيار تصنيف فرعي" } : new List<string>()
                };
            }

            // 2. Stored automatic result (written by sync / reclassify, recalculated regularly).
            var stored = list.Where(o => o.Action == ClassificationOverrideAction.Include && string.Equals(o.CreatedBy, "AutoSync", StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(o => o.CreatedAt).ThenByDescending(o => o.Id).FirstOrDefault();
            if (stored != null && ctx.ById.TryGetValue(stored.NodeId, out var sNode) && !sNode.IsDeleted)
            {
                var path = FundClassificationTreeEngine.BuildPath(sNode, ctx.ById);
                return new EffectiveClassification
                {
                    NodeId = sNode.Id,
                    Slug = sNode.Slug,
                    PathSlugs = path.Select(n => n.Slug).ToList(),
                    PathNamesAr = path.Select(n => n.NameAr).ToList(),
                    PathNamesEn = path.Select(n => n.NameEn).ToList(),
                    Source = "Auto",
                    Reason = FundAutoRuleEvaluator.LiveReason(fund, sNode),
                    NeedsReview = false,
                    ReviewReasons = new List<string>()
                };
            }
        }

        // 2. Automatic keyword rules (when enabled).
        if (ctx.AutoEnabled)
        {
            var auto = FundAutoRuleEvaluator.EvaluateAuto(fund, ctx);
            if (auto.Node != null)
                return auto.Result!;
            if (auto.Conflict != null)
            {
                var u = RequireNode(ctx, UnclassifiedSlug);
                if (u != null)
                {
                    var path = FundClassificationTreeEngine.BuildPath(u, ctx.ById);
                    return new EffectiveClassification
                    {
                        NodeId = u.Id,
                        Slug = u.Slug,
                        PathSlugs = path.Select(n => n.Slug).ToList(),
                        PathNamesAr = path.Select(n => n.NameAr).ToList(),
                        PathNamesEn = path.Select(n => n.NameEn).ToList(),
                        Source = "Auto",
                        Reason = auto.Conflict,
                        NeedsReview = true,
                        ReviewReasons = new List<string> { auto.Conflict }
                    };
                }
            }
            else if (auto.NoSignal && FundAutoRuleEvaluator.IsEquityLike(fund))
            {
                var u2 = RequireNode(ctx, UnclassifiedSlug);
                if (u2 != null)
                {
                    var path = FundClassificationTreeEngine.BuildPath(u2, ctx.ById);
                    return new EffectiveClassification
                    {
                        NodeId = u2.Id,
                        Slug = u2.Slug,
                        PathSlugs = path.Select(n => n.Slug).ToList(),
                        PathNamesAr = path.Select(n => n.NameAr).ToList(),
                        PathNamesEn = path.Select(n => n.NameEn).ToList(),
                        Source = "Auto",
                        Reason = "لا توجد إشارة تصنيف موثوقة",
                        NeedsReview = false,
                        ReviewReasons = new List<string>()
                    };
                }
            }
        }

        // 3. SNDUK baseline mapping.
        var topSlug = MapSndukTopLevel(null, fund.Type);
        if (string.Equals(topSlug, "unknown", StringComparison.OrdinalIgnoreCase) || !ctx.BySlug.TryGetValue(topSlug, out var top) || top.IsDeleted)
        {
            var u = RequireNode(ctx, UnclassifiedSlug);
            if (u != null)
            {
                var upath = FundClassificationTreeEngine.BuildPath(u, ctx.ById);
                return new EffectiveClassification
                {
                    NodeId = u.Id,
                    Slug = u.Slug,
                    PathSlugs = upath.Select(n => n.Slug).ToList(),
                    PathNamesAr = upath.Select(n => n.NameAr).ToList(),
                    PathNamesEn = upath.Select(n => n.NameEn).ToList(),
                    Source = "SNDUK",
                    Reason = "نوع SNDUK غير معروف ولا يوجد تعيين يدوي",
                    NeedsReview = true,
                    ReviewReasons = new List<string> { "نوع SNDUK غير معروف" }
                };
            }
            return new EffectiveClassification
            {
                NodeId = null,
                Slug = string.Empty,
                Source = "None",
                Reason = "نوع SNDUK غير معروف ولا يوجد تعيين يدوي",
                NeedsReview = true,
                ReviewReasons = new List<string> { "نوع SNDUK غير معروف" }
            };
        }

        var topPath = FundClassificationTreeEngine.BuildPath(top, ctx.ById);
        return new EffectiveClassification
        {
            NodeId = top.Id,
            Slug = top.Slug,
            PathSlugs = topPath.Select(n => n.Slug).ToList(),
            PathNamesAr = topPath.Select(n => n.NameAr).ToList(),
            PathNamesEn = topPath.Select(n => n.NameEn).ToList(),
            Source = "SNDUK",
            Reason = "تعيين SNDUK الأساسي",
            NeedsReview = top.RequiresChildSelection,
            ReviewReasons = top.RequiresChildSelection ? new List<string> { "العقدة تتطلب اختيار تصنيف فرعي" } : new List<string>()
        };
    }

    private static FundClassificationNode? RequireNode(ClassificationContext ctx, string slug)
        => ctx.BySlug.TryGetValue(slug, out var n) && !n.IsDeleted ? n : null;

    private static bool HasSelectedChild(int fundId, int nodeId, ClassificationContext ctx)
    {
        if (!ctx.OverridesByFund.TryGetValue(fundId, out var list)) return false;
        var desc = FundClassificationTreeEngine.DescendantIds(ctx.Nodes, nodeId);
        return list.Any(o => o.Action == ClassificationOverrideAction.Include && desc.Contains(o.NodeId));
    }
}
