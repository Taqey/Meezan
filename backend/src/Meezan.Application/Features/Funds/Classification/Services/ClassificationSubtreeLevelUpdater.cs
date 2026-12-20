using Meezan.Domain.Entities;

namespace Meezan.Application.Features.Funds.Classification.Services;

public static class ClassificationSubtreeLevelUpdater
{
    public static void FixSubtreeLevels(
        int rootId,
        int level,
        Dictionary<int, List<FundClassificationNode>> byParent,
        DateTime now)
    {
        var stack = new Stack<(int Id, int Level)>();
        stack.Push((rootId, level));
        while (stack.Count > 0)
        {
            var (cur, lv) = stack.Pop();
            if (byParent.TryGetValue(cur, out var kids))
            {
                foreach (var k in kids)
                {
                    k.Level = lv + 1;
                    k.UpdatedAt = now;
                    k.UpdatedBy = "admin";
                    stack.Push((k.Id, lv + 1));
                }
            }
        }
    }

    public static void Relevel(
        int rootId,
        int level,
        Dictionary<int, FundClassificationNode> byId,
        HashSet<int> movedSubtreeIds,
        DateTime now)
    {
        if (!byId.TryGetValue(rootId, out var root)) return;
        root.Level = level;
        root.UpdatedAt = now;
        root.UpdatedBy = "admin";
        movedSubtreeIds.Add(rootId);

        foreach (var k in byId.Values.Where(n => n.ParentId == rootId).ToList())
        {
            Relevel(k.Id, level + 1, byId, movedSubtreeIds, now);
        }
    }
}
