using Meezan.Domain.Services.DecisionTools;
using Meezan.Domain.Services.Portfolio;
using Meezan.Domain.Services.Shariah;
using Meezan.Domain.Services.Stocks;
using System.Text.Json;

namespace Meezan.UnitTests.Domain;

public sealed class ToolsCasesTests
{
    private const string File = "tools";

    private static readonly Dictionary<string, Func<JsonElement, object?>> Rules = new()
    {
        ["cashOrInstallment"] = i => CashOrInstallment.Calculate(SharedCases.Read<CashOrInstallmentInput>(i)),
        ["trueLoanRate"] = i => TrueLoanRate.Calculate(SharedCases.Read<TrueLoanRateInput>(i)),
        ["canAfford"] = i => CanAfford.Calculate(SharedCases.Read<CanAffordInput>(i)),
        ["debtPayoff"] = i => DebtPayoff.Calculate(SharedCases.Read<DebtPayoffInput>(i)),
        ["breakCertificate"] = i => BreakCertificate.Calculate(SharedCases.Read<BreakCertificateInput>(i)),
        ["rentOrBuy"] = i => RentOrBuy.Calculate(SharedCases.Read<RentOrBuyInput>(i)),
        ["goalSaving"] = i => GoalSaving.Calculate(SharedCases.Read<GoalSavingInput>(i)),
        ["gameyaOrSave"] = i => GameyaOrSave.Calculate(SharedCases.Read<GameyaOrSaveInput>(i)),
        ["inflationErosion"] = i => InflationErosion.Calculate(SharedCases.Read<InflationErosionInput>(i)),
        ["zakat"] = i => Zakat.Calculate(SharedCases.Read<ZakatInput>(i)),
        ["financialIndependence"] = i => FinancialIndependence.Calculate(SharedCases.Read<FinancialIndependenceInput>(i)),
        ["purification"] = i => Purification.Calculate(SharedCases.Read<PurificationInput>(i)),
        ["rankStocks"] = i => StockRanking.Rank(SharedCases.Read<RankInput>(i).Stocks, SharedCases.Read<RankInput>(i).RiskFree),
        ["optimizePortfolio"] = i => PortfolioOptimizer.Optimize(SharedCases.Read<PortfolioInput>(i)),
    };

    public static TheoryData<string, string> Cases => SharedCases.Names(File);

    [Theory]
    [MemberData(nameof(Cases))]
    public void Matches_the_shared_case(string rule, string name) => SharedCases.Check(File, rule, name, Rules);

    private sealed record RankInput(IReadOnlyList<StockRisk> Stocks, double RiskFree);

    [Fact]
    public void Covers_every_group() => Assert.Equal(SharedCases.Rules(File), Rules.Keys.Order());
}
