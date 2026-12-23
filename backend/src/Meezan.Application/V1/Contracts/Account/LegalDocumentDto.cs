using Meezan.Domain.App;

namespace Meezan.Application.V1.Contracts.Account;

public sealed record LegalDocumentDto(
    LegalKind Kind,
    int Version,
    IReadOnlyList<LegalSectionDto> Sections);
