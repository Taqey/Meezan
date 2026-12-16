using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Text;
using Microsoft.AspNetCore.Identity;

namespace Meezan.Infrastructure.Identity;

public sealed record TwoFactorSetupDto(string SharedKey, string AuthenticatorUri, bool TwoFactorEnabled);
