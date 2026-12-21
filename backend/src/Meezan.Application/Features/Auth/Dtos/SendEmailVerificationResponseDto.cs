namespace Meezan.Application.Features.Auth.Dtos;

public sealed record SendEmailVerificationResponseDto(
    string Message,
    bool Delivered,
    string? DevPreviewCode);
