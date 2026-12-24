using Meezan.Application.Common.Models;
using System.Globalization;
using System.Text.Json;

namespace Meezan.Infrastructure.DataSources.Catalog;

/// <summary>Where the page of each of our first 172 funds is. Funds added later are remembered in the database.</summary>
public static class FundPageCatalog
{
    public static IReadOnlyList<FoundFund> All { get; } = Read();

    private static List<FoundFund> Read()
    {
        using var file = typeof(FundPageCatalog).Assembly.GetManifestResourceStream("FundPages.json")!;
        return [.. JsonSerializer.Deserialize<List<FundPageEntry>>(file, JsonSerializerOptions.Web)!.Select(x => new FoundFund(x.Id.ToString(CultureInfo.InvariantCulture), x.Code, x.Code, FoundFundState.Ours, x.Code, x.Page))];
    }
}
