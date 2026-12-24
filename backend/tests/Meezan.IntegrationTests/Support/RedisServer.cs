using System.Diagnostics;
using System.Net.Sockets;

namespace Meezan.IntegrationTests.Support;

/// <summary>A real Redis-compatible server (Garnet) that the test can stop and start.</summary>
public sealed class RedisServer : IDisposable
{
    private const int Port = 6390;
    private Process? _process;

    public async Task StartAsync()
    {
        _process = Process.Start(new ProcessStartInfo(FindServer(), $"--port {Port} --bind 127.0.0.1 --memory 64m --index 16m")
        {
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true
        }) ?? throw new InvalidOperationException("Garnet did not start.");
        _process.BeginOutputReadLine();
        _process.BeginErrorReadLine();
        await Eventually.TrueAsync(IsListeningAsync, "Garnet accepts connections");
    }

    public void Stop()
    {
        if (_process is null) return;
        _process.Kill(entireProcessTree: true);
        _process.WaitForExit();
        _process.Dispose();
        _process = null;
    }

    public void Dispose() => Stop();

    private static async Task<bool> IsListeningAsync()
    {
        using var client = new TcpClient();
        try
        {
            await client.ConnectAsync("127.0.0.1", Port);
            return true;
        }
        catch (SocketException)
        {
            return false;
        }
    }

    private static string FindServer()
    {
        if (Environment.GetEnvironmentVariable("MEEZAN_GARNET") is { Length: > 0 } chosen && File.Exists(chosen)) return chosen;

        for (var folder = new DirectoryInfo(AppContext.BaseDirectory); folder is not null; folder = folder.Parent)
        {
            var file = Path.Combine(folder.FullName, "tools", "garnet-server.exe");
            if (File.Exists(file)) return file;
        }

        throw new FileNotFoundException("Install it next to the worktrees: dotnet tool install garnet-server --tool-path <folder>/tools, or set MEEZAN_GARNET to garnet-server.exe");
    }
}
