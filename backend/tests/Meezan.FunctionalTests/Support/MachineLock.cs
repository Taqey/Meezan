namespace Meezan.FunctionalTests.Support;

/// <summary>One run at a time on this machine: worktrees share the test databases, and a second run would drop them under the first.</summary>
public sealed class MachineLock : IDisposable
{
    private static readonly TimeSpan Patience = TimeSpan.FromMinutes(5);
    private readonly FileStream _file;

    private MachineLock(FileStream file) => _file = file;

    public static async Task<MachineLock> TakeAsync(string name)
    {
        var path = Path.Combine(Path.GetTempPath(), name + ".lock");
        var until = DateTime.UtcNow + Patience;
        while (true)
        {
            try
            {
                return new(new FileStream(path, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None));
            }
            catch (IOException) when (DateTime.UtcNow < until)
            {
                await Task.Delay(500);
            }
        }
    }

    public void Dispose() => _file.Dispose();
}
