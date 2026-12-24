using Meezan.Application.Features.Market.Common.Dtos;

namespace Meezan.Application.Features.Indices.Common.Dtos;

public sealed record IndexRowDto(
    string Code,
    string Name,
    int Stocks,
    IReadOnlyList<ChartRange> ChartRanges,
    decimal? Value = null,
    decimal? ChangePct = null);
