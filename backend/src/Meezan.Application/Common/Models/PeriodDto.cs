using Meezan.Domain.Enums.Money;

namespace Meezan.Application.Common.Models;

public sealed record PeriodDto(
    DateOnly Start,
    PeriodStart StartedBy,
    bool IsFirst,
    DateOnly? ExpectedEnd = null,
    int? DaysLeft = null);
