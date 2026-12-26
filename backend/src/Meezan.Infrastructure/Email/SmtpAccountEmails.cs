using System.Net;
using System.Net.Mail;
using Meezan.Application.Common.Interfaces.Identity;
using Meezan.Application.Features.Auth.Common.Models;

namespace Meezan.Infrastructure.Email;

internal sealed class SmtpAccountEmails(SmtpOptions options) : IAccountEmails
{
    public async Task SendAsync(AccountEmail email, string to, string? code = null, CancellationToken cancellationToken = default)
    {
        using var message = AccountEmailTemplate.CreateMessage(options, email, to, code);
        using var client = new SmtpClient(options.Host, options.Port)
        {
            DeliveryMethod = SmtpDeliveryMethod.Network,
            EnableSsl = options.EnableSsl,
            UseDefaultCredentials = false
        };

        if (!string.IsNullOrEmpty(options.Username))
            client.Credentials = new NetworkCredential(options.Username, options.Password);

        await client.SendMailAsync(message, cancellationToken);
    }
}
