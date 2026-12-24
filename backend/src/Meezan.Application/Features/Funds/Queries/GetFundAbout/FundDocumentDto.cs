namespace Meezan.Application.Features.Funds.Queries.GetFundAbout;

/// <param name="Name">Missing for the prospectus itself.</param>
public sealed record FundDocumentDto(
    string Url,
    string? Name = null);
