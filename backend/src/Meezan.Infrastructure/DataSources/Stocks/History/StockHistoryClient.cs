using Meezan.Application.Features.DataSources.Common.Models;
using Meezan.Infrastructure.DataSources.Catalog;
using Meezan.Infrastructure.DataSources.Http;
using Microsoft.Extensions.Logging;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;

namespace Meezan.Infrastructure.DataSources.Stocks.History;

/// <summary>One public daily chart over the market socket, as a visitor without an account sees it: one connection, one question, then it closes.</summary>
internal sealed class StockHistoryClient(ILogger<StockHistoryClient> logger)
{
    private const string Session = "cs_history";
    private static readonly TimeSpan Longest = TimeSpan.FromSeconds(30);

    public async Task<SourceStockHistory> GetAsync(string symbol, int days, CancellationToken cancellationToken)
    {
        using var limit = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        limit.CancelAfter(Longest);
        using var socket = new ClientWebSocket();
        socket.Options.SetRequestHeader("Origin", MarketScanProvider.Origin);
        socket.Options.CollectHttpResponseDetails = true;
        try
        {
            await socket.ConnectAsync(new Uri(MarketScanProvider.SocketUrl), limit.Token);
            await AskAsync(socket, symbol, days, limit.Token);
            return await ListenAsync(socket, limit.Token);
        }
        catch (Exception exception) when (exception is WebSocketException or JsonException || (exception is OperationCanceledException && !cancellationToken.IsCancellationRequested))
        {
            var status = (int)socket.HttpStatusCode;
            logger.LogWarning("No history for {Symbol} ({Error}, {Status}).", symbol, exception.GetType().Name, status);
            return new(status >= 400 ? StockHistoryOutcome.Refused : StockHistoryOutcome.NoAnswer, [], $"{exception.GetType().Name} {status}");
        }
    }

    private static async Task AskAsync(ClientWebSocket socket, string symbol, int days, CancellationToken cancellationToken)
    {
        await SendAsync(socket, "set_auth_token", ["unauthorized_user_token"], cancellationToken);
        await SendAsync(socket, "chart_create_session", [Session, ""], cancellationToken);
        await SendAsync(socket, "resolve_symbol", [Session, "share", "=" + JsonSerializer.Serialize(new { symbol, adjustment = "splits" })], cancellationToken);
        await SendAsync(socket, "create_series", [Session, "s1", "s1", "share", "1D", days], cancellationToken);
    }

    private static async Task<SourceStockHistory> ListenAsync(ClientWebSocket socket, CancellationToken cancellationToken)
    {
        var (answer, buffer) = (new StockHistoryAnswer(), new byte[16384]);
        while (true)
        {
            using var received = new MemoryStream();
            WebSocketReceiveResult part;
            do
            {
                part = await socket.ReceiveAsync(new ArraySegment<byte>(buffer), cancellationToken);
                received.Write(buffer, 0, part.Count);
            }
            while (!part.EndOfMessage);

            if (part.MessageType == WebSocketMessageType.Close) return new(StockHistoryOutcome.Refused, [], $"closed: {part.CloseStatusDescription}");
            foreach (var message in SocketFrames.Unwrap(Encoding.UTF8.GetString(received.ToArray())))
            {
                if (SocketFrames.IsHeartbeat(message)) await WriteAsync(socket, message, cancellationToken);
                else answer.Read(message);
                if (answer.Result is { } result) return result;
            }
        }
    }

    private static Task SendAsync(ClientWebSocket socket, string method, object[] values, CancellationToken cancellationToken) =>
        WriteAsync(socket, JsonSerializer.Serialize(new { m = method, p = values }), cancellationToken);

    private static Task WriteAsync(ClientWebSocket socket, string message, CancellationToken cancellationToken) =>
        socket.SendAsync(Encoding.UTF8.GetBytes(SocketFrames.Wrap(message)), WebSocketMessageType.Text, true, cancellationToken);
}
