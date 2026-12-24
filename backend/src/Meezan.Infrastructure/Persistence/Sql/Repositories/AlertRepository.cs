using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Domain.Entities.Users;
using Meezan.Domain.Enums.Users;
using Microsoft.EntityFrameworkCore;

namespace Meezan.Infrastructure.Persistence.Sql.Repositories;

internal sealed class AlertRepository(MeezanDbContext context) : IAlertRepository
{
    public Task<Alert?> GetAsync(string userId, long id, CancellationToken cancellationToken = default) =>
        context.Alerts.SingleOrDefaultAsync(x => x.UserId == userId && x.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Alert>> GetActiveAsync(AlertRule rule, IReadOnlyCollection<int> stockIds, CancellationToken cancellationToken = default) =>
        await context.Alerts.Where(x => x.IsOn && x.Rule == rule && x.StockId != null && stockIds.Contains(x.StockId.Value)).ToListAsync(cancellationToken);

    public void Add(Alert alert) => context.Add(alert);

    public void Remove(Alert alert) => context.Remove(alert);
}
