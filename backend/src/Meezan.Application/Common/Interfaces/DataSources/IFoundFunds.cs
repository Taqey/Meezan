using Meezan.Application.Common.Models;

namespace Meezan.Application.Common.Interfaces.DataSources;

/// <summary>What earlier checks for new funds saw.</summary>
public interface IFoundFunds
{
    Task<IReadOnlyList<FoundFund>> GetAsync(CancellationToken cancellationToken = default);
}
