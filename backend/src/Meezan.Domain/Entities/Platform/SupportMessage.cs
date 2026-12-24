using Meezan.Domain.Enums.Platform;

namespace Meezan.Domain.Entities.Platform;

public sealed class SupportMessage
{
    public long Id { get; init; }
    public required string UserId { get; init; }
    public SupportTopic Topic { get; init; }
    public required string Message { get; init; }

    /// <summary>The screen or number it is about.</summary>
    public string? About { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime? HandledAt { get; set; }
}
