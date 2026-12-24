using Meezan.Application.Common.Interfaces.Identity;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.Auth.Common.Models;
using System.Net;
using System.Net.Mail;

namespace Meezan.Infrastructure.IdentityV1;

internal sealed class SmtpAccountEmails(SmtpOptions options) : IAccountEmails
{
    public async Task SendAsync(AccountEmail email, string to, string? code = null, CancellationToken cancellationToken = default)
    {
        using var message = new MailMessage(options.From, to, Messages.Get($"Mail_{email}_Subject"), string.Format(Messages.Get($"Mail_{email}_Body"), code));
        using var client = new SmtpClient(options.Host, options.Port) { EnableSsl = options.EnableSsl };
        if (!string.IsNullOrEmpty(options.Username)) client.Credentials = new NetworkCredential(options.Username, options.Password);
        await client.SendMailAsync(message, cancellationToken);
    }
}
