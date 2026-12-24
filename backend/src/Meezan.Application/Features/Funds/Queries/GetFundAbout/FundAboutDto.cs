using Meezan.Application.Features.Funds.Common.Dtos;

namespace Meezan.Application.Features.Funds.Queries.GetFundAbout;

public sealed record FundAboutDto(
    IReadOnlyList<FundPickDto> Similar,
    string? Description = null);
