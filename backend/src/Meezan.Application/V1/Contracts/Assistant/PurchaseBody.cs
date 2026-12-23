using Meezan.Domain.Money;

namespace Meezan.Application.V1.Contracts.Assistant;

public sealed record PurchaseBody(
    AssetClass Bucket,
    decimal Amount,
    DateOnly On);
