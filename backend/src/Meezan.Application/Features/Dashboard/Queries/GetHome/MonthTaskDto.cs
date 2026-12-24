using Meezan.Domain.Enums.Money;

namespace Meezan.Application.Features.Dashboard.Queries.GetHome;

/// <summary>One thing to do with this month's money. Done ones stay until the month ends.</summary>
/// <param name="Amount">What it takes from this month's money.</param>
/// <param name="Total">The whole payment, when earlier months already hold a part of it.</param>
/// <param name="Rate">Yearly interest, when it is known.</param>
public sealed record MonthTaskDto(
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
    decimal? Rate = null);
