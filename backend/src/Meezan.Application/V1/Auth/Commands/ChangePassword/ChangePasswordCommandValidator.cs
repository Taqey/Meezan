using FluentValidation;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Common.Validation;

namespace Meezan.Application.V1.Auth.Commands.ChangePassword;

public sealed class ChangePasswordCommandValidator : AbstractValidator<ChangePasswordCommand>
{
    public ChangePasswordCommandValidator()
    {
        RuleFor(x => x.Current).IsPresent();
        RuleFor(x => x.Next).IsNewPassword().NotEqual(x => x.Current).WithMessage(_ => Messages.PasswordNotNew);
    }
}
