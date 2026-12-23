namespace Meezan.Application.V1.Auth.Interfaces;

public interface IAccountEmails
{
    /// <summary>In the language of the request.</summary>
    Task SendAsync(AccountEmail email, string to, string? code = null, CancellationToken cancellationToken = default);
}
