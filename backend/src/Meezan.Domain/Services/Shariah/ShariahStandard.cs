namespace Meezan.Domain.Services.Shariah;

/// <param name="MaxIncome">Prohibited income, percent of revenue. Null for the scholars, who only look at debt.</param>
/// <param name="MaxDebt">Interest-bearing debt, percent of assets.</param>
public sealed record ShariahStandard(string Key, decimal? MaxIncome, decimal MaxDebt);
