using Meezan.Domain.Money;

namespace Meezan.Application.V1.Contracts.Money;

/// <summary>Usual income. The range is only for salaries: the days it usually arrives.</summary>
public sealed record IncomeSourceDto(
    IncomeKind Kind,
    decimal UsualAmount,
    int? FromDay = null,
    int? ToDay = null);
