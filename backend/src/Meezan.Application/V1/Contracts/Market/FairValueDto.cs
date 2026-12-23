using Meezan.Domain.Market;

namespace Meezan.Application.V1.Contracts.Market;

public sealed record FairValueDto(
    FairMethod Method,
    decimal Value,
    decimal GapPct,
    decimal? GrowthPct = null);
