namespace Meezan.Application.Features.Auth.Common.Dtos;

/// <param name="NeedsDetails">Only when true: the account came from the old site and has to complete PUT /me before anything personal opens.</param>
public sealed record SessionDto(
    string AccessToken,
    string RefreshToken,
    DateTime ExpiresAt,
    bool? NeedsDetails = null);
