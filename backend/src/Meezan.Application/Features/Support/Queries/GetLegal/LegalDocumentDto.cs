using Meezan.Domain.App;

namespace Meezan.Application.Features.Support.Queries.GetLegal;

public sealed record LegalDocumentDto(
    LegalKind Kind,
    int Version,
    IReadOnlyList<LegalSectionDto> Sections);
