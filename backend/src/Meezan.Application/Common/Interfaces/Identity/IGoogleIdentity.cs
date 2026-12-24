using Meezan.Application.Features.Auth.Common.Models;

namespace Meezan.Application.Common.Interfaces.Identity;

public interface IGoogleIdentity
{
    /// <summary>False until the server has the client ids of the app.</summary>
    bool IsOn { get; }

    /// <summary>Null when the token is forged, expired, for another app, or its email is not confirmed.</summary>
    Task<GoogleProfile?> VerifyAsync(string idToken, CancellationToken cancellationToken = default);
}
