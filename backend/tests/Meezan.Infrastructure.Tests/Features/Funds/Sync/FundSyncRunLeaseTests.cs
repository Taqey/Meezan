using Meezan.Application.Common.Interfaces.Repositories.Funds;
using Meezan.Domain.Entities;
using Meezan.Domain.Enums;
using Meezan.Infrastructure.Funds.Sync;
using Microsoft.Extensions.Logging.Abstractions;

namespace Meezan.Infrastructure.Tests.Features.Funds.Sync;

public class FundSyncRunLeaseTests
{
    private static readonly DateTime Now = new(2026, 12, 16, 12, 0, 0, DateTimeKind.Utc);

    [Fact]
    public async Task TryAcquireAsync_NoPriorRun_CreatesRunningLogAndReturnsTrue()
    {
        var repo = new FakeLogRepo(null);
        var lease = new FundSyncRunLease(NullLogger<FundSyncRunLease>.Instance);

        var acquired = await lease.TryAcquireAsync(repo, "Admin", "Full", Now, CancellationToken.None);

        Assert.True(acquired);
        var added = Assert.Single(repo.Added);
        Assert.Equal(FundSyncStatus.Running, added.Status);
        Assert.Equal("Admin", added.TriggeredBy);
        Assert.Equal("Full", added.Mode);
        Assert.Equal(Now, added.RunAt);
    }

    [Fact]
    public async Task TryAcquireAsync_FreshRunningRow_ReturnsFalseWithoutAdding()
    {
        var active = new FundSyncLog { Id = 1, Status = FundSyncStatus.Running, RunAt = Now.AddMinutes(-10) };
        var repo = new FakeLogRepo(active);
        var lease = new FundSyncRunLease(NullLogger<FundSyncRunLease>.Instance);

        var acquired = await lease.TryAcquireAsync(repo, "Admin", "Full", Now, CancellationToken.None);

        Assert.False(acquired);
        Assert.Empty(repo.Added);
        Assert.Empty(repo.Updated);
    }

    [Fact]
    public async Task TryAcquireAsync_StaleRunningRow_ExpiresOldAndAcquiresNew()
    {
        var stale = new FundSyncLog { Id = 7, Status = FundSyncStatus.Running, RunAt = Now.AddMinutes(-35) };
        var repo = new FakeLogRepo(stale);
        var lease = new FundSyncRunLease(NullLogger<FundSyncRunLease>.Instance);

        var acquired = await lease.TryAcquireAsync(repo, "Admin", "Prices", Now, CancellationToken.None);

        Assert.True(acquired);
        Assert.Contains(stale, repo.Updated);
        Assert.Equal(FundSyncStatus.Failed, stale.Status);
        Assert.Equal(Now, stale.FinishedAt);
        var added = Assert.Single(repo.Added);
        Assert.Equal(FundSyncStatus.Running, added.Status);
        Assert.Equal("Prices", added.Mode);
    }

    private sealed class FakeLogRepo : IFundSyncLogRepository
    {
        private readonly FundSyncLog? _latest;
        public List<FundSyncLog> Added { get; } = new();
        public List<FundSyncLog> Updated { get; } = new();

        public FakeLogRepo(FundSyncLog? latest) => _latest = latest;

        public Task<FundSyncLog?> GetLatestAsync(CancellationToken cancellationToken = default)
            => Task.FromResult(_latest);

        public Task<(List<FundSyncLog> Items, int TotalCount)> QueryPagedAsync(int page, int pageSize, CancellationToken cancellationToken = default)
            => Task.FromResult((new List<FundSyncLog>(), 0));

        public FundSyncLog? LastAdded => Added.LastOrDefault();

        public Task AddAsync(FundSyncLog log, CancellationToken cancellationToken = default)
        {
            Added.Add(log);
            return Task.CompletedTask;
        }

        public void Update(FundSyncLog log) => Updated.Add(log);
    }
}
