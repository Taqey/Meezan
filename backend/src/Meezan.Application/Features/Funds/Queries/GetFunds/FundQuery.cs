using Meezan.Application.Features.Funds.Common.Dtos;

namespace Meezan.Application.Features.Funds.Queries.GetFunds;

public sealed record FundQuery(
    string? Category = null,
    bool? Shariah = null,
    string? Q = null,
    FundSort? Sort = null,
    int? Page = null,
    int? PageSize = null);
