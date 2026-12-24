using System.Diagnostics;

namespace Meezan.IntegrationTests.Support;

internal static class Eventually
{
    public static async Task TrueAsync(Func<Task<bool>> condition, string because, int seconds = 20)
    {
        var clock = Stopwatch.StartNew();
        while (clock.Elapsed < TimeSpan.FromSeconds(seconds))
        {
            if (await condition()) return;
            await Task.Delay(100);
        }

        Assert.Fail($"Not within {seconds} seconds: {because}");
    }
}
