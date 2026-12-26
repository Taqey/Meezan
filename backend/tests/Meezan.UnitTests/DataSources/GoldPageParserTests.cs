using Meezan.Infrastructure.DataSources.Catalog;
using Meezan.Infrastructure.DataSources.Gold;

namespace Meezan.UnitTests.DataSources;

public sealed class GoldPageParserTests
{
    private static readonly string Page = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Cases", "gold-page.html"));

    [Fact]
    public void Reads_every_karat_with_the_time_of_the_page()
    {
        var gold = GoldPageParser.Read(Page)!;

        Assert.Equal((5625m, 5575m, 107m, 45000m, 44600m), (gold.Sell, gold.Buy, gold.AboveWorld, gold.PoundSell, gold.PoundBuy));
        Assert.Equal(new DateTime(2026, 12, 24, 18, 44, 27, DateTimeKind.Utc), gold.AtUtc);
        Assert.Equal([(24, 6428.5m, 6371.5m), (22, 5892.75m, 5840.5m), (18, 4821.5m, 4778.5m), (14, 3750m, 3716.75m)], gold.Others.Select(x => (x.Karat, x.Sell, x.Buy)));
    }

    [Theory]
    [InlineData("datetime=\"2026", "datetime=\"soon 2026")] // No time.
    [InlineData("data-unit=\"18\"", "data-unit=\"\"")] // A karat is missing.
    [InlineData(">5575<", ">on request<")] // A price is not a number.
    [InlineData("data-testid=\"prices-row\"", "data-testid=\"row\"")] // Another page.
    public void A_page_of_another_shape_gives_nothing(string from, string to)
    {
        Assert.Contains(from, Page);
        Assert.Null(GoldPageParser.Read(Page.Replace(from, to)));
    }

    [Fact]
    public void The_past_is_five_years_of_days_in_a_row_covering_the_long_chart()
    {
        var file = GoldHistoryCatalog.File;
        Assert.Equal((1851, new DateOnly(2021, 12, 1), new DateOnly(2026, 12, 25)), (file.Days.Count, file.Days[0].On, file.Days[^1].On));
        Assert.Equal(Enumerable.Range(0, file.Days.Count).Select(i => file.Days[0].On.AddDays(i)), file.Days.Select(x => x.On));
        Assert.All(file.Days, x => Assert.InRange(x.Sell, 700, 8000));
    }
}
