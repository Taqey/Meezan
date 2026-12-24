using FluentValidation;
using Meezan.Application.Common.Text;
using Meezan.Application.Common.Validation;
using Meezan.Application.Features.Commitments.Common.Validation;
using Meezan.Application.Features.Savings.Common.Dtos;
using Meezan.Domain.Enums.Money;

namespace Meezan.Application.Features.Savings.Commands.Cover;

public sealed class CoverCommandValidator : AbstractValidator<CoverCommand>
{
    public CoverCommandValidator()
    {
        RuleFor(x => x.Body.From).IsInEnum().WithMessage(_ => Messages.InvalidRequest);
        RuleFor(x => x.Body.Amount).IsAmount();
        RuleFor(x => x.Body.SourceId).NotNull().When(x => x.Body.From is CoverSource.Savings or CoverSource.Reserve).WithMessage(_ => Messages.InvalidRequest);
        RuleFor(x => x.Body.Debt!).SetValidator(new CommitmentBodyValidator()).When(x => x.Body is { From: CoverSource.Borrow, Debt: not null });
        RuleFor(x => x.Body.Debt).Must(debt => debt?.Type is not CommitmentType.Gameya).WithMessage(_ => Messages.CommitmentTermsRule);
    }
}
