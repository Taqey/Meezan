using Meezan.Domain.Enums.Users;

namespace Meezan.Domain.Entities.Users;

/// <summary>A rule on exactly one stock or one fund.</summary>
public sealed class Alert
{
    private Alert() { }

    public long Id { get; private set; }
    public string UserId { get; private set; } = string.Empty;
    public int? StockId { get; private set; }
    public int? FundId { get; private set; }
    public AlertRule Rule { get; private set; }
    public decimal? Threshold { get; private set; }
    public bool IsOn { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? LastTriggeredAt { get; private set; }

    public static Alert OfStock(string userId, int stockId, AlertRule rule, decimal? threshold, DateTime now)
    {
        RequireThreshold(rule, threshold);
        return new Alert { UserId = userId, StockId = stockId, Rule = rule, Threshold = threshold, IsOn = true, CreatedAt = now };
    }

    public static Alert OfFund(string userId, int fundId, AlertRule rule, decimal? threshold, DateTime now)
    {
        if (rule is AlertRule.BelowFairValue or AlertRule.ShariahChanged) throw new ArgumentException("This rule is for stocks only.", nameof(rule));
        RequireThreshold(rule, threshold);
        return new Alert { UserId = userId, FundId = fundId, Rule = rule, Threshold = threshold, IsOn = true, CreatedAt = now };
    }

    public void Switch(bool isOn) => IsOn = isOn;

    public void Trigger(DateTime now) => LastTriggeredAt = now;

    private static void RequireThreshold(AlertRule rule, decimal? threshold)
    {
        var needsPrice = rule is AlertRule.PriceAbove or AlertRule.PriceBelow;
        if (needsPrice != threshold > 0) throw new ArgumentException("Price rules need a price above zero; the others take none.", nameof(threshold));
    }
}
