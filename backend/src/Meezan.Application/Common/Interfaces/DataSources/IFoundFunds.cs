using Meezan.Application.Common.Models;

namespace Meezan.Application.Common.Interfaces.DataSources;

/// <summary>The funds of the source we know: ours with their pages, and what earlier checks for new funds saw.</summary>
public interface IFoundFunds
{
    Task<IReadOnlyList<FoundFund>> GetAsync(CancellationToken cancellationToken = default);
}
