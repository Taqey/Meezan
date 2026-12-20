namespace Meezan.Infrastructure.Identity;

internal sealed class OtpEntry
{
    public required byte[] CodeHash { get; init; }
    public required string UserId { get; init; }
    public int Attempts { get; set; }
}
