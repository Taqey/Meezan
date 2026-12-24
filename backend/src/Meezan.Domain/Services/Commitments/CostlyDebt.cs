namespace Meezan.Domain.Services.Commitments;

/// <param name="Rate">Yearly, in percent.</param>
public sealed record CostlyDebt(string Name, double Rate);
