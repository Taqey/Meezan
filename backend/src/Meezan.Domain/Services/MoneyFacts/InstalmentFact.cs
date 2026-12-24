namespace Meezan.Domain.Services.MoneyFacts;

/// <param name="DueOn">The due date it covered.</param>
/// <param name="ReservedBefore">Set aside in earlier months, so only the rest leaves the money in hand.</param>
public sealed record InstalmentFact(long CommitmentId, DateOnly On, decimal Amount, decimal ReservedBefore, DateOnly DueOn = default)
{
    public decimal FromHand => Math.Max(0, Amount - ReservedBefore);
}
