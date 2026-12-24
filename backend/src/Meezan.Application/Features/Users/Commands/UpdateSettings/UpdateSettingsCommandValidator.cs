using FluentValidation;
using Meezan.Application.Common.Text;

namespace Meezan.Application.Features.Users.Commands.UpdateSettings;

public sealed class UpdateSettingsCommandValidator : AbstractValidator<UpdateSettingsCommand>
{
    public UpdateSettingsCommandValidator()
    {
        RuleFor(x => x.Body.Lang).IsInEnum().WithMessage(_ => Messages.InvalidRequest);
        RuleFor(x => x.Body.Theme).IsInEnum().WithMessage(_ => Messages.InvalidRequest);
    }
}
