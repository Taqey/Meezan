using System.Text.Json;

namespace Meezan.Seed.Reference;

/// <summary>From the class names of the old site to the nodes of the new fund tree. The one copy is reference.json.</summary>
public static class FundCategoryMap
{
    /// <param name="ids">Id of every node by its new slug.</param>
    public static IReadOnlyDictionary<string, int> Create(IReadOnlyDictionary<string, int> ids)
    {
        var map = new Dictionary<string, int>();
        Walk(ReferenceFile.Read().Items("fundCategories"));
        return map;

        void Walk(IEnumerable<JsonElement> level)
        {
            foreach (var node in level)
            {
                foreach (var source in node.Items("sourceSlugs")) map[source.GetString()!] = ids[node.RequiredText("slug")];
                Walk(node.Items("children"));
            }
        }
    }
}
