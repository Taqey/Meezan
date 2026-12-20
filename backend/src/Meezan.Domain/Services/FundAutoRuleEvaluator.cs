using Meezan.Domain.Entities;
using Meezan.Domain.Models;

namespace Meezan.Domain.Services;

internal static class FundAutoRuleEvaluator
{
    public static string LiveReason(Fund fund, FundClassificationNode node)
    {
        var text = FundTextNormalizer.FundSearchText(fund);
        var rule = FundTextNormalizer.ParseRule(node.AutoRuleJson);
        if (rule?.Keywords is { Length: > 0 })
        {
            foreach (var kw in rule.Keywords)
            {
                if (FundTextNormalizer.KeywordHit(text, kw)) return $"طابق '{kw}' في الاسم/الوصف";
            }
        }
        if (string.Equals(node.Slug, FundClassificationEvaluator.UnclassifiedSlug, StringComparison.OrdinalIgnoreCase))
            return "لا توجد إشارة تصنيف موثوقة";
        return "تصنيف تلقائي";
    }

    public static bool IsEquityLike(Fund fund)
        => fund.Type == FundType.Equity || fund.Type == FundType.Index;

    public static AutoOutcome EvaluateAuto(Fund fund, ClassificationContext ctx)
    {
        var outcome = new AutoOutcome();
        var text = FundTextNormalizer.FundSearchText(fund);
        bool equityLike = IsEquityLike(fund);

        var indexMatches = new List<(FundClassificationNode Node, string Keyword)>();
        var sectorMatches = new List<(FundClassificationNode Node, string Keyword)>();

        if (ctx.BySlug.TryGetValue("index", out var indexNode) && !indexNode.IsDeleted)
        {
            foreach (var child in ctx.Nodes.Where(n => n.ParentId == indexNode.Id && !n.IsDeleted && n.AutoClassificationEnabled))
            {
                var rule = FundTextNormalizer.ParseRule(child.AutoRuleJson);
                if (rule?.Keywords == null || rule.Keywords.Length == 0) continue;
                foreach (var kw in rule.Keywords)
                {
                    if (FundTextNormalizer.KeywordHit(text, kw)) { indexMatches.Add((child, kw)); break; }
                }
            }
            if (fund.Type == FundType.Index && indexMatches.Count == 0)
            {
                indexMatches.Add((null!, "snduk:index"));
            }
        }

        if (ctx.BySlug.TryGetValue("sector", out var sectorNode) && !sectorNode.IsDeleted)
        {
            foreach (var child in ctx.Nodes.Where(n => n.ParentId == sectorNode.Id && !n.IsDeleted && n.AutoClassificationEnabled))
            {
                var rule = FundTextNormalizer.ParseRule(child.AutoRuleJson);
                if (rule?.Keywords == null || rule.Keywords.Length == 0) continue;
                foreach (var kw in rule.Keywords)
                {
                    if (FundTextNormalizer.KeywordHit(text, kw)) { sectorMatches.Add((child, kw)); break; }
                }
            }
        }

        FundClassificationNode? activeByRule = null;
        if (ctx.BySlug.TryGetValue("active", out var activeNode) && !activeNode.IsDeleted && activeNode.AutoClassificationEnabled)
        {
            var rule = FundTextNormalizer.ParseRule(activeNode.AutoRuleJson);
            if (rule?.Keywords is { Length: > 0 })
            {
                foreach (var kw in rule.Keywords)
                {
                    if (FundTextNormalizer.KeywordHit(text, kw)) { activeByRule = activeNode; break; }
                }
            }
        }

        if (!equityLike)
        {
            var topSlug = FundClassificationEvaluator.MapSndukTopLevel(null, fund.Type);
            if (ctx.BySlug.TryGetValue(topSlug, out var top) && !top.IsDeleted)
            {
                var hits = new List<FundClassificationNode>();
                foreach (var child in ctx.Nodes.Where(n => n.ParentId == top.Id && !n.IsDeleted && n.AutoClassificationEnabled))
                {
                    var rule = FundTextNormalizer.ParseRule(child.AutoRuleJson);
                    if (rule?.Keywords == null || rule.Keywords.Length == 0) continue;
                    foreach (var kw in rule.Keywords)
                    {
                        if (FundTextNormalizer.KeywordHit(text, kw)) { hits.Add(child); break; }
                    }
                }
                if (hits.Count == 1)
                {
                    var path = FundClassificationTreeEngine.BuildPath(hits[0], ctx.ById);
                    outcome.Node = hits[0];
                    outcome.Result = ToEffective(hits[0], path, "Auto", $"طابق '{hits[0].Slug}' في الاسم/الوصف");
                    return outcome;
                }
                if (hits.Count > 1)
                {
                    outcome.Conflict = $"إشارات متضاربة: {string.Join("، ", hits.Select(h => h.NameAr))}";
                    return outcome;
                }
            }
            outcome.NoSignal = false;
            return outcome;
        }

        var realIndex = indexMatches.Where(m => m.Node != null).ToList();
        var genericIndexOnly = indexMatches.Count == 1 && indexMatches[0].Node == null;

        if (realIndex.Select(m => m.Node.Id).Distinct().Count() > 1)
        {
            outcome.Conflict = $"إشارات مؤشر متضاربة: {string.Join("، ", realIndex.Select(m => m.Node.NameAr).Distinct())}";
            return outcome;
        }
        if (realIndex.Count >= 1 && sectorMatches.Count >= 1)
        {
            outcome.Conflict = $"إشارتا مؤشر وقطاع معاً: {realIndex[0].Node.NameAr} + {sectorMatches[0].Node.NameAr}";
            return outcome;
        }
        if (sectorMatches.Select(m => m.Node.Id).Distinct().Count() > 1)
        {
            outcome.Conflict = $"إشارات قطاعية متضاربة: {string.Join("، ", sectorMatches.Select(m => m.Node.NameAr).Distinct())}";
            return outcome;
        }
        if (realIndex.Count == 1 && sectorMatches.Count == 0)
        {
            var path = FundClassificationTreeEngine.BuildPath(realIndex[0].Node, ctx.ById);
            outcome.Node = realIndex[0].Node;
            outcome.Result = ToEffective(realIndex[0].Node, path, "Auto", $"طابق '{realIndex[0].Keyword}' في الاسم/الوصف");
            return outcome;
        }
        if (sectorMatches.Count == 1 && realIndex.Count == 0 && !genericIndexOnly)
        {
            var path = FundClassificationTreeEngine.BuildPath(sectorMatches[0].Node, ctx.ById);
            outcome.Node = sectorMatches[0].Node;
            outcome.Result = ToEffective(sectorMatches[0].Node, path, "Auto", $"طابق '{sectorMatches[0].Keyword}' في الاسم/الوصف");
            return outcome;
        }
        if (activeByRule != null && realIndex.Count == 0 && sectorMatches.Count == 0)
        {
            var path = FundClassificationTreeEngine.BuildPath(activeByRule, ctx.ById);
            outcome.Node = activeByRule;
            outcome.Result = ToEffective(activeByRule, path, "Auto", "طابق قاعدة النشط المخصصة");
            return outcome;
        }
        if (genericIndexOnly)
        {
            outcome.Conflict = "إشارة مؤشر SNDUK بدون مؤشر محدد في الاسم/الوصف";
            return outcome;
        }
        outcome.NoSignal = true;
        return outcome;
    }

    public static EffectiveClassification ToEffective(
        FundClassificationNode node,
        List<FundClassificationNode> path,
        string source,
        string reason)
        => new()
        {
            NodeId = node.Id,
            Slug = node.Slug,
            PathSlugs = path.Select(n => n.Slug).ToList(),
            PathNamesAr = path.Select(n => n.NameAr).ToList(),
            PathNamesEn = path.Select(n => n.NameEn).ToList(),
            Source = source,
            Reason = reason,
            NeedsReview = false,
            ReviewReasons = new List<string>()
        };
}
