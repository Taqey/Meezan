using Meezan.Domain.Common;
using Meezan.Domain.Enums.Money;
using Meezan.Domain.Services.Commitments;

namespace Meezan.Domain.Services.Savings;

/// <summary>This month's part for the emergency fund: a percentage of what arrived that fits the person and never squeezes the month.</summary>
public static class EmergencyTransfer
{
    private const decimal SafeReserve = 0.36m;
    private const decimal HeavyReserve = 0.43m;
    private const decimal Half = 0.5m;

    public static EmergencyTransferResult Calculate(EmergencyTransferInput input)
    {
        // Measured as the month began, so moving or using the money never changes its own percentage.
        var before = Math.Max(0, input.Saved - input.Moved + input.Taken);
        var (percent, start) = EmergencyRate.Of(input.IncomeKinds, before, input.Target, input.MonthlyNeed);
        if (input.Income <= 0 || percent == 0) return new(0, 0, 0, 0, []);

        var facts = start.ToList();
        var load = input.MonthlyReserve / Math.Max(input.UsualIncome, input.Income + input.CarriedOver);
        if (load > Half) return new(0, 0, 0, 0, [.. facts, EmergencyFact.OverHalfReserve]);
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

        // Irregular income that arrived in part: the commitments come first and the fund waits for the rest.
        var waits = ceiling == 0 && input.IncomeKinds.Count > 0 && !input.IncomeKinds.Contains(IncomeKind.Salary) && input.Income + input.CarriedOver < input.UsualIncome;
        if (tight) facts.Add(waits ? EmergencyFact.WaitsForMore : EmergencyFact.Tight);
        if (input.Taken > 0) facts.Add(EmergencyFact.Taken);
        var share = costly ? Rounding.To50(part / 2) : part;
        var planned = Rounding.Money(Math.Min(share, input.Target - before));
        var shown = tight || planned < share ? decimal.Round(planned / input.Income * 100, 0, MidpointRounding.AwayFromZero) : costly ? percent / 2 : percent;

        // Used in a tight month: nobody is asked to put it back the same month.
        var due = input.Taken > 0 ? 0 : Rounding.Money(Math.Max(0, planned - input.Moved));
        return new(shown, planned, due, Rounding.Money(part - share), facts);
    }
}
