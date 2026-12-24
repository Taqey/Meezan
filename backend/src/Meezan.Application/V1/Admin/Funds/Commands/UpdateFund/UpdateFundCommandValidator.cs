using FluentValidation;
using Meezan.Application.V1.Admin.Common;
using Meezan.Application.V1.Common.Text;

namespace Meezan.Application.V1.Admin.Funds.Commands.UpdateFund;

public sealed class UpdateFundCommandValidator : AbstractValidator<UpdateFundCommand>
{
    public UpdateFundCommandValidator()
    {
        RuleFor(x => x.Body.DisplayName).IsOptionalText(100);
        RuleFor(x => x.Body.DisplayNameEn).IsOptionalText(100);
        RuleFor(x => x.Body.MinimumAr).IsOptionalText(60);
        RuleFor(x => x.Body.MinimumEn).IsOptionalText(60);
        RuleFor(x => x.Body.Logo).IsOptionalText(300);
        RuleFor(x => x.Body.DescriptionAr).IsOptionalText(4000);
        RuleFor(x => x.Body.DescriptionEn).IsOptionalText(4000);
        RuleFor(x => x.Body.RiskLevel).InclusiveBetween(1, 3).WithMessage(_ => Messages.FundBodyRule);
        RuleFor(x => x.Body.ManagementFeePct).Must(fee => fee is null or > 0 and <= 100).WithMessage(_ => Messages.FundBodyRule);
    }
}
