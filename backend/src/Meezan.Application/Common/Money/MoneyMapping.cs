using Meezan.Application.Common.Models;
using Meezan.Application.Features.Income.Common.Dtos;
using Meezan.Domain.Services.Budget;
using Meezan.Domain.Services.Income;
using Meezan.Domain.Services.MoneyFacts;

namespace Meezan.Application.Common.Money;

public static class MoneyMapping
{
    public static PeriodDto ToDto(this ResolvedPeriod period) =>
        new(period.Start, period.StartedBy, period.IsFirst, period.PaydayWindow, period.ExpectedEnd, period.DaysLeft);

    public static ThreeLimitsDto ToDto(this ThreeLimitsResult limits) =>
        new(limits.Income, limits.EssentialsSpent, limits.ExtrasSpent, limits.ExtrasLimit, limits.SavingsExpected, limits.SavingsTarget);

    public static NextStepDto ToDto(this NextStepResult step) =>
        new(step.Code, step.Amount, step.Name, (decimal?)step.Rate, step.On, step.SavingsExpected, step.SavingsTarget);

    public static MoneySetupDto ToSetupDto(this MoneyPicture picture)
    {
        var salary = picture.Facts.Income.FirstOrDefault(i => i.FromDay is not null);
        return new(
            picture.UsualIncome, picture.Essentials.Amount, picture.Usual.ExtrasLimit, picture.Pending,
            salary is { FromDay: { } from, ToDay: { } to } ? new PaydayDto(from, to) : null,
            picture.Essentials.IsEstimate ? true : null);
    }
}
