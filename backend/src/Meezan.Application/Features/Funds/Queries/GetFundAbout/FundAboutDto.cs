using Meezan.Application.Features.Funds.Common.Dtos;

namespace Meezan.Application.Features.Funds.Queries.GetFundAbout;

/// <param name="Limits">Empty when nobody has checked the limits of this fund yet.</param>
public sealed record FundAboutDto(
    IReadOnlyList<FundLimitDto> Limits,
    IReadOnlyList<string> Rules,
    IReadOnlyList<FundDocumentDto> Documents,
    IReadOnlyList<FundPickDto> Similar,
    string? Description = null);
