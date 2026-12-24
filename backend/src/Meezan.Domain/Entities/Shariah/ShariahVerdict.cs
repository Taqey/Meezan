using Meezan.Domain.Enums.Shariah;

namespace Meezan.Domain.Entities.Shariah;

public sealed class ShariahVerdict
{
    public int StockId { get; set; }
    public ShariahState State { get; set; }

    /// <summary>Keys of the sources and standards that said compliant, for example HalalBourse or egx33, or board for the company's own.</summary>
    public List<string> DecidedBy { get; set; } = [];
    public bool? ActivityOk { get; set; }
    public string? ActivityAr { get; set; }
    public string? ActivityEn { get; set; }
    public bool HasBoard { get; set; }
    public decimal? ProhibitedIncomePct { get; set; }
    public decimal? InterestDebtPct { get; set; }

    /// <summary>Purification rates by method; the names follow the four methods of the product spec.</summary>
    public decimal? MusaffaRatePct { get; set; }
    public decimal? SpRatePct { get; set; }
    public decimal? AaoifiIncomePerShare { get; set; }
    public decimal? FaisalRatePct { get; set; }
    public bool IsManual { get; set; }
    public DateTime DecidedAt { get; set; }
}
