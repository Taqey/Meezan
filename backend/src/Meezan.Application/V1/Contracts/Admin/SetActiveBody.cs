namespace Meezan.Application.V1.Contracts.Admin;

public sealed record SetActiveBody(IReadOnlyList<string> Tickers, bool IsActive);
