using FluentValidation;
using Meezan.Application.Common.Text;
using Meezan.Application.Common.Validation;
using Meezan.Application.Features.Savings.Common.Dtos;

namespace Meezan.Application.Features.Savings.Commands.Cover;

public sealed class CoverCommandValidator : AbstractValidator<CoverCommand>
{
    public CoverCommandValidator()
    {
        RuleFor(x => x.Body.From).IsInEnum().WithMessage(_ => Messages.InvalidRequest);
        RuleFor(x => x.Body.Amount).IsAmount();
        RuleFor(x => x.Body.SourceId).NotNull().When(x => x.Body.From != CoverSource.Borrow).WithMessage(_ => Messages.InvalidRequest);
    }
}
