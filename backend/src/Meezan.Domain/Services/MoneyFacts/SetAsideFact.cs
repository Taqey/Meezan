namespace Meezan.Domain.Services.MoneyFacts;

/// <summary>The user said this month's share is put aside. It is still in the money in hand.</summary>
public sealed record SetAsideFact(long CommitmentId, DateOnly On);
