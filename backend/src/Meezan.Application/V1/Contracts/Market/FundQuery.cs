namespace Meezan.Application.V1.Contracts.Market;

public sealed record FundQuery(
    string? Category = null,
    bool? Shariah = null,
    string? Q = null,
    FundSort? Sort = null,
    int? Page = null,
    int? PageSize = null);
