using Meezan.Application.Features.Portfolio.Common.Dtos;

namespace Meezan.Application.Features.Portfolio.Queries.RankStocks;

/// <param name="Rows">Highest in the calculation first.</param>
/// <param name="SafeRate">The yearly rate they are measured against, after tax.</param>
public sealed record RankDto(IReadOnlyList<RankRowDto> Rows, IReadOnlyList<RefusedStockDto> Refused, decimal SafeRate);
