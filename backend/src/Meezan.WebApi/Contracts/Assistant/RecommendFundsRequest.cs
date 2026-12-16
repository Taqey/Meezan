namespace Meezan.WebApi.Contracts.Assistant;

public sealed record RecommendFundsRequest(List<string> Buckets, bool HalalOnly = true);
