using FluentValidation;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;

namespace Meezan.Application.V1.Admin.Reference.Commands.UpdateGold;

public sealed class UpdateGoldCommandValidator : AbstractValidator<UpdateGoldCommand>
{
    public UpdateGoldCommandValidator(TimeProvider time)
    {
        RuleFor(x => x.Karat).Must(karat => karat is 21 or 24).WithMessage(_ => Messages.InvalidRequest);
        RuleFor(x => x.Body.PricePerGram).InclusiveBetween(100, 1_000_000).WithMessage(_ => Messages.InvalidRequest);
        RuleFor(x => x.Body.Source).NotEmpty().WithMessage(_ => Messages.SourceRule).MaximumLength(100).WithMessage(_ => Messages.SourceRule);
        RuleFor(x => x.Body.PricedOn).Must(day => day.Year >= 2000 && day <= time.CairoToday()).WithMessage(_ => Messages.SourceRule);
    }
}
