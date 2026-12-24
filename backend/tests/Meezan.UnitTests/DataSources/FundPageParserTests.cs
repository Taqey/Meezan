using Meezan.Infrastructure.DataSources.Catalog;
using Meezan.Infrastructure.DataSources.Funds.Pages;

namespace Meezan.UnitTests.DataSources;

public sealed class FundPageParserTests
{
    private static readonly string Page = Read("fund-page.html");

    [Fact]
    public void Reads_the_price_with_its_own_day()
    {
        var fund = FundPageParser.ReadFund(Page)!;

        Assert.Equal((80, "MEF", "MUBASHER", "EGP", "EG"), (fund.Id, fund.Code, fund.AssetManager!.Code, fund.Currency, fund.Country));
        Assert.Equal(("1.8749", "2026-12-21"), (fund.CurrentPrice, fund.LastPriceUpdate));
        Assert.Contains("2026-12-24T", Page); // The day the site was refreshed is on the page too, and is not taken.
        Assert.Equal(("وصف مختصر.", "Mubasher Equity Fund – open-ended."), (fund.Description, fund.DescriptionEn));
    }

    [Theory]
    [InlineData("")]
    [InlineData("<html><body>Not found</body></html>")]
    [InlineData("<script>self.__next_f.push([1,\"{\\\"fund\\\":{\\\"id\\\":80,\\\"code\\\":\"])</script>")]
    public void A_page_of_another_shape_gives_nothing(string html) => Assert.Null(FundPageParser.ReadFund(html));

    [Fact]
    public void Reads_each_fund_of_the_list_once_and_no_other_page() =>
        Assert.Equal(["mubasher-equity-fund", "spwo-etf", "al-masry-fund-egyptian-arab-land-bank", "sp-funds-s&p-500-sharia-industry-exclusions-etf"], FundPageParser.ReadList(Read("fund-list.html")));

    [Fact]
    public void The_catalog_knows_a_page_for_each_of_our_funds()
    {
        Assert.Equal((172, 172, 172), (FundPageCatalog.All.Count, FundPageCatalog.All.Select(x => x.Key).Distinct().Count(), FundPageCatalog.All.Select(x => x.Page).Distinct().Count()));
        Assert.All(FundPageCatalog.All, x => Assert.StartsWith("https://", FundsProvider.PageUrl(x.Page)));
    }

    private static string Read(string name) => File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Cases", name));
}
