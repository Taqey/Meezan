using Meezan.Application.Features.DataSources.Commands.RefreshGold;
using Meezan.FunctionalTests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Meezan.FunctionalTests.Features.DataSources;

[Collection(ApiCollection.Name)]
public sealed class GoldTests(ApiHost host) : SyncTest(host)
{
    [Fact]
    public async Task A_page_becomes_the_price_the_chart_and_the_value_of_gold_by_weight_and_a_bad_one_changes_nothing()
    {
        // The clock of these tests stands still, and a price from after it is refused.
        var at = Services.GetRequiredService<TimeProvider>().GetUtcNow().AddMinutes(-5);
        await using var context = TestDatabases.NewContext();
        var kept = await context.GoldQuotes.AsNoTracking().SingleAsync(x => x.Karat == 21);
        try
        {
            Sources.Answer("/prices", Page(at, 5625, 5575));
            Assert.True((await SendAsync(new RefreshGoldCommand())).IsSuccess);
            Assert.Single(Sources.Asked);
            var stored = await context.GoldQuotes.AsNoTracking().SingleAsync(x => x.Karat == 21);
            Assert.Equal((5625m, 5575m, "iSagha"), (stored.PricePerGram, stored.BuyPerGram, stored.Source));

            Sources.Answer("/prices", Page(at.AddMinutes(1), 5575, 5625));
            Assert.False((await SendAsync(new RefreshGoldCommand())).IsSuccess);
            Sources.Refuse = true;
            Assert.False((await SendAsync(new RefreshGoldCommand())).IsSuccess);
            Assert.Equal(5625m, (await context.GoldQuotes.AsNoTracking().SingleAsync(x => x.Karat == 21)).PricePerGram);
        }
        finally
        {
            await context.GoldQuotes.Where(x => x.Karat == 21).ExecuteUpdateAsync(x => x
                .SetProperty(q => q.PricePerGram, kept.PricePerGram).SetProperty(q => q.BuyPerGram, kept.BuyPerGram).SetProperty(q => q.PricedAt, kept.PricedAt)
                .SetProperty(q => q.PricedOn, kept.PricedOn).SetProperty(q => q.Source, kept.Source));
        }
    }

    private static string Page(DateTimeOffset at, decimal sell, decimal buy)
    {
        var rows = new[] { 14, 18, 21, 22, 24 }.Select(k => Row($"{k}", $"عيار {k}", sell * k / 21, buy * k / 21)).Append(Row("pound", "جنيه ذهب", sell * 8, buy * 8));
        return $"<time datetime=\"{at:O}\" data-testid=\"prices-updated\"></time><table>{string.Concat(rows)}</table>";
    }

    private static string Row(string unit, string name, decimal sell, decimal buy) => FormattableString.Invariant(
        $"<tr data-testid=\"prices-row\" data-unit=\"{unit}\"><td>{name}</td><td><span data-testid=\"price-figure\">{sell:0.##}</span></td><td data-gap=\"positive\"><span data-testid=\"price-figure\">{sell * 0.02m:0.##}</span></td><td><span data-testid=\"price-figure\">{buy:0.##}</span></td></tr>");
}
