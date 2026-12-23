using FluentValidation;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Common.Validation;
using Meezan.Application.V1.Contracts.Money;

namespace Meezan.Application.V1.Money.Commands.Cover;

public sealed class CoverCommandValidator : AbstractValidator<CoverCommand>
{
    public CoverCommandValidator()
    {
        RuleFor(x => x.Body.From).IsInEnum().WithMessage(_ => Messages.InvalidRequest);
        RuleFor(x => x.Body.Amount).IsAmount();
        RuleFor(x => x.Body.SourceId).NotNull().When(x => x.Body.From != CoverSource.Borrow).WithMessage(_ => Messages.InvalidRequest);
    }
}
