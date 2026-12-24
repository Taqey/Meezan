using Meezan.Application.Features.Portfolio.Common.Dtos;
using Meezan.Application.Features.Portfolio.Common.Models;

namespace Meezan.Application.Features.Portfolio.Common.Helpers;

public static class Refusals
{
    public static IReadOnlyList<RefusedStockDto> Of(PortfolioRisk risk, IReadOnlyDictionary<string, string> names) =>
        [.. risk.Refused.Select(x => new RefusedStockDto(x.Key, names.GetValueOrDefault(x.Key, x.Key), x.Value))];
}
