namespace Meezan.Application.Common.Models;

/// <param name="Previous">The day before the last one that has a price. The first day itself when there is only one.</param>
public sealed record PriceSeriesSpan(DateOnly First, DateOnly Previous, DateOnly Last);
