using Meezan.Domain.Enums.Stocks;

namespace Meezan.Application.Features.Stocks.Queries.GetStock;

public sealed record FairValueDto(
    FairMethod Method,
    decimal Value,
    decimal GapPct,
    decimal? GrowthPct = null);
