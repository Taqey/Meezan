using Meezan.Application.Common.Interfaces.Caching;

namespace Meezan.Application.Common.Admin;

public static class FundTags
{
    /// <summary>The lists, the category tree, and the pages of these funds.</summary>
    public static string[] For(IEnumerable<string> codes) => [CacheTags.Funds, .. codes.Select(CacheTags.Fund)];
}
