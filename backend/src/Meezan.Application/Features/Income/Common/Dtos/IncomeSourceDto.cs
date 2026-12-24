using Meezan.Domain.Enums.Money;

namespace Meezan.Application.Features.Income.Common.Dtos;

/// <summary>What usually comes in a month. A salary follows the last one recorded.</summary>
public sealed record IncomeSourceDto(
    IncomeKind Kind,
    decimal UsualAmount);
