using FluentValidation;
using Meezan.Application.Common.Admin;
using Meezan.Application.Features.Funds.Common.Validation;

namespace Meezan.Application.Features.Funds.Commands.UpdateManager;

public sealed class UpdateManagerCommandValidator : AbstractValidator<UpdateManagerCommand>
{
    public UpdateManagerCommandValidator()
    {
        RuleFor(x => x.Body.NameAr).IsCategoryName();
        RuleFor(x => x.Body.NameEn).IsCategoryName();
        RuleFor(x => x.Body.Logo).IsOptionalText(300);
    }
}
