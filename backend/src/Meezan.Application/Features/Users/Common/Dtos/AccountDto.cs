namespace Meezan.Application.Features.Users.Common.Dtos;

/// <param name="Details">Missing exactly when NeedsDetails is true.</param>
public sealed record AccountDto(
    string Email,
    bool TwoFactorEnabled,
    PersonalDetailsDto? Details = null,
    bool? NeedsDetails = null);
