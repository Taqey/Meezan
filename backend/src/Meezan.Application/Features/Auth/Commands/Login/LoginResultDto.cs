using Meezan.Application.Features.Auth.Common.Dtos;

namespace Meezan.Application.Features.Auth.Commands.Login;

/// <summary>Either a session or a second step is present, never both.</summary>
public sealed record LoginResultDto(
    SessionDto? Session = null,
    string? ChallengeToken = null,
    bool? EmailUnverified = null);
