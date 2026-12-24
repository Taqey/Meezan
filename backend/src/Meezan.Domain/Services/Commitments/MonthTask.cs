using Meezan.Domain.Enums.Money;

namespace Meezan.Domain.Services.Commitments;

/// <param name="Amount">What it takes from this month's money.</param>
/// <param name="Total">The whole payment, when earlier months already hold a part of it.</param>
public sealed record MonthTask(
    long CommitmentId,
    MonthTaskKind Kind,
    CommitmentType Type,
    string Name,
    decimal Amount,
    DateOnly DueOn,
    bool DueDayKnown,
    bool IsOverdue,
    bool IsDone,
    decimal? Total = null,
    double? Rate = null);
