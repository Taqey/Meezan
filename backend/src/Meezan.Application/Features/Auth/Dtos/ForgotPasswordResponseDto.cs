namespace Meezan.Application.Features.Auth.Dtos;

public sealed record ForgotPasswordResponseDto(
    string Message,
    string Channel,
    bool Delivered,
    string? DevPreviewCode);
