namespace Meezan.Domain.Money.Rules.Tools;

public sealed record RentOrBuyInput(double Price, double MonthlyRent, double GrowthPercent, double ReturnPercent);
