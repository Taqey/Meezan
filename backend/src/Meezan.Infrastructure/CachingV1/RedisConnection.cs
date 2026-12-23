using Microsoft.Extensions.Logging;
using StackExchange.Redis;

namespace Meezan.Infrastructure.CachingV1;

/// <summary>
/// One connection for the cache and its backplane. It is opened on first use, never at startup, and keeps
/// reconnecting by itself, so Redis may be down when the server starts or go down later.
/// </summary>
internal sealed class RedisConnection(string configuration, ILogger<RedisConnection> logger) : IAsyncDisposable, IDisposable
{
    private readonly SemaphoreSlim _gate = new(1, 1);
    private IConnectionMultiplexer? _connection;

    public async Task<IConnectionMultiplexer> GetAsync()
    {
        if (_connection is { } ready) return ready;
        await _gate.WaitAsync();
        try
        {
            return _connection ??= await OpenAsync();
        }
        finally
        {
            _gate.Release();
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_connection is not null) await _connection.DisposeAsync();
        _gate.Dispose();
    }

    public void Dispose()
    {
        _connection?.Dispose();
        _gate.Dispose();
    }

    private async Task<IConnectionMultiplexer> OpenAsync()
    {
        var options = ConfigurationOptions.Parse(configuration);
        options.AbortOnConnectFail = false;
        options.ConnectTimeout = 5000;
        options.AsyncTimeout = options.SyncTimeout = 2000;
        options.ReconnectRetryPolicy = new LinearRetry(1000);
        options.BacklogPolicy = BacklogPolicy.FailFast;
        var connection = await ConnectionMultiplexer.ConnectAsync(options);
        connection.ConnectionFailed += (_, _) => logger.LogWarning("Redis is down. The cache goes on in memory.");
        connection.ConnectionRestored += (_, _) => logger.LogInformation("Redis is back.");
        return connection;
    }
}
