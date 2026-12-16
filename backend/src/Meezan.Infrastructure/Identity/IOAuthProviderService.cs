using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Identity;
using Meezan.Application.Common.Interfaces.Caching;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Meezan.Infrastructure.Identity;

public interface IOAuthProviderService
{
    IReadOnlyList<OAuthProviderAvailability> GetProviders();
    OAuthStartResult Start(string provider, string callbackUrl, string returnUrl);
    Task<OAuthCallbackResult> HandleCallbackAsync(string provider, string code, string state, string callbackUrl, CancellationToken ct);
    Task<AuthSessionDto?> ExchangeAsync(string exchangeCode, CancellationToken ct);
}
