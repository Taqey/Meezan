using Meezan.Application.Common.Models;
using Meezan.Application.Features.DataSources.Common.Models;

namespace Meezan.Application.Features.DataSources.Common.Helpers;

/// <summary>Which stated dividends can be shown. One that looks wrong is left out and named, never corrected.</summary>
public static class DividendRules
{
    /// <summary>More than half of the price is a wrong unit or a price of another time.</summary>
    private const decimal MostOfPrice = 0.5m;
    private const string Pound = "EGP";

    public static IEnumerable<StockEvent> ToEvents(string ticker, string currency, decimal price, IEnumerable<SourceDividend> dividends, Action<string> note)
    {
        foreach (var dividend in dividends)
        {
            // Shares priced in dollars come with an amount in pounds, and nothing says so.
            if (currency != Pound) note($"{ticker}: dividend of {dividend.ExDay:yyyy-MM-dd} left out, the share is in {currency} and the unit of {dividend.Amount:0.####} is not known.");
            else if (dividend.Amount > price * MostOfPrice) note($"{ticker}: dividend of {dividend.ExDay:yyyy-MM-dd} left out, {dividend.Amount:0.####} is too much for a price of {price:0.####}.");
            else yield return new(ticker, StockEventKind.Dividend, dividend.ExDay, decimal.Round(dividend.Amount, 4), dividend.PaidOn >= dividend.ExDay ? dividend.PaidOn : null);
        }
    }
}
