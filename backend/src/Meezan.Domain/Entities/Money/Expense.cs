namespace Meezan.Domain.Entities.Money;

public sealed class Expense
{
    private Expense() { }

    public long Id { get; private set; }
    public string UserId { get; private set; } = string.Empty;

    /// <summary>Made on the phone, so a retry never records the same expense twice.</summary>
    public string ClientId { get; private set; } = string.Empty;
    public int CategoryId { get; private set; }
    public decimal Amount { get; private set; }
    public DateOnly SpentOn { get; private set; }

    /// <summary>The line as the user typed it.</summary>
    public string? Note { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    public static Expense Create(string userId, string clientId, int categoryId, decimal amount, DateOnly spentOn, string? note, DateTime now)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);
        ArgumentException.ThrowIfNullOrWhiteSpace(clientId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);
        return new Expense
        {
            UserId = userId,
            ClientId = clientId,
            CategoryId = categoryId,
            Amount = amount,
            SpentOn = spentOn,
            Note = Clean(note),
            CreatedAt = now
        };
    }

    public void Edit(int categoryId, decimal amount, DateOnly spentOn, string? note, DateTime now)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);
        (CategoryId, Amount, SpentOn, Note, UpdatedAt) = (categoryId, amount, spentOn, Clean(note), now);
    }

    private static string? Clean(string? note) => string.IsNullOrWhiteSpace(note) ? null : note.Trim();
}
