using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Meezan.Domain.Entities;
using Meezan.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Meezan.Infrastructure.Identity;

public sealed record AuthUserDto(
    string Id,
    string Email,
    string FullName,
    IList<string> Roles,
    bool TwoFactorEnabled,
    string? PhoneNumber);
