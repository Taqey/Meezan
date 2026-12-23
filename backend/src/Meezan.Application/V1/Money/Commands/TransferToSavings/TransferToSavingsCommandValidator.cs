using FluentValidation;
using Meezan.Application.V1.Common.Validation;

namespace Meezan.Application.V1.Money.Commands.TransferToSavings;

public sealed class TransferToSavingsCommandValidator : AbstractValidator<TransferToSavingsCommand>
{
    public TransferToSavingsCommandValidator() => RuleFor(x => x.Body.Amount).IsAmount();
}
