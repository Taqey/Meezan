using FluentValidation;
using Meezan.Application.Common.Text;
using Meezan.Application.Common.Validation;
using Meezan.Domain.Enums.Money;

namespace Meezan.Application.Features.Income.Commands.UpdateIncomeSources;

public sealed class UpdateIncomeSourcesCommandValidator : AbstractValidator<UpdateIncomeSourcesCommand>
{
    public UpdateIncomeSourcesCommandValidator()
    {
        RuleFor(x => x.Sources).Must(s => s is { Count: > 0 } && s.All(i => Enum.IsDefined(i.Kind)) && s.DistinctBy(i => i.Kind).Count() == s.Count).WithMessage(_ => Messages.IncomeKindsRule);
        RuleForEach(x => x.Sources).ChildRules(source =>
        {
            source.RuleFor(s => s.UsualAmount).IsAmountOrZero();
        });
    }
}
