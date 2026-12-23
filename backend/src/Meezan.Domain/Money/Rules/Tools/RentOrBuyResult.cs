namespace Meezan.Domain.Money.Rules.Tools;

/// <param name="Difference">Positive when renting and investing the price is better.</param>
public sealed record RentOrBuyResult(double BuyGain, double RentGain, double Difference, double RentYield);
