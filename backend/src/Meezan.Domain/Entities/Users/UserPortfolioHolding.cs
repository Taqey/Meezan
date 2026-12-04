namespace Meezan.Domain.Entities;

public class UserPortfolioHolding
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    /// <summary>Bucket key: fi | core | gold | sat | emergency | other</summary>
    public string Bucket { get; set; } = "core";
    public string AssetName { get; set; } = string.Empty;
    public decimal CurrentValueEgp { get; set; }
    public string? Notes { get; set; }
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}
