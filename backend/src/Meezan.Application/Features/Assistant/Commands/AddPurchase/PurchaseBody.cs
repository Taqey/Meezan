using Meezan.Domain.Money;

namespace Meezan.Application.Features.Assistant.Commands.AddPurchase;

public sealed record PurchaseBody(
    AssetClass Bucket,
    decimal Amount,
    DateOnly On);
