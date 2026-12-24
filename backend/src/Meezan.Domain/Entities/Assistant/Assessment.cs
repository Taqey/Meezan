using Meezan.Domain.Enums.Assistant;

namespace Meezan.Domain.Entities.Assistant;

/// <summary>One round of the investing questions. Asking again starts a new version and keeps the old one.</summary>
public sealed class Assessment
{
    private Assessment() { }

    public long Id { get; private set; }
    public string UserId { get; private set; } = string.Empty;
    public int Version { get; private set; }

    /// <summary>JSON object: question key to the chosen value, as in the contract's AssessmentDto.</summary>
    public string Answers { get; private set; } = "{}";
    public DateTime StartedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }
    public DateTime? CompletedAt { get; private set; }

    /// <summary>Null uses the suggested amount.</summary>
    public decimal? MonthlyAmount { get; private set; }
    public decimal LumpSum { get; private set; }
    public InvestmentWay Way { get; private set; }
    public byte[] RowVersion { get; private set; } = [];

    public static Assessment Start(string userId, int version, DateTime now)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);
        ArgumentOutOfRangeException.ThrowIfLessThan(version, 1);
        return new Assessment { UserId = userId, Version = version, StartedAt = now, UpdatedAt = now };
    }

    public void SaveAnswers(string answersJson, bool isComplete, DateTime now)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(answersJson);
        (Answers, UpdatedAt) = (answersJson, now);
        CompletedAt = isComplete ? CompletedAt ?? now : null;
    }

    public void SetAmounts(decimal? monthly, decimal lumpSum, InvestmentWay way, DateTime now)
    {
        if (monthly is { } value) ArgumentOutOfRangeException.ThrowIfNegative(value, nameof(monthly));
        ArgumentOutOfRangeException.ThrowIfNegative(lumpSum);
        (MonthlyAmount, LumpSum, Way, UpdatedAt) = (monthly, lumpSum, way, now);
    }
}
