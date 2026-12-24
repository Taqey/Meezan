using Meezan.Domain.Common;
using Meezan.Domain.Enums.Money;
using Meezan.Domain.Services.Commitments;

namespace Meezan.Domain.Services.Savings;

/// <summary>This month's part for the emergency fund: a percentage of what arrived that fits the person and never squeezes the month.</summary>
public static class EmergencyTransfer
{
    private const decimal SafeReserve = 0.36m;
    private const decimal HeavyReserve = 0.43m;

    public static EmergencyTransferResult Calculate(EmergencyTransferInput input)
    {
        // Measured before this month's transfer, so moving the money never changes its own percentage.
        var before = Math.Max(0, input.Saved - input.Moved);
        var (percent, start) = EmergencyRate.Of(input.IncomeKinds, before, input.Target, input.MonthlyNeed);
        if (input.Income <= 0 || percent == 0) return new(0, 0, 0, 0, []);

        var facts = start.ToList();
        var load = input.MonthlyReserve / Math.Max(input.UsualIncome, input.Income + input.CarriedOver);
        if (load > HeavyReserve)
        {
            percent /= 4;
            facts.Add(EmergencyFact.VeryHeavyReserve);
        }
        else if (load > SafeReserve)
        {
            percent /= 2;
            facts.Add(EmergencyFact.HeavyReserve);
        }

        var essentials = input.IsEstimate ? Math.Max(0, input.Income * 0.5m - input.MonthlyReserve) : input.Essentials;
        var ceiling = Rounding.DownTo50(Math.Max(0, input.Income + input.CarriedOver - input.MonthlyReserve - essentials) / 2);
        var wanted = Rounding.To50(input.Income * percent / 100);
        var tight = ceiling < wanted || wanted == 0;
        var part = Math.Min(wanted, ceiling);

        var costly = input.TopDebtRate > DebtRates.High && before >= input.MonthlyNeed;
        if (costly) facts.Add(EmergencyFact.CostlyDebt);
        if (tight) facts.Add(EmergencyFact.Tight);
        var share = costly ? Rounding.To50(part / 2) : part;
        var planned = Rounding.Money(Math.Min(share, input.Target - before));
        var shown = tight || planned < share ? decimal.Round(planned / input.Income * 100, 0, MidpointRounding.AwayFromZero) : costly ? percent / 2 : percent;
        return new(shown, planned, Rounding.Money(Math.Max(0, planned - input.Moved)), Rounding.Money(part - share), facts);
    }
}
