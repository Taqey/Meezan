using Meezan.Application.V1.Contracts.Admin;

namespace Meezan.Application.V1.Admin.Reference.ReadServices;

public interface IReferenceAdminReadService
{
    Task<AdminReferenceDto> GetAsync(CancellationToken cancellationToken = default);
}
