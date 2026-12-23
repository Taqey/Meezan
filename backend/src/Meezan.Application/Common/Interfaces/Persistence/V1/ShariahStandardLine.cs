namespace Meezan.Application.Common.Interfaces.Persistence.V1;

/// <param name="Result">pass, fail or noData.</param>
public sealed record ShariahStandardLine(string Key, string Result, decimal? MaxIncome, decimal? MaxDebt, decimal? Income, decimal? Debt);
