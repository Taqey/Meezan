namespace Meezan.Application.Common.Interfaces.Persistence.V1;

/// <summary>Adds or replaces days in the price history of one instrument.</summary>
public sealed record PricesRecorded(PriceSeriesKind Kind, string Code, IReadOnlyList<PricePoint> Points) : OutboxEvent;
