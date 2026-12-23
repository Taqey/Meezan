using Meezan.Application.V1.Contracts.Admin;

namespace Meezan.Application.V1.Admin.Jobs.ReadServices;

public interface ISystemAdminReadService
{
    /// <summary>Every job of the catalog, with its saved settings or its defaults.</summary>
    Task<IReadOnlyList<JobDto>> GetJobsAsync(CancellationToken cancellationToken = default);

    /// <summary>Asks every store with a short wait; a store that is down is a false, not an exception.</summary>
    Task<StorageHealthDto> GetHealthAsync(CancellationToken cancellationToken = default);
}
