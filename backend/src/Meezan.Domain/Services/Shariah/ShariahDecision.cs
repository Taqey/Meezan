using Meezan.Domain.Enums.Shariah;

namespace Meezan.Domain.Services.Shariah;

/// <summary>A company's own Shariah board settles it. Otherwise one trusted source or one standard is enough, unless the core activity itself is prohibited.</summary>
public static class ShariahDecision
{
    public static ShariahDecisionResult Decide(IReadOnlyCollection<ShariahView> sources, IReadOnlyCollection<ShariahView> standards, bool? activityOk, bool hasBoard = false)
    {
        if (hasBoard) return new(ShariahState.Compliant, [ShariahBoards.Key]);
        if (activityOk == false) return new(ShariahState.NonCompliant, []);

        string[] decidedBy = [.. sources.Concat(standards).Where(v => v.State == OpinionState.Compliant).Select(v => v.Key)];
        if (decidedBy.Length > 0) return new(ShariahState.Compliant, decidedBy);
        return new(sources.Any(v => v.State == OpinionState.NonCompliant) ? ShariahState.NonCompliant : ShariahState.Unknown, []);
    }
}
