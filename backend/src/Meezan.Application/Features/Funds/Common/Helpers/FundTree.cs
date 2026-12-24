using Meezan.Application.Features.Funds.Common.Dtos;
using Meezan.Application.Features.Funds.Common.Models;

namespace Meezan.Application.Features.Funds.Common.Helpers;

public static class FundTree
{
    /// <summary>The slug and everything below it.</summary>
    public static HashSet<string> Under(string slug, IReadOnlyList<FundCategoryNode> nodes)
    {
        var slugs = new HashSet<string> { slug };
        bool grew;
        do
        {
            grew = false;
            foreach (var node in nodes) grew |= node.Parent is not null && slugs.Contains(node.Parent) && slugs.Add(node.Slug);
        }
        while (grew);
        return slugs;
    }

    public static IReadOnlyList<FundCategoryDto> WithCounts(IReadOnlyList<FundCategoryNode> nodes, IReadOnlyList<FundCard> funds) =>
        [.. nodes.Select(node =>
        {
            var slugs = Under(node.Slug, nodes);
            var inside = funds.Where(f => slugs.Contains(f.Category)).ToList();
            return new FundCategoryDto(node.Slug, node.Name, inside.Count, inside.Count(f => f.IsShariah), node.Parent, node.Note);
        })];
}
