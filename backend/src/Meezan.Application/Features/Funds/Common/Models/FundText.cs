using Meezan.Application.Features.Funds.Queries.GetFundAbout;

namespace Meezan.Application.Features.Funds.Common.Models;

/// <summary>What is written about a fund, in the language of the reader.</summary>
/// <param name="Similar">Codes, best match first.</param>
public sealed record FundText(
    string? Description,
    IReadOnlyList<FundLimitDto> Limits,
    IReadOnlyList<string> Rules,
    IReadOnlyList<FundDocumentDto> Documents,
    IReadOnlyList<string> Similar)
{
    public static readonly FundText None = new(null, [], [], [], []);
}
