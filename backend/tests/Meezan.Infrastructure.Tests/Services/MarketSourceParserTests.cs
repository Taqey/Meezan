using Meezan.Infrastructure.DataSources.Stocks.Page;
using Meezan.Infrastructure.DataSources.Stocks.Quotes.Bulk;

namespace Meezan.Infrastructure.Tests.Services;

/// <summary>The parsers of the market sources, on recorded answers.</summary>
public sealed class MarketSourceParserTests
{
    [Fact]
    public void TradingViewScraperClient_Parses_Scanner_Json_Correctly()
    {
        const string json = """
        {
          "totalCount": 2,
          "data": [
            { "s": "EGX:COMI", "d": ["COMI", 125.5, -0.4, 429047441895, "EGP", 7.8, 2.1, 126.0, 127.0, 124.0] },
            { "s": "EGX:TMGH", "d": ["TMGH", 87.3, 1.25, 180307208252, "EGP", null, null] }
          ]
        }
        """;

        var quotes = TradingViewScraperClient.ParseScannerResponse(json);

        Assert.Equal(2, quotes.Count);
        Assert.Equal("COMI", quotes[0].Ticker);
        Assert.Equal(125.5m, quotes[0].Close);
        Assert.Equal(-0.4m, quotes[0].ChangePct);
        Assert.Equal(429047441895m, quotes[0].MarketCap);
        Assert.Equal(7.8m, quotes[0].PeRatio);
        Assert.Equal(2.1m, quotes[0].PbRatio);
        Assert.Equal(126.0m, quotes[0].Open);
        Assert.Equal(127.0m, quotes[0].High);
        Assert.Equal(124.0m, quotes[0].Low);
        Assert.Equal("TMGH", quotes[1].Ticker);
        Assert.Null(quotes[1].PeRatio);
        Assert.Null(quotes[1].High);

        var pivot = TradingViewScraperClient.ComputeNextSessionPivot(quotes[0].High, quotes[0].Low, quotes[0].Close);
        Assert.NotNull(pivot);
        Assert.Equal(125.50m, pivot.Value.Pivot);
        Assert.Equal(127.00m, pivot.Value.R1);
        Assert.Equal(124.00m, pivot.Value.S1);
        Assert.Equal(128.50m, pivot.Value.R2);
        Assert.Equal(122.50m, pivot.Value.S2);
    }

    [Fact]
    public async Task ParseBulkSupportResistanceTableHtmlAsync_ParsesMubasherRows()
    {
        const string html = """
        <html><body><table><tbody>
          <tr class="border-b border-theme transition-colors bg-white">
            <td>آراب ديري-باندا</td>
            <td class="keep-ltr">2.95</td>
            <td class="keep-ltr text-negative"> -1.99% </td>
            <td>
              <div class="flex items-center gap-1 w-64">
                <span class="w-10 shrink-0 text-end text-[10px] text-muted keep-ltr">2.88</span>
                <div class="flex flex-1 items-center"></div>
                <span class="w-10 shrink-0 text-start text-[10px] text-muted keep-ltr">3.08</span>
              </div>
            </td>
            <td>٢ ديسمبر ٢٠٢٦</td>
          </tr>
        </tbody></table></body></html>
        """;

        var rows = await MubasherScraperClient.ParseBulkSupportResistanceTableHtmlAsync(html, CancellationToken.None);

        Assert.Single(rows);
        Assert.Equal("آراب ديري-باندا", rows[0].CompanyNameAr);
        Assert.Equal(2.95m, rows[0].LastPrice);
        Assert.Equal(-1.99m, rows[0].ChangePct);
        Assert.Equal(2.88m, rows[0].S1);
        Assert.Equal(3.08m, rows[0].R1);
    }

    [Fact]
    public void ParseBulkSupportResistanceApiJson_ParsesSaudAndComputesPivot()
    {
        const string json = """
        {
          "status": 200,
          "data": {
            "content": [
              {
                "name": "بنك البركة",
                "url": "/markets/EGX/stocks/SAUD",
                "lastPrice": 22.47,
                "changePercentage": 0.85,
                "l1Resistance": 23.08,
                "l2Resistance": 23.69,
                "l1Support": 21.78,
                "l2Support": 21.09
              }
            ],
            "isLast": true
          }
        }
        """;

        var (items, isLast) = MubasherScraperClient.ParseBulkSupportResistanceApiJson(json);

        Assert.True(isLast);
        Assert.Single(items);
        var saud = items[0];
        Assert.Equal("SAUD", saud.Ticker);
        Assert.Equal(22.47m, saud.LastPrice);
        Assert.Equal(0.85m, saud.ChangePct);
        Assert.Equal(21.78m, saud.S1);
        Assert.Equal(21.09m, saud.S2);
        Assert.Equal(23.08m, saud.R1);
        Assert.Equal(23.69m, saud.R2);
        Assert.NotNull(saud.Pivot);
    }
}
