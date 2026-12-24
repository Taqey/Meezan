using FluentValidation;
using Meezan.Application.Common.Text;

namespace Meezan.Application.Features.Support.Commands.SendSupportMessage;

public sealed class SendSupportMessageCommandValidator : AbstractValidator<SendSupportMessageCommand>
{
    public SendSupportMessageCommandValidator()
    {
        RuleFor(x => x.Body.Topic).IsInEnum().WithMessage(_ => Messages.InvalidRequest);
        RuleFor(x => x.Body.Message).NotEmpty().MaximumLength(2000).WithMessage(_ => Messages.MessageRule);
        RuleFor(x => x.Body.About).MaximumLength(200).WithMessage(_ => Messages.MessageRule);
    }
}
