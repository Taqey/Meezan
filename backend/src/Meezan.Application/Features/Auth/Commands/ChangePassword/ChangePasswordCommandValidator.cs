using FluentValidation;
using Meezan.Application.Common.Text;
using Meezan.Application.Common.Validation;

namespace Meezan.Application.Features.Auth.Commands.ChangePassword;

public sealed class ChangePasswordCommandValidator : AbstractValidator<ChangePasswordCommand>
{
    public ChangePasswordCommandValidator()
    {
        RuleFor(x => x.Current).IsPresent();
        RuleFor(x => x.Next).IsNewPassword().NotEqual(x => x.Current).WithMessage(_ => Messages.PasswordNotNew);
    }
}
