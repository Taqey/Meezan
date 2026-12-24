namespace Meezan.Domain.Entities.Assistant;

/// <summary>A decision tool with the numbers the user typed; the result is always computed again.</summary>
public sealed class SavedDecision
{
    private SavedDecision() { }

    public long Id { get; private set; }
    public string UserId { get; private set; } = string.Empty;
    public string Tool { get; private set; } = string.Empty;
    public string Inputs { get; private set; } = "{}";
    public DateTime SavedAt { get; private set; }

    public static SavedDecision Create(string userId, string tool, string inputsJson, DateTime now)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);
        ArgumentException.ThrowIfNullOrWhiteSpace(tool);
        ArgumentException.ThrowIfNullOrWhiteSpace(inputsJson);
        return new SavedDecision { UserId = userId, Tool = tool, Inputs = inputsJson, SavedAt = now };
    }
}
