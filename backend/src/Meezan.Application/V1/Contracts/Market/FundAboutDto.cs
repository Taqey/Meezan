using Meezan.Application.V1.Contracts.Assistant;

namespace Meezan.Application.V1.Contracts.Market;

public sealed record FundAboutDto(
    IReadOnlyList<FundPickDto> Similar,
    string? Description = null);
