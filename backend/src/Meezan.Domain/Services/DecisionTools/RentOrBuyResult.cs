namespace Meezan.Domain.Services.DecisionTools;

/// <param name="GrowthNeeded">The yearly rise of the price above which buying wins.</param>
public sealed record RentOrBuyResult(double RentSaved, double RentGain, double RentYield, double GrowthNeeded);
