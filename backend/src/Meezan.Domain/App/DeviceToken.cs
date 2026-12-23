namespace Meezan.Domain.App;

public sealed class DeviceToken
{
    public long Id { get; init; }
    public required string UserId { get; set; }
    public required string Token { get; init; }
    public DevicePlatform Platform { get; set; }
    public DateTime CreatedAt { get; init; }
    public DateTime LastSeenAt { get; set; }
}
