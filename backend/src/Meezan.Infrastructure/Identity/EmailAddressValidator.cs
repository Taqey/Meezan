using System.Net;
using System.Net.Mail;
using System.Net.Sockets;

namespace Meezan.Infrastructure.Identity;

internal static class EmailAddressValidator
{
    public static async Task<(bool Valid, string? ErrorMessage)> ValidateAsync(
        string? email,
        CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(email))
            return (false, "البريد الإلكتروني مطلوب.");

        var trimmed = email.Trim();
        if (trimmed.Length > 254 || !MailAddress.TryCreate(trimmed, out var addr))
            return (false, "صيغة البريد الإلكتروني غير صحيحة.");

        var host = addr.Host?.Trim();
        if (string.IsNullOrWhiteSpace(host) || !host.Contains('.') || host.StartsWith('.') || host.EndsWith('.'))
            return (false, "صيغة البريد الإلكتروني غير صحيحة.");

        try
        {
            using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
            timeoutCts.CancelAfter(TimeSpan.FromMilliseconds(2500));
            var entry = await Dns.GetHostEntryAsync(host, timeoutCts.Token);
            if (entry.AddressList.Length == 0 && entry.Aliases.Length == 0)
                return (false, "نطاق البريد الإلكتروني غير موجود. يرجى إدخال بريد إلكتروني صحيح.");
        }
        catch (SocketException ex) when (
            ex.SocketErrorCode is SocketError.HostNotFound or SocketError.NoData)
        {
            return (false, "نطاق البريد الإلكتروني غير موجود. يرجى إدخال بريد إلكتروني صحيح.");
        }
        catch (OperationCanceledException)
        {
            // Fail open on DNS timeout so valid domains are not blocked by slow networks.
        }
        catch (SocketException)
        {
            // Fail open on transient DNS/network errors.
        }

        return (true, null);
    }
}
