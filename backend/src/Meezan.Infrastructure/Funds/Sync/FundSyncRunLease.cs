using Meezan.Application.Common.Interfaces.Repositories.Funds;
using Meezan.Domain.Entities;
using Meezan.Domain.Enums;
using Microsoft.Extensions.Logging;

namespace Meezan.Infrastructure.Funds.Sync;

/// <summary>
/// Acquires a single-flight fund sync lease on <see cref="IFundSyncLogRepository"/>,
/// expiring any stale <see cref="FundSyncStatus.Running"/> row older than <see cref="LeaseMinutes"/>.
/// </summary>
public sealed class FundSyncRunLease
{
    public const int LeaseMinutes = 30;

    private readonly ILogger _logger;

    public FundSyncRunLease(ILogger logger)
    {
        _logger = logger;
    }

    public async Task<bool> TryAcquireAsync(
        IFundSyncLogRepository logRepo,
        string triggeredBy,
        string mode,
        DateTime nowUtc,
        CancellationToken ct)
    {
        var latest = await logRepo.GetLatestAsync(ct);

        if (latest != null && latest.Status == FundSyncStatus.Running)
        {
            var age = nowUtc - latest.RunAt;
            if (age < TimeSpan.FromMinutes(LeaseMinutes))
            {
                return false;
            }

            _logger.LogWarning(
                "Releasing stale fund sync lock (run {RunId}, started {RunAt:o}, age {Minutes} min)",
                latest.Id, latest.RunAt, age.TotalMinutes);

            latest.Status = FundSyncStatus.Failed;
            latest.FinishedAt = nowUtc;
            latest.DurationSeconds = (int)age.TotalSeconds;
            latest.ErrorSummary = "Stale run lock released: previous run exceeded the "
                + LeaseMinutes + " minute lease (crashed or killed).";
            logRepo.Update(latest);
        }

        var log = new FundSyncLog
        {
            Status = FundSyncStatus.Running,
            TriggeredBy = triggeredBy,
            Mode = mode,
            RunAt = nowUtc
        };
        await logRepo.AddAsync(log, ct);
        return true;
    }
}
