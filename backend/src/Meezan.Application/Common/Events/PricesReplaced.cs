using Meezan.Application.Common.Models;

namespace Meezan.Application.Common.Events;

/// <summary>The whole price history of one instrument, instead of the one we hold.</summary>
public sealed record PricesReplaced(PriceSeriesKind Kind, string Code, IReadOnlyList<PricePoint> Points) : OutboxEvent;
