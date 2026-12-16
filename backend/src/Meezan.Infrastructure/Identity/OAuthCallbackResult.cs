using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Identity;
using Meezan.Application.Common.Interfaces.Caching;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Meezan.Infrastructure.Identity;

public sealed record OAuthCallbackResult(bool Ok, string? RedirectUrl, string? ErrorMessage);
