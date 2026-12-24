using Meezan.Domain.Enums.Money;

namespace Meezan.Application.Features.Income.Common.Dtos;

/// <summary>Usual income. The range is only for salaries: the days it usually arrives.</summary>
public sealed record IncomeSourceDto(
    IncomeKind Kind,
    decimal UsualAmount,
    int? FromDay = null,
    int? ToDay = null);
