using Meezan.Domain.Money;

namespace Meezan.Application.V1.Contracts.Assistant;

public sealed record AllocationDto(
    AssetClass Bucket,
    decimal Percent,
    FundPickDto? Top = null,
    decimal? Owned = null);
