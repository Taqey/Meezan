using Meezan.Application.Common.Models;

namespace Meezan.Application.Common.Events;

/// <summary>Keeps the result of every standard for one stock on one day.</summary>
public sealed record ShariahReportChanged(string Ticker, DateOnly On, IReadOnlyList<ShariahStandardLine> Standards) : OutboxEvent;
