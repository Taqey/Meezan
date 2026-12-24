namespace Meezan.Domain.Services.DecisionTools;

public sealed record RentOrBuyInput(double Price, double MonthlyRent, double GrowthPercent, double ReturnPercent);
