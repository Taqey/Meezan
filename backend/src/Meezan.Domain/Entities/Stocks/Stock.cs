using Meezan.Domain.Entities.Shariah;

namespace Meezan.Domain.Entities.Stocks;

public sealed class Stock
{
    public int Id { get; set; }
    public required string Ticker { get; set; }
    public required string OfficialNameAr { get; set; }
    public string? OfficialNameEn { get; set; }

    /// <summary>Approved short name. Null falls back to the official one in <see cref="NameAr"/>.</summary>
    public string? DisplayName { get; set; }
    public string? DisplayNameEn { get; set; }

    /// <summary>Computed by SQL Server: the name to show.</summary>
    public string NameAr { get; private set; } = string.Empty;
    public string NameEn { get; private set; } = string.Empty;

    public int? SectorId { get; set; }
    public Sector? Sector { get; set; }
    public string? Logo { get; set; }
    public string Currency { get; set; } = "EGP";
    public bool IsActive { get; set; } = true;

    public StockQuote? Quote { get; set; }
    public StockFundamentals? Fundamentals { get; set; }
    public StockValuation? Valuation { get; set; }
    public StockLevels? Levels { get; set; }
    public ShariahVerdict? Shariah { get; set; }
}
