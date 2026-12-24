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
            source.RuleFor(s => s).Must(s => s.FromDay is null == s.ToDay is null && (s.FromDay is null || s.Kind == IncomeKind.Salary)).WithMessage(_ => Messages.InvalidRequest);
            source.RuleFor(s => s.FromDay!.Value).IsDayOfMonth().When(s => s.FromDay is not null);
            source.RuleFor(s => s.ToDay!.Value).IsDayOfMonth().When(s => s.ToDay is not null);
        });
    }
}
