using Meezan.Application.Features.Savings.Common.Dtos;
using Meezan.Application.Features.Savings.Common.Validation;
using Meezan.Domain.Entities.Money;
using Meezan.Domain.Enums.Money;
using Meezan.Domain.Services.Gold;

namespace Meezan.UnitTests.Domain;

public sealed class GoldSavingsTests
{
    private static readonly DateTime Now = new(2026, 12, 24, 20, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Its_value_follows_what_the_shop_pays()
    {
        Assert.Equal(95571.43m, GoldPrices.Value(20, 18, 5575));
        var gold = Gold(20, 18);
        gold.Reprice(6000);
        Assert.Equal(102857.14m, gold.Amount);
        gold.Reprice(null);
        Assert.Equal(102857.14m, gold.Amount);
    }

    [Fact]
    public void Taking_money_takes_grams_and_undo_gives_the_same_grams_back_at_any_price()
    {
        var gold = Gold(10, 21);
        var grams = gold.Change(-13937.5m, Now);
        Assert.Equal((-2.5m, 7.5m, 41812.5m), (grams, gold.Grams, gold.Amount));

        gold.Reprice(7000);
        gold.Undo(-13937.5m, grams, Now);
        gold.Reprice(7000);
        Assert.Equal((10m, 70000m), (gold.Grams, gold.Amount));
    }

    [Fact]
    public void Taking_everything_leaves_no_grams()
    {
        var gold = Gold(3.333m, 18);
        Assert.Equal(-3.333m, gold.Change(-gold.Amount, Now));
        Assert.Equal((0m, 0m), (gold.Grams, gold.Amount));
    }

    [Fact]
    public void An_amount_stays_an_amount()
    {
        var gold = SavingsAccount.Create("someone", SavingsKind.Gold, 9000, "bars", null, false, Now);
        gold.Reprice(9999);
        Assert.Equal((9000m, null), (gold.Amount, gold.Change(-1000, Now)));
        gold.Undo(-1000, null, Now);
        Assert.Equal((9000m, null), (gold.Amount, gold.Grams));
    }

    [Theory]
    [InlineData("gold", "bars", 10d, 21, null, true)]
    [InlineData("gold", "jewellery", 10.125, 18, true, true)]
    [InlineData("gold", "jewellery", null, null, true, true)]
    [InlineData("gold", "bars", 10d, null, null, false)]
    [InlineData("gold", "bars", null, 21, null, false)]
    [InlineData("gold", "bars", 10d, 20, null, false)]
    [InlineData("gold", "bars", 10d, 277, null, false)] // 277 is 21 in a byte.
    [InlineData("gold", "bars", 0d, 21, null, false)]
    [InlineData("gold", "bars", 1.0001, 21, null, false)]
    [InlineData("gold", "goldFund", 10d, 21, null, false)]
    [InlineData("cash", "home", 10d, 21, null, false)]
    [InlineData("gold", "bars", 10d, 21, true, false)] // Bars are not worn.
    public void Only_gold_that_can_be_weighed_is_taken_by_weight(string kind, string place, double? grams, int? karat, bool? worn, bool valid) =>
        Assert.Equal(valid, new SavingsBodyValidator().Validate(new SavingsBody(Enum.Parse<SavingsKind>(kind, true), 0, place, null, (decimal?)grams, karat, worn)).IsValid);

    private static SavingsAccount Gold(decimal grams, byte karat)
    {
        var account = SavingsAccount.Create("someone", SavingsKind.Gold, 0, "bars", null, false, Now);
        account.SetGold(grams, karat, false);
        account.Reprice(5575);
        return account;
    }
}
