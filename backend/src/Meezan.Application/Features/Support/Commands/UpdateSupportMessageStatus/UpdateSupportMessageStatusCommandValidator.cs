using FluentValidation;

namespace Meezan.Application.Features.Support.Commands.UpdateSupportMessageStatus;

public sealed class UpdateSupportMessageStatusCommandValidator : AbstractValidator<UpdateSupportMessageStatusCommand>
{
    public UpdateSupportMessageStatusCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.Status)
            .NotEmpty()
            .Must(s => s.Equals("open", StringComparison.OrdinalIgnoreCase)
                || s.Equals("resolved", StringComparison.OrdinalIgnoreCase)
                || s.Equals("closed", StringComparison.OrdinalIgnoreCase))
            .WithMessage("Status must be open, resolved, or closed.");
    }
}
