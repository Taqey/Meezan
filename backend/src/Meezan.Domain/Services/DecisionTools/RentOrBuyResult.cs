namespace Meezan.Domain.Services.DecisionTools;

/// <param name="Difference">Positive when renting and investing the price is better.</param>
public sealed record RentOrBuyResult(double BuyGain, double RentGain, double Difference, double RentYield);
