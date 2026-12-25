namespace Meezan.Infrastructure.DataSources.Catalog;

/// <summary>GoldHistory.json.</summary>
/// <param name="Source">Shown to the user under the chart.</param>
public sealed record GoldHistoryFile(string Source, string Page, DateOnly TakenOn, IReadOnlyList<GoldHistoryDay> Days);
