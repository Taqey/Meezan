using Meezan.Infrastructure.OldSchema.Entities.Stocks;
using Meezan.Infrastructure.OldSchema.Enums.Shariah;

namespace Meezan.Infrastructure.OldSchema.Entities.Shariah;

public class ShariahSourceOpinion
{
    public int Id { get; set; }
    public int StockId { get; set; }
    public ShariahSourceKey SourceKey { get; set; }

    /// <summary>
    /// Three-state per (stock, board) pair, same rule for all 7 boards: "compliant",
    /// "non_compliant", or null = this board has no opinion on this stock — never
    /// defaulted to either verdict, never counted in any aggregate.
    /// </summary>
    public string? Status { get; set; }
    public decimal? Percentage { get; set; }
    public string? Note { get; set; }
    public string? PdfUrl { get; set; }
    public DateTime? SourceLastUpdated { get; set; }
    public DateTime FetchedAt { get; set; }

    /// <summary>
    /// JSON blob holding source-specific extra fields
    /// (grade/sector/industry/ranking for Musaffa;
    ///  purity/haram_percentage/sector/statement_date for Kashif;
    ///  haram_percentage/avg_market_cap/total_assets/deposits_percentage/loans_percentage/liquid_assets_percentage for Osoul).
    /// </summary>
    public string? ExtraData { get; set; }

    public Stock? Stock { get; set; }
}
