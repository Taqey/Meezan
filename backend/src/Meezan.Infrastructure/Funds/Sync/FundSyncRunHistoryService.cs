using Meezan.Application.Common.Interfaces.Repositories.Funds;
using Meezan.Domain.Entities;
using Microsoft.Extensions.DependencyInjection;

namespace Meezan.Infrastructure.Funds.Sync;

public sealed class FundSyncRunHistoryService : IFundSyncRunHistory
{
    private readonly IServiceProvider _services;

    public FundSyncRunHistoryService(IServiceProvider services)
    {
        _services = services;
    }

    public async Task<FundSyncLog?> GetLatestRunAsync(CancellationToken cancellationToken = default)
    {
        using var scope = _services.CreateScope();
        var logRepo = scope.ServiceProvider.GetRequiredService<IFundSyncLogRepository>();
        return await logRepo.GetLatestAsync(cancellationToken);
    }

    public async Task<(List<FundSyncLog> Items, int TotalCount)> GetRunHistoryAsync(
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        using var scope = _services.CreateScope();
        var logRepo = scope.ServiceProvider.GetRequiredService<IFundSyncLogRepository>();
        return await logRepo.QueryPagedAsync(page, pageSize, cancellationToken);
    }
}
