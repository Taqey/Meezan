using Meezan.Application.Features.DataSources.Common.Helpers;
using Meezan.Application.Features.DataSources.Common.Models;
using Meezan.Domain.Entities.Platform;

namespace Meezan.UnitTests.Application;

/// <summary>The numbers of the page on 24 December 2026, and what must never get past.</summary>
public sealed class GoldCheckTests
{
    private static readonly DateTime Now = new(2026, 12, 24, 20, 0, 0, DateTimeKind.Utc);
    private static readonly SourceGold Page = Gold(5625, 5575, 107);

    [Fact]
    public void The_real_page_is_believed() => Assert.Null(GoldCheck.Problem(Page, Last(5600, 23), Now));

    [Fact]
    public void Without_an_earlier_price_the_other_checks_still_hold()
    {
        Assert.Null(GoldCheck.Problem(Page, null, Now));
        Assert.NotNull(GoldCheck.Problem(Gold(5625, 5700, 107), null, Now));
    }

    [Theory]
    [InlineData(5575, 5625, 107, "not above")] // The two columns changed places.
    [InlineData(5625, 5400, 107, "too far apart")]
    [InlineData(5625, 5575, 600, "world")] // More than 8% above.
    [InlineData(5625, 5575, -200, "world")] // More than 2% below.
    [InlineData(5625, 5575, 5625, "world")]
    public void A_price_that_cannot_be_is_refused(int sell, int buy, int aboveWorld, string reason) => Assert.Contains(reason, GoldCheck.Problem(Gold(sell, buy, aboveWorld), null, Now));

    [Fact]
    public void The_page_must_agree_with_itself()
    {
        Assert.Contains("karat 18", GoldCheck.Problem(Page with { Others = [new(18, 4900, 4778.5m)] }, null, Now));
        Assert.Contains("karat 24", GoldCheck.Problem(Page with { Others = [new(24, 6428.5m, 6300)] }, null, Now));
        Assert.Contains("pound", GoldCheck.Problem(Page with { PoundSell = 46000 }, null, Now));
    }

    [Fact]
    public void A_time_that_has_not_come_is_refused() => Assert.Contains("not come yet", GoldCheck.Problem(Page with { AtUtc = Now.AddHours(1) }, null, Now));

    [Theory]
    [InlineData(5000, 23, true)] // 12.5% in a day.
    [InlineData(5200, 23, false)] // 8% is a wild day, and is stored with a note.
    [InlineData(5000, 20, false)] // Four days old: nothing to compare with.
    public void A_jump_is_refused_only_against_a_recent_price(int last, int day, bool refused) => Assert.Equal(refused, GoldCheck.Problem(Page, Last(last, day), Now) is not null);

    private static SourceGold Gold(decimal sell, decimal buy, decimal aboveWorld) =>
        new(sell, buy, aboveWorld, sell * 8, buy * 8, new(2026, 12, 24, 18, 44, 27, DateTimeKind.Utc), "Test", [new(24, sell * 24 / 21, buy * 24 / 21), new(18, sell * 18 / 21, buy * 18 / 21)]);

    private static GoldQuote Last(decimal price, int day) => new() { Karat = 21, PricePerGram = price, PricedOn = new(2026, 12, day), Source = "Test" };
}
