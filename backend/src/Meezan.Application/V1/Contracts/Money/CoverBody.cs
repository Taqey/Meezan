namespace Meezan.Application.V1.Contracts.Money;

public sealed record CoverBody(
    CoverSource From,
    decimal Amount,
    long? SourceId = null);
