namespace Meezan.Application.Features.Auth.Dtos;

public sealed record SendLoginOtpResponseDto(
    bool Sent,
    bool Delivered,
    string? DevPreviewCode);
