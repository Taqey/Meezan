using Meezan.Application.Features.DataSources.Queries.GetJobs;
using Meezan.Application.Features.DataSources.Queries.GetStorageHealth;

namespace Meezan.Application.Common.Interfaces.ReadServices;

public interface ISystemAdminReadService
{
    /// <summary>Every job of the catalog, with its saved settings or its defaults.</summary>
    Task<IReadOnlyList<JobDto>> GetJobsAsync(CancellationToken cancellationToken = default);

    /// <summary>Asks every store with a short wait; a store that is down is a false, not an exception.</summary>
    Task<StorageHealthDto> GetHealthAsync(CancellationToken cancellationToken = default);
}
