using Meezan.Infrastructure.Funds.Sync;

namespace Meezan.Infrastructure.Tests.Features.Funds.Sync;

public class SingleFundRunGuardTests
{
    private static readonly DateTime Now = new(2026, 12, 16, 12, 0, 0, DateTimeKind.Utc);

    [Fact]
    public async Task SecondEntryForSameFund_IsRejected_UntilExit()
    {
        var guard = new SingleFundRunGuard();

        Assert.True(await guard.TryEnterAsync(1, CancellationToken.None));
        Assert.False(await guard.TryEnterAsync(1, CancellationToken.None));

        guard.Exit(1);
        Assert.True(await guard.TryEnterAsync(1, CancellationToken.None));
    }

    [Fact]
    public async Task DifferentFunds_DoNotBlockEachOther()
    {
        var guard = new SingleFundRunGuard();

        Assert.True(await guard.TryEnterAsync(1, CancellationToken.None));
        Assert.True(await guard.TryEnterAsync(2, CancellationToken.None));
    }

    [Fact]
    public void NeverRun_HasNoCooldown()
    {
        var guard = new SingleFundRunGuard();

        Assert.Null(guard.GetCooldownRemainingSeconds(1, Now));
    }

    [Fact]
    public void AfterRun_CooldownCountsDown_ThenExpires()
    {
        var guard = new SingleFundRunGuard();
        guard.MarkCompleted(1, Now);

        Assert.Equal(120, guard.GetCooldownRemainingSeconds(1, Now));
        Assert.Equal(90, guard.GetCooldownRemainingSeconds(1, Now.AddSeconds(30)));
        Assert.Equal(1, guard.GetCooldownRemainingSeconds(1, Now.AddSeconds(119.5)));
        Assert.Null(guard.GetCooldownRemainingSeconds(1, Now.AddSeconds(120)));
    }

    [Fact]
    public void Cooldown_IsPerFund()
    {
        var guard = new SingleFundRunGuard();
        guard.MarkCompleted(1, Now);

        Assert.Null(guard.GetCooldownRemainingSeconds(2, Now));
    }

    [Fact]
    public void Instances_DoNotShareState()
    {
        var first = new SingleFundRunGuard();
        first.MarkCompleted(1, Now);

        Assert.Null(new SingleFundRunGuard().GetCooldownRemainingSeconds(1, Now));
    }
}
