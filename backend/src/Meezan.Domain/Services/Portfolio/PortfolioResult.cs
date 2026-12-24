namespace Meezan.Domain.Services.Portfolio;

/// <summary>Percentages are percent points. Rows hold every stock the user picked, largest first.</summary>
/// <param name="Fallback">No stock beat the safe rate, so the least bad are split equally.</param>
public sealed record PortfolioResult(
    IReadOnlyList<PortfolioRow> Rows,
    decimal Used,
    decimal Cash,
    double ExpectedReturn,
    double Volatility,
    double Sharpe,
    bool Fallback);
