using Meezan.Domain.Enums.Platform;

namespace Meezan.Application.Features.Support.Queries.GetLegal;

public sealed record LegalDocumentDto(
    LegalKind Kind,
    int Version,
    IReadOnlyList<LegalSectionDto> Sections);
