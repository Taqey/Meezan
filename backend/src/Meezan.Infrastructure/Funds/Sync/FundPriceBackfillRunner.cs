using Meezan.Application.Common.Interfaces.Integrations;
using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Interfaces.Repositories.Funds;
using Meezan.Application.Features.Funds.Sync.Dtos;
using Meezan.Domain.Entities;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Meezan.Infrastructure.Funds.Sync;

/// <summary>
/// Inspects and backfills missing historical NAV points across funds (supports dry-run and targeted fund runs).
/// </summary>
public sealed class FundPriceBackfillRunner
{
    private readonly IServiceProvider _services;
    private readonly ILogger<FundPriceBackfillRunner> _logger;

    public FundPriceBackfillRunner(IServiceProvider services, ILogger<FundPriceBackfillRunner> logger)
    {
        _services = services;
        _logger = logger;
    }

    public async Task<FundPriceHistoryBackfillResultDto> RunAsync(
        bool dryRun = true,
        int? specificFundId = null,
        CancellationToken cancellationToken = default)
    {
        using var scope = _services.CreateScope();
        var fundRepo = scope.ServiceProvider.GetRequiredService<IFundRepository>();
        var priceRepo = scope.ServiceProvider.GetRequiredService<IFundPriceHistoryRepository>();
        var sndukClient = scope.ServiceProvider.GetRequiredService<ISndukFundClient>();
        var uow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

        var allFunds = await fundRepo.GetAllAsync(cancellationToken);
        if (specificFundId.HasValue)
        {
            allFunds = allFunds.Where(f => f.Id == specificFundId.Value).ToList();
        }

        var result = new FundPriceHistoryBackfillResultDto
        {
            IsDryRun = dryRun,
            TotalFundsInspected = allFunds.Count
        };

        int fundsWithGaps = 0;
        int totalMissingPoints = 0;
        int totalInserted = 0;

        foreach (var fund in allFunds)
        {
            if (cancellationToken.IsCancellationRequested) break;
            if (fund.SndukId <= 0) continue;

            var perfResponse = await sndukClient.GetFundPerformanceAsync(fund.SndukId, "1M", cancellationToken);
            if (perfResponse == null || perfResponse.Data == null || perfResponse.Data.Length == 0)
            {
                perfResponse = await sndukClient.GetFundPerformanceAsync(fund.SndukId, "1Y", cancellationToken);
            }

            if (perfResponse?.Data == null || perfResponse.Data.Length == 0)
            {
                continue;
            }

            var existingPoints = await priceRepo.GetByFundIdAsync(fund.Id, cancellationToken);
            var existingDates = existingPoints.Select(p => p.Date.Date).ToHashSet();

            var missingPoints = new List<FundPriceHistory>();
            var missingDateStrings = new List<string>();

            foreach (var pt in perfResponse.Data)
            {
                if (!DateTime.TryParse(pt.Date, out var date)) continue;
                if (!decimal.TryParse(pt.Price, out var price) || price <= 0) continue;

                if (!existingDates.Contains(date.Date))
                {
                    missingPoints.Add(new FundPriceHistory
                    {
                        FundId = fund.Id,
                        Date = date.Date,
                        Price = price,
                        Change = FundSyncParsers.ParseDecimal(pt.Change),
                        Performance = FundSyncParsers.ParseDecimal(pt.Performance),
                        CreatedAt = DateTime.UtcNow
                    });
                    missingDateStrings.Add(date.ToString("yyyy-MM-dd"));
                    existingDates.Add(date.Date);
                }
            }

            if (missingPoints.Count > 0)
            {
                fundsWithGaps++;
                totalMissingPoints += missingPoints.Count;

                result.FundDetails.Add(new FundPriceHistoryBackfillItemDto
                {
                    FundId = fund.Id,
                    FundCode = fund.Code,
                    SndukId = fund.SndukId,
                    MissingCount = missingPoints.Count,
                    MissingDates = missingDateStrings
                });

                if (!dryRun)
                {
                    await priceRepo.AddRangeAsync(missingPoints, cancellationToken);
                    totalInserted += missingPoints.Count;
                }
            }

            await Task.Delay(300, cancellationToken);
        }

        if (!dryRun && totalInserted > 0)
        {
            await uow.SaveChangesAsync(cancellationToken);
        }

        result.FundsWithGaps = fundsWithGaps;
        result.TotalMissingPointsFound = totalMissingPoints;
        result.TotalPointsInserted = totalInserted;
        result.Message = dryRun
            ? $"Dry run completed. Inspected {result.TotalFundsInspected} funds: found {totalMissingPoints} missing points across {fundsWithGaps} funds."
            : $"Backfill executed. Inspected {result.TotalFundsInspected} funds: inserted {totalInserted} points across {fundsWithGaps} funds.";

        _logger.LogInformation("FundPriceHistoryBackfill: {Message}", result.Message);
        return result;
    }
}
