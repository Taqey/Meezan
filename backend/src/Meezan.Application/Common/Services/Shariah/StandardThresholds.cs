namespace Meezan.Application.Common.Services.Shariah;

public sealed record StandardThresholds(
    decimal ProhibitedRevenueMax,
    decimal DebtMax,
    decimal ProhibitedInvestmentsMax,
    decimal CashMax);
