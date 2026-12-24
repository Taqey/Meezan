using FluentValidation;
using Meezan.Application.Common.Validation;

namespace Meezan.Application.Features.Savings.Commands.TransferToSavings;

public sealed class TransferToSavingsCommandValidator : AbstractValidator<TransferToSavingsCommand>
{
    public TransferToSavingsCommandValidator() => RuleFor(x => x.Body.Amount).IsAmount();
}
