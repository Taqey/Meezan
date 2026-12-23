using Meezan.Domain.App;

namespace Meezan.Application.Common.Interfaces.Persistence.V1;

public interface IAlertRepository
{
    Task<Alert?> GetAsync(string userId, long id, CancellationToken cancellationToken = default);
    void Add(Alert alert);
    void Remove(Alert alert);
}
