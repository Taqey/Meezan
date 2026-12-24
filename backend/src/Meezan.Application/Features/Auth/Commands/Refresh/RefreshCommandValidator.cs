using FluentValidation;
using Meezan.Application.Common.Validation;

namespace Meezan.Application.Features.Auth.Commands.Refresh;

public sealed class RefreshCommandValidator : AbstractValidator<RefreshCommand>
{
    public RefreshCommandValidator() => RuleFor(x => x.RefreshToken).IsPresent();
}
