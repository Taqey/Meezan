namespace Meezan.Application.Features.Funds.Queries.GetFundAbout;

/// <summary>What the prospectus lets a fund hold of one kind, as a share of its assets.</summary>
/// <param name="Min">0 when there is no least share.</param>
/// <param name="Max">100 when there is no largest share.</param>
/// <param name="IsDefensive">Cash and debt: what the fund moves to when the market is rough.</param>
public sealed record FundLimitDto(
    string Name,
    decimal Min,
    decimal Max,
    bool IsDefensive,
    string? Note = null);
