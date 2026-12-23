using Meezan.Domain.App;

namespace Meezan.Application.V1.Contracts.Account;

public sealed record SupportMessageBody(
    SupportTopic Topic,
    string Message,
    string? About = null);
