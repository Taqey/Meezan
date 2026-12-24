using Meezan.Application.Features.Settings.Queries.GetReference;

namespace Meezan.Application.Common.Interfaces.ReadServices;

public interface IReferenceAdminReadService
{
    Task<AdminReferenceDto> GetAsync(CancellationToken cancellationToken = default);
}
