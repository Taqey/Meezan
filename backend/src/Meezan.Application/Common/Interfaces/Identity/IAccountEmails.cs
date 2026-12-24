using Meezan.Application.Features.Auth.Common.Models;

namespace Meezan.Application.Common.Interfaces.Identity;

public interface IAccountEmails
{
    /// <summary>In the language of the request.</summary>
    Task SendAsync(AccountEmail email, string to, string? code = null, CancellationToken cancellationToken = default);
}
