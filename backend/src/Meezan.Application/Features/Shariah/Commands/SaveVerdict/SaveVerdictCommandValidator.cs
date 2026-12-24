using FluentValidation;
using Meezan.Application.Common.Admin;
using Meezan.Application.Common.Admin.Text;

namespace Meezan.Application.Features.Shariah.Commands.SaveVerdict;

public sealed class SaveVerdictCommandValidator : AbstractValidator<SaveVerdictCommand>
{
    public SaveVerdictCommandValidator()
    {
        RuleFor(x => x.Body.ActivityAr).IsOptionalText(200);
        RuleFor(x => x.Body.ActivityEn).IsOptionalText(200);
        RuleFor(x => x.Body.ProhibitedIncomePct).IsPercentOrNull();
        RuleFor(x => x.Body.InterestDebtPct).IsPercentOrNull();
        RuleFor(x => x.Body.MusaffaRatePct).IsPercentOrNull();
        RuleFor(x => x.Body.SpRatePct).IsPercentOrNull();
        RuleFor(x => x.Body.FaisalRatePct).IsPercentOrNull();
        RuleFor(x => x.Body.AaoifiIncomePerShare).Must(x => x is null or >= 0 and < 1_000_000).WithMessage(_ => AdminMessages.NumberRule);
    }
}
