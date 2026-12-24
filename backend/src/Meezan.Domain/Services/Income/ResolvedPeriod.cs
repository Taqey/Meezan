using Meezan.Domain.Enums.Money;

namespace Meezan.Domain.Services.Income;

/// <param name="ExpectedEnd">Exclusive. A month started by a payment goes on until the next one, so this is only a month later.</param>
public sealed record ResolvedPeriod(
    DateOnly Start,
    DateOnly ExpectedEnd,
    int DaysLeft,
    PeriodStart StartedBy,
    bool IsFirst);
