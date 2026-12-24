using System.Globalization;

namespace Meezan.Infrastructure.DataSources.Http;

/// <summary>The market socket puts its length before every message: <c>~m~5~m~hello</c>. One answer may hold several.</summary>
public static class SocketFrames
{
    private const string Mark = "~m~";
    private const string HeartbeatMark = "~h~";

    public static string Wrap(string message) => $"{Mark}{message.Length}{Mark}{message}";

    /// <summary>A heartbeat goes back as it came, or the socket closes.</summary>
    public static bool IsHeartbeat(string message) => message.StartsWith(HeartbeatMark, StringComparison.Ordinal);

    public static IEnumerable<string> Unwrap(string raw)
    {
        var at = 0;
        while (at < raw.Length && raw.AsSpan(at).StartsWith(Mark))
        {
            var lengthStart = at + Mark.Length;
            var lengthEnd = raw.IndexOf(Mark, lengthStart, StringComparison.Ordinal);
            if (lengthEnd < 0 || !int.TryParse(raw.AsSpan(lengthStart, lengthEnd - lengthStart), NumberStyles.None, CultureInfo.InvariantCulture, out var length)) yield break;
            var start = lengthEnd + Mark.Length;
            if (start + length > raw.Length) yield break;
            yield return raw.Substring(start, length);
            at = start + length;
        }
    }
}
