namespace Meezan.Application.Common.Models;

public enum StockEventKind
{
    /// <summary>Cash for each share.</summary>
    Dividend,

    /// <summary>Bonus shares or a split. Worked out from prices, never an announcement.</summary>
    Split
}
