using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Domain.App;
using Microsoft.EntityFrameworkCore;

namespace Meezan.Infrastructure.Persistence.Sql.Repositories;

internal sealed class AlertRepository(MeezanDbContext context) : IAlertRepository
{
    public Task<Alert?> GetAsync(string userId, long id, CancellationToken cancellationToken = default) =>
        context.Alerts.SingleOrDefaultAsync(x => x.UserId == userId && x.Id == id, cancellationToken);

    public void Add(Alert alert) => context.Add(alert);

    public void Remove(Alert alert) => context.Remove(alert);
}
