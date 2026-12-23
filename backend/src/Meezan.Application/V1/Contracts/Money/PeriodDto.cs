using Meezan.Domain.Money;

namespace Meezan.Application.V1.Contracts.Money;

public sealed record PeriodDto(
    DateOnly Start,
    PeriodStart StartedBy,
    bool IsFirst,
    bool PaydayWindow,
    DateOnly? ExpectedEnd = null,
    int? DaysLeft = null);
