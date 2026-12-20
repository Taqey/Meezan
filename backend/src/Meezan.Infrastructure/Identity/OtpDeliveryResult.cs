namespace Meezan.Infrastructure.Identity;

public sealed record OtpDeliveryResult(bool Delivered, string Channel, string? DevPreviewCode);
