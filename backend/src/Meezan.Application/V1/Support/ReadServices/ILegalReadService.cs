using Meezan.Application.V1.Contracts.Account;
using Meezan.Domain.App;

namespace Meezan.Application.V1.Support.ReadServices;

public interface ILegalReadService
{
    /// <summary>The newest version in the language of the request.</summary>
    Task<LegalDocumentDto?> GetAsync(LegalKind kind, CancellationToken cancellationToken = default);
}
