namespace Meezan.Application.Common.Interfaces.Queries.Profile;

public sealed record UserHoldingDto(
    int Id,
    string UserId,
    string Bucket,
    string AssetName,
    decimal CurrentValueEgp,
    string? Notes,
    DateTime UpdatedAtUtc);
