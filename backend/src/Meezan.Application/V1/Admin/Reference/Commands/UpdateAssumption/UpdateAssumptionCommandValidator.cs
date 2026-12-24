using FluentValidation;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;

namespace Meezan.Application.V1.Admin.Reference.Commands.UpdateAssumption;

public sealed class UpdateAssumptionCommandValidator : AbstractValidator<UpdateAssumptionCommand>
{
    public UpdateAssumptionCommandValidator(TimeProvider time)
    {
        RuleFor(x => x.Body.Value).InclusiveBetween(0, 1000).WithMessage(_ => Messages.RateRule);
        RuleFor(x => x.Body.Source).NotEmpty().WithMessage(_ => Messages.SourceRule).MaximumLength(100).WithMessage(_ => Messages.SourceRule);
        RuleFor(x => x.Body.AsOf).Must(day => day.Year >= 2000 && day <= time.CairoToday()).WithMessage(_ => Messages.SourceRule);
    }
}
