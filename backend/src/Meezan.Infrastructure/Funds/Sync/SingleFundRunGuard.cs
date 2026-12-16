using System.Collections.Concurrent;

namespace Meezan.Infrastructure.Funds.Sync;

public sealed class SingleFundRunGuard : ISingleFundRunGuard
{
    public const int CooldownSeconds = 120;

    private readonly ConcurrentDictionary<int, SemaphoreSlim> _locks = new();
    private readonly ConcurrentDictionary<int, DateTime> _lastRunUtc = new();

    public async Task<bool> TryEnterAsync(int fundId, CancellationToken cancellationToken)
        => await _locks.GetOrAdd(fundId, _ => new SemaphoreSlim(1, 1)).WaitAsync(0, cancellationToken);

    public void Exit(int fundId)
    {
        if (_locks.TryGetValue(fundId, out var fundLock))
            fundLock.Release();
    }

    public int? GetCooldownRemainingSeconds(int fundId, DateTime nowUtc)
    {
        if (!_lastRunUtc.TryGetValue(fundId, out var lastRun))
            return null;

        var elapsed = (nowUtc - lastRun).TotalSeconds;
        return elapsed < CooldownSeconds
            ? (int)Math.Ceiling(CooldownSeconds - elapsed)
            : null;
    }

    public void MarkCompleted(int fundId, DateTime completedAtUtc)
        => _lastRunUtc[fundId] = completedAtUtc;
}
