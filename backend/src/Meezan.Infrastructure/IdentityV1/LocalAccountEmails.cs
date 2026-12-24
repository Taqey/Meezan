using Meezan.Application.Common.Interfaces.Identity;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.Auth.Common.Models;

namespace Meezan.Infrastructure.IdentityV1;

/// <summary>Writes every email to a folder on this machine. Nothing is ever sent.</summary>
internal sealed class LocalAccountEmails(string folder, TimeProvider time) : IAccountEmails
{
    public async Task SendAsync(AccountEmail email, string to, string? code = null, CancellationToken cancellationToken = default)
    {
        Directory.CreateDirectory(folder);
        var name = $"{time.GetUtcNow():yyyyMMdd-HHmmss-fffffff}-{email.ToString().ToLowerInvariant()}.txt";
        var text = $"To: {to}\nSubject: {Messages.Get($"Mail_{email}_Subject")}\n\n{string.Format(Messages.Get($"Mail_{email}_Body"), code)}\n";
        await File.WriteAllTextAsync(Path.Combine(folder, name), text, cancellationToken);
    }
}
