using Meezan.Domain.Enums.Money;

namespace Meezan.Domain.Services.Income;

/// <param name="ExpectedEnd">Exclusive: the day the next money is expected.</param>
/// <param name="Share">The part of a normal month the first period covers, otherwise 1.</param>
public sealed record ResolvedPeriod(
    DateOnly Start,
    DateOnly ExpectedEnd,
    int DaysLeft,
    PeriodStart StartedBy,
    bool IsFirst,
    bool PaydayWindow,
    decimal Share);
