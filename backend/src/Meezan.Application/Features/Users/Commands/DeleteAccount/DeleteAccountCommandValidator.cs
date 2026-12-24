using FluentValidation;
using Meezan.Application.Common.Validation;

namespace Meezan.Application.Features.Users.Commands.DeleteAccount;

public sealed class DeleteAccountCommandValidator : AbstractValidator<DeleteAccountCommand>
{
    public DeleteAccountCommandValidator() => RuleFor(x => x.Password).IsPresent();
}
