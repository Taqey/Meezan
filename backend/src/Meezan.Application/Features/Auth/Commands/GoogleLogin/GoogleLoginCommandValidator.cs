using FluentValidation;

namespace Meezan.Application.Features.Auth.Commands.GoogleLogin;

public sealed class GoogleLoginCommandValidator : AbstractValidator<GoogleLoginCommand>
{
    public GoogleLoginCommandValidator() => RuleFor(x => x.Body.IdToken).NotEmpty().MaximumLength(4096);
}
