using Meezan.Application.Features.Support.Queries.GetLegal;
using Meezan.Domain.Enums.Platform;

namespace Meezan.Application.Common.Interfaces.ReadServices;

public interface ILegalReadService
{
    /// <summary>The newest version in the language of the request.</summary>
    Task<LegalDocumentDto?> GetAsync(LegalKind kind, CancellationToken cancellationToken = default);
}
