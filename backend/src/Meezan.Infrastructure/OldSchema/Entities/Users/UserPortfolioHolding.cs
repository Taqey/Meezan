using Meezan.Infrastructure.OldSchema.Events;
using Meezan.Infrastructure.OldSchema.Primitives;

namespace Meezan.Infrastructure.OldSchema.Entities.Users;

public class UserPortfolioHolding : AggregateRoot<int>
{
    public string UserId { get; set; } = string.Empty;
    /// <summary>Bucket key: fi | core | gold | sat | emergency | other</summary>
    public string Bucket { get; set; } = "core";
    public string AssetName { get; set; } = string.Empty;
    public decimal CurrentValueEgp { get; set; }
    public string? Notes { get; set; }
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;

    public void UpdatePosition(string bucket, string assetName, decimal currentValueEgp, string? notes)
    {
        if (currentValueEgp < 0)
            throw new ArgumentOutOfRangeException(nameof(currentValueEgp), "Holding value cannot be negative.");

        Bucket = string.IsNullOrWhiteSpace(bucket) ? "core" : bucket.Trim().ToLowerInvariant();
        AssetName = assetName.Trim();
        CurrentValueEgp = currentValueEgp;
        Notes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim();
        UpdatedAtUtc = DateTime.UtcNow;
        RaiseDomainEvent(new HoldingUpdatedDomainEvent(Id, UserId, Bucket, CurrentValueEgp));
    }
}
