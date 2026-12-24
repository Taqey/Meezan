using Meezan.Application.Features.DataSources.Common.Helpers;

namespace Meezan.UnitTests.Application;

public sealed class FundClassifierTests
{
    [Theory]
    [InlineData("صندوق مؤشر EGX30", "EGX30")]
    [InlineData("EGX 33 Sharia Fund", "EGX33")]
    [InlineData("صندوق مؤشر EGX70", "EGX70")]
    [InlineData("EGX100 Tracker", "EGX100")]
    [InlineData("صندوق EGX35 للأسهم", "EGX35-LV")]
    public void An_index_in_the_name_means_a_passive_fund(string name, string index) => Assert.Equal(new FundClass("equity", "equity-passive", index), Of(name));

    [Theory]
    [InlineData("صندوق الاستثمار المالي", "sector-financial")]
    [InlineData("Mid Bank Fund", "sector-financial")]
    [InlineData("صندوق العقارات المصري", "sector-real-estate")]
    [InlineData("Real Estate Growth Fund", "sector-real-estate")]
    [InlineData("صندوق السلع الاستهلاكية", "sector-consumer")]
    [InlineData("Consumer Staples Fund", "sector-consumer")]
    [InlineData("الصندوق الصناعي", "sector-industrial")]
    [InlineData("Industrial Development Fund", "sector-industrial")]
    [InlineData("صندوق التكنولوجيا", "sector-technology")]
    [InlineData("Tech Innovation Fund", "sector-technology")]
    [InlineData("صندوق الاكتتابات الأولية", "sector-ipo")]
    [InlineData("IPO Opportunities Fund", "sector-ipo")]
    public void A_sector_in_the_name_is_enough(string name, string category) => Assert.Equal(new FundClass("equity", category), Of(name));

    [Theory]
    [InlineData("صندوق النمو", null)]
    [InlineData("Blue Chip Fund", null)]
    [InlineData("Quantitative Techniques Fund", null)]
    [InlineData("صندوق EGX30 و EGX70 معاً", null)]
    [InlineData("EGX30 Financial Fund", null)]
    [InlineData("صندوق مؤشر EGX30", "يستثمر في شركات مؤشر EGX70")]
    public void No_sign_or_two_different_ones_need_a_person(string name, string? description) => Assert.Equal(new FundClass("equity", "equity"), Of(name, description: description));

    [Theory]
    [InlineData("money_market", "EGP", "money-market")]
    [InlineData("fixed_income", "EGP", "fixed-income-egp")]
    [InlineData("fixed_income", "EUR", "fixed-income-eur")]
    [InlineData("fixed_income_usd", "USD", "fixed-income-usd")]
    [InlineData("balanced", "EGP", "balanced")]
    [InlineData("gold", "EGP", "gold")]
    [InlineData("commodities", "EGP", "silver")]
    [InlineData("capital_preservation", "EGP", "capital-preservation")]
    [InlineData("index", "EGP", "equity")]
    public void The_kind_decides_the_top_and_only_equity_reads_the_name(string kind, string currency, string category) =>
        Assert.Equal((category, category == "equity" ? "equity-passive" : category), (FundClassifier.Classify(kind, currency, "صندوق EGX30", null, null)!.Top, FundClassifier.Classify(kind, currency, "صندوق EGX30", null, null)!.Category));

    [Theory]
    [InlineData(null)]
    [InlineData("something new")]
    public void An_unknown_kind_gives_no_category(string? kind) => Assert.Null(FundClassifier.Classify(kind, "EGP", "صندوق EGX30", null, null));

    private static FundClass? Of(string name, string? description = null) => FundClassifier.Classify("equity", "EGP", name, null, description);
}
