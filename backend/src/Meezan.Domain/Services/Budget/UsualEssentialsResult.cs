namespace Meezan.Domain.Services.Budget;

/// <param name="IsEstimate">A guess: neither told nor recorded.</param>
/// <param name="Spent">What is really spent, when it is more than 15% away from what the user said. They decide.</param>
public sealed record UsualEssentialsResult(decimal Amount, bool IsEstimate, decimal? Spent = null);
