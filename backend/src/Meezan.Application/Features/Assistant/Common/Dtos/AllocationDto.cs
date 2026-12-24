using Meezan.Application.Features.Funds.Common.Dtos;
using Meezan.Domain.Enums.Money;

namespace Meezan.Application.Features.Assistant.Common.Dtos;

public sealed record AllocationDto(
    AssetClass Bucket,
    decimal Percent,
    FundPickDto? Top = null,
    decimal? Owned = null);
