using Meezan.Application.Features.DataSources.Common.Models;
using System.Text.Json;

namespace Meezan.UnitTests.Application;

/// <summary>Our 186 funds as they are stored.</summary>
internal static class OurFunds
{
    public static IReadOnlyList<FundIdentity> All { get; } =
        JsonSerializer.Deserialize<List<FundIdentity>>(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Cases", "funds.json")), JsonSerializerOptions.Web)!;

    public static FundIdentity Get(string code) => All.Single(x => x.Code == code);
}
