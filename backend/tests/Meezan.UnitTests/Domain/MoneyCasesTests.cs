using Meezan.Domain.Services.Budget;
using Meezan.Domain.Services.Commitments;
using Meezan.Domain.Services.Expenses;
using Meezan.Domain.Services.Income;
using Meezan.Domain.Services.Savings;
using System.Text.Json;

namespace Meezan.UnitTests.Domain;

public sealed class MoneyCasesTests
{
    private const string File = "money";

    private static readonly Dictionary<string, Func<JsonElement, object?>> Rules = new()
    {
        ["resolvePeriod"] = i => MoneyPeriod.Resolve(SharedCases.Read<PeriodInput>(i)),
        ["periodIncome"] = i => PeriodIncome.Calculate(SharedCases.Read<PeriodIncomeInput>(i)),
        ["commitmentReserve"] = i => CommitmentReserve.Calculate(SharedCases.Read<CommitmentState>(i), Today(i)),
        ["gameyaStatus"] = i => GameyaStatus.Calculate(SharedCases.Read<GameyaStatusInput>(i)),
        ["effectiveYearlyRate"] = i => InterestRate.EffectiveYearly(SharedCases.Read<InstalmentRateInput>(i)),
        ["earlyPaymentSaving"] = i => EarlyPayment.Saving(SharedCases.Read<EarlyPaymentInput>(i)),
        ["amountOwed"] = i => AmountOwed.Calculate(SharedCases.Read<CommitmentState>(i), Today(i), i.TryGetProperty("withinMonths", out var m) ? m.GetInt32() : null),
        ["moneyInHand"] = i => MoneyInHand.Calculate(SharedCases.Read<MoneyInHandInput>(i)),
        ["threeLimits"] = i => ThreeLimits.Calculate(SharedCases.Read<ThreeLimitsInput>(i)),
        ["limitWarning"] = i => LimitWarning.Check(SharedCases.Read<ThreeLimitsInput>(i.GetProperty("before")), SharedCases.Read<ThreeLimitsInput>(i.GetProperty("after"))),
        ["usualMonth"] = i => UsualMonth.Calculate(SharedCases.Read<UsualMonthInput>(i)),
        ["emergencyFund"] = i => EmergencyFund.Calculate(SharedCases.Read<EmergencyFundInput>(i)),
        ["emergencyTransfer"] = i => EmergencyTransfer.Calculate(SharedCases.Read<EmergencyTransferInput>(i)),
        ["divideMoney"] = i => DivideMoney.Calculate(SharedCases.Read<DivideMoneyInput>(i)),
        ["savedForEmergency"] = i => EmergencyFund.Saved(SharedCases.Read<List<SavedAmount>>(i)),
        ["nextStep"] = i => NextStep.Choose(SharedCases.Read<NextStepInput>(i)),
        ["usualEssentials"] = i => UsualEssentials.Calculate(SharedCases.Read<UsualEssentialsInput>(i)),
        ["statsAverage"] = i => StatsAverage.Calculate(SharedCases.Read<List<PeriodTotal>>(i)),
    };

    public static TheoryData<string, string> Cases => SharedCases.Names(File);

    [Theory]
    [MemberData(nameof(Cases))]
    public void Matches_the_shared_case(string rule, string name) => SharedCases.Check(File, rule, name, Rules);

    [Fact]
    public void Covers_every_group() => Assert.Equal(SharedCases.Rules(File), Rules.Keys.Order());

    private static DateOnly Today(JsonElement input) => SharedCases.Read<DateOnly>(input.GetProperty("today"));
}
