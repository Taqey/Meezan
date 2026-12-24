using Meezan.Application.Common.Interfaces.Caching.V1;

namespace Meezan.Application.V1.Admin.Common;

public static class FundTags
{
    /// <summary>The lists, the category tree, and the pages of these funds.</summary>
    public static string[] For(IEnumerable<string> codes) => [CacheTags.Funds, .. codes.Select(CacheTags.Fund)];
}
