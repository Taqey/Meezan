namespace Meezan.Infrastructure.Funds.Sync;

/// <summary>
/// Serialises "fetch missing prices" runs per fund and enforces a cool-down between runs.
/// Replaces the former process-wide static dictionaries inside <see cref="FundSyncService"/>.
/// </summary>
public interface ISingleFundRunGuard
{
    /// <summary>Non-blocking: false when a run for this fund is already in progress.</summary>
    Task<bool> TryEnterAsync(int fundId, CancellationToken cancellationToken);

    void Exit(int fundId);

    /// <summary>Whole seconds left on the cool-down, or null when the fund may run now.</summary>
    int? GetCooldownRemainingSeconds(int fundId, DateTime nowUtc);

    void MarkCompleted(int fundId, DateTime completedAtUtc);
}
