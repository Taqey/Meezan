using Meezan.Infrastructure.Services.Funds.Clients;
using Meezan.Infrastructure.Services.Scraping.Clients;
using Xunit;

namespace Meezan.Infrastructure.Tests.Scraping;

public class StartaAndMubasherScraperTests
{
    [Fact]
    public void ParseStartaFundsJson_ParsesHubResponseCorrectly()
    {
        const string json = """
        [
          {
            "fund_id": 6145,
            "slug": "6145-mubasher-misr-equity-fund-mubasher-equity",
            "display_name_ar": "صندوق مباشر مصر للأسهم",
            "display_name_en": "Mubasher Misr Equity Fund",
            "manager_name": "مباشر لإدارة المحافظ",
            "manager_name_en": "Mubasher Securities Portfolio Management",
            "fund_type": "equity",
            "fund_type_label_ar": "صناديق الأسهم",
            "fund_type_label_en": "Equity Fund",
            "risk_level_en": "High",
            "is_shariah": true,
            "latest_nav": 1.95,
            "currency": "EGP",
            "returns_3m": -4.08,
            "returns_1y": 61.60,
            "returns_3y": null,
            "last_nav_date": "2026-12-02"
          }
        ]
        """;

        var res = StartaFundClient.ParseStartaFundsJson(json);

        Assert.Single(res.Funds);
        var fund = res.Funds[0];
        Assert.Equal(6145, fund.Id);
        Assert.Equal("6145", fund.PublicId);
        Assert.Equal("صندوق مباشر مصر للأسهم", fund.Name);
        Assert.Equal("Mubasher Misr Equity Fund", fund.NameEn);
        Assert.True(fund.IsIslamic);
        Assert.Equal("1.95", fund.CurrentPrice);
        Assert.Equal("-4.08", fund.Returns?.M3);
        Assert.Equal("61.60", fund.Returns?.Y1);
        Assert.Null(fund.Returns?.Y3);
    }

    [Fact]
    public async Task ParseStartaFundsHtmlAsync_ParsesTableRowMarkup()
    {
        const string html = """
        <html><body>
        <article class="ftable-row ftable-cols" data-fund-href="/Funds/6145-mubasher-misr-equity-fund-mubasher-equity">
          <div class="ftable-cell ftable-fundcell">
            <div class="min-w-0">
              <a class="ftable-name" href="https://startamarkets.com/Funds/6145-mubasher-misr-equity-fund-mubasher-equity" title="Mubasher Misr Equity Fund Mubasher Equity">Mubasher Misr Equity Fund Mubasher Equity</a>
              <div class="mt-0.5 truncate text-xs text-muted">Mubasher Securities Portfolio Management</div>
            </div>
          </div>
          <div class="ftable-cell text-sm text-muted" data-mob-label="Type">Equity Fund</div>
          <div class="ftable-cell" data-mob-label="Risk"><span class="chip risk-chip risk-high">High</span></div>
          <div class="ftable-cell" data-mob-label="NAV"><span class="ftable-num text-main">EGP 1.95</span></div>
          <div class="ftable-cell" data-mob-label="3M"><span class="ftable-num text-red-500">-4.08%</span></div>
          <div class="ftable-cell" data-mob-label="1Y"><span class="ftable-num text-emerald-600">+61.60%</span></div>
          <div class="ftable-cell" data-mob-label="3Y"><span class="ftable-num text-muted">—</span></div>
          <div class="ftable-cell"><button type="button" data-compare-fund="6145">Compare</button></div>
        </article>
        </body></html>
        """;

        var res = await StartaFundClient.ParseStartaFundsHtmlAsync(html, CancellationToken.None);

        Assert.Single(res.Funds);
        var fund = res.Funds[0];
        Assert.Equal(6145, fund.Id);
        Assert.Equal("Mubasher Misr Equity Fund Mubasher Equity", fund.Name);
        Assert.Equal("1.95", fund.CurrentPrice);
        Assert.Equal("EGP", fund.Currency);
        Assert.Equal("-4.08", fund.Returns?.M3);
        Assert.Equal("61.60", fund.Returns?.Y1);
        Assert.Null(fund.Returns?.Y3);
    }

    [Fact]
    public void ParseStartaNavHistoryJson_UsesNavAdjustedWhenPresent()
    {
        const string json = """
        [
          { "date": "2026-12-01", "nav": 200.0, "nav_adjusted": 20.0 },
          { "date": "2026-12-02", "nav": 20.5, "nav_adjusted": 20.5 }
        ]
        """;

        var res = StartaFundClient.ParseStartaNavHistoryJson(json);

        Assert.Equal(2, res.Data.Length);
        Assert.Equal("2026-12-01", res.Data[0].Date);
        Assert.Equal("20.0", res.Data[0].Price);
        Assert.Equal("20.5", res.Data[1].Price);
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

    [Fact]
    public void ParseGridFilterJson_ParsesSimplyWallStGrowthAndPeg()
    {
        const string json = """
        {
          "meta": { "total_records": 228 },
          "data": [
            {
              "id": 123,
              "name": "Palm Hills Developments",
              "ticker_symbol": "phdc",
              "grid": {
                "data": {
                  "share_price": 11.36,
                  "pe": 7.95,
                  "net_income_growth_annual": 0.547,
                  "revenue_growth_annual": 0.422
                }
              }
            }
          ]
        }
        """;

        var (items, total) = SimplyWallStClient.ParseGridFilterJson(json);

        Assert.Equal(228, total);
        Assert.Single(items);
        var phdc = items[0];
        Assert.Equal("PHDC", phdc.Ticker);
        Assert.Equal(11.36m, phdc.SharePrice);
        Assert.Equal(7.95m, phdc.PeRatio);
        Assert.Equal(54.70m, phdc.EarningsGrowthPct);
        Assert.Equal(42.20m, phdc.RevenueGrowthPct);
        Assert.NotNull(phdc.PegRatio);
        Assert.True(phdc.PegRatio > 0 && phdc.PegRatio < 0.2m);
    }
}
