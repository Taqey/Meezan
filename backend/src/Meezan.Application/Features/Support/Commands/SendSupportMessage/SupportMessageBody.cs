using Meezan.Domain.App;

namespace Meezan.Application.Features.Support.Commands.SendSupportMessage;

public sealed record SupportMessageBody(
    SupportTopic Topic,
    string Message,
    string? About = null);
