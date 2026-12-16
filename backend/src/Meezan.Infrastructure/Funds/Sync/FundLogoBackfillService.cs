using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Interfaces.Repositories.Funds;
using Meezan.Application.Common.Interfaces.Storage;
using Meezan.Domain.Entities;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Meezan.Infrastructure.Funds.Sync;

public sealed class FundLogoBackfillService : IFundLogoBackfillService
{
    private readonly IServiceProvider _services;
    private readonly ILogger _logger;

    public FundLogoBackfillService(IServiceProvider services, ILogger<FundLogoBackfillService> logger)
    {
        _services = services;
        _logger = logger;
    }

    internal FundLogoBackfillService(IServiceProvider services, ILogger logger)
    {
        _services = services;
        _logger = logger;
    }

    public async Task DownloadLogoAsync(Fund fund, string logoUrl, CancellationToken cancellationToken)
    {
        var storage = _services.GetService<IFundLogoStorage>();
        if (storage == null) return;

        var stored = await storage.StoreAsync(logoUrl, fund.Slug, cancellationToken);
        if (!string.IsNullOrWhiteSpace(stored))
        {
            fund.LocalLogoPath = stored;
        }
    }

    public async Task<int> BackfillLogosAsync(CancellationToken cancellationToken = default)
    {
        var storage = _services.GetService<IFundLogoStorage>();
        if (storage == null)
        {
            _logger.LogWarning("Logo backfill skipped: IFundLogoStorage is not registered (RootPath not configured).");
            return 0;
        }

        using var scope = _services.CreateScope();
        var fundRepo = scope.ServiceProvider.GetRequiredService<IFundRepository>();
        var uow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

        var funds = await fundRepo.GetAllAsync(cancellationToken);
        var saved = 0;
        foreach (var fund in funds)
        {
            if (string.IsNullOrWhiteSpace(fund.LogoUrl)) continue;
            if (!string.IsNullOrWhiteSpace(fund.LocalLogoPath) && FundSyncParsers.LogoExists(fund.LocalLogoPath)) continue;

            await DownloadLogoAsync(fund, fund.LogoUrl, cancellationToken);
            if (!string.IsNullOrWhiteSpace(fund.LocalLogoPath))
            {
                fundRepo.Update(fund);
                saved++;
            }
        }

        if (saved > 0) await uow.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Logo backfill stored {Count} file(s).", saved);
        return saved;
    }
}
