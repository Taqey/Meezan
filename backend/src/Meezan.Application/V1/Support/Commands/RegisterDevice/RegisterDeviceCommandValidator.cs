using FluentValidation;
using Meezan.Application.V1.Common.Text;

namespace Meezan.Application.V1.Support.Commands.RegisterDevice;

public sealed class RegisterDeviceCommandValidator : AbstractValidator<RegisterDeviceCommand>
{
    public RegisterDeviceCommandValidator()
    {
        RuleFor(x => x.Body.Token).NotEmpty().MaximumLength(300).WithMessage(_ => Messages.InvalidRequest);
        RuleFor(x => x.Body.Platform).IsInEnum().WithMessage(_ => Messages.InvalidRequest);
    }
}
