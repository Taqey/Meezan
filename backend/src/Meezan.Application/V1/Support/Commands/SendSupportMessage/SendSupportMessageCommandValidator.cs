using FluentValidation;
using Meezan.Application.V1.Common.Text;

namespace Meezan.Application.V1.Support.Commands.SendSupportMessage;

public sealed class SendSupportMessageCommandValidator : AbstractValidator<SendSupportMessageCommand>
{
    public SendSupportMessageCommandValidator()
    {
        RuleFor(x => x.Body.Topic).IsInEnum().WithMessage(_ => Messages.InvalidRequest);
        RuleFor(x => x.Body.Message).NotEmpty().MaximumLength(2000).WithMessage(_ => Messages.MessageRule);
        RuleFor(x => x.Body.About).MaximumLength(200).WithMessage(_ => Messages.MessageRule);
    }
}
