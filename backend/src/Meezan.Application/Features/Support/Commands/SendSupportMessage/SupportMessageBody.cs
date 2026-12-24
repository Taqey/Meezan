using Meezan.Domain.Enums.Platform;

namespace Meezan.Application.Features.Support.Commands.SendSupportMessage;

public sealed record SupportMessageBody(
    SupportTopic Topic,
    string Message,
    string? About = null);
