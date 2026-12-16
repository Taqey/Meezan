namespace Meezan.WebApi.Contracts.Me;

public sealed record HoldingRequest(string Bucket, string AssetName, decimal CurrentValueEgp, string? Notes);
