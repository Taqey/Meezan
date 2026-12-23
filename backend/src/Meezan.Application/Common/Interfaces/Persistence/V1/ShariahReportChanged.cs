namespace Meezan.Application.Common.Interfaces.Persistence.V1;

/// <summary>Keeps the result of every standard for one stock on one day.</summary>
public sealed record ShariahReportChanged(string Ticker, DateOnly On, IReadOnlyList<ShariahStandardLine> Standards) : OutboxEvent;
