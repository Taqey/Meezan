using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Meezan.Domain.Entities;
using Meezan.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Meezan.Infrastructure.Identity;

public sealed record AuthSessionDto(
    string AccessToken,
    DateTime ExpiresAtUtc,
    string RefreshToken,
    DateTime RefreshExpiresAtUtc,
    AuthUserDto User);
