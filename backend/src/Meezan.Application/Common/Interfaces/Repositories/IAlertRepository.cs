using Meezan.Domain.Entities.Users;
using Meezan.Domain.Enums.Users;

namespace Meezan.Application.Common.Interfaces.Repositories;

public interface IAlertRepository
{
    Task<Alert?> GetAsync(string userId, long id, CancellationToken cancellationToken = default);
    /// <summary>Everyone's switched-on alerts with this rule on these stocks.</summary>
    Task<IReadOnlyList<Alert>> GetActiveAsync(AlertRule rule, IReadOnlyCollection<int> stockIds, CancellationToken cancellationToken = default);
    void Add(Alert alert);
    void Remove(Alert alert);
}
