using Meezan.Application.Common.Models;

namespace Meezan.Application.Common.Events;

/// <summary>Adds what happened to shares, or corrects it. Past events are never deleted.</summary>
/// <param name="Checked">Shares the source was asked about: a coming dividend of theirs that is not here any more was moved or cancelled.</param>
public sealed record StockEventsRecorded(IReadOnlyList<StockEvent> Events, IReadOnlyList<string> Checked, DateTime SeenAt) : OutboxEvent;
