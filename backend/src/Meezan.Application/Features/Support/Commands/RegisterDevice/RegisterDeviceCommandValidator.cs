using FluentValidation;
using Meezan.Application.Common.Text;

namespace Meezan.Application.Features.Support.Commands.RegisterDevice;

public sealed class RegisterDeviceCommandValidator : AbstractValidator<RegisterDeviceCommand>
{
    public RegisterDeviceCommandValidator()
    {
        RuleFor(x => x.Body.Token).NotEmpty().MaximumLength(300).WithMessage(_ => Messages.InvalidRequest);
        RuleFor(x => x.Body.Platform).IsInEnum().WithMessage(_ => Messages.InvalidRequest);
    }
}
