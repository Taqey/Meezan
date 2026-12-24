namespace Meezan.Application.Features.Savings.Common.Dtos;

public sealed record CoverBody(
    CoverSource From,
    decimal Amount,
    long? SourceId = null);
