namespace Meezan.Domain.Services.Commitments;

/// <param name="DueOn">The due date it covered.</param>
public sealed record MonthTaskPayment(DateOnly On, DateOnly DueOn, decimal Amount);
