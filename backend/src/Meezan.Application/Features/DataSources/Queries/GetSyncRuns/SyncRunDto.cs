namespace Meezan.Application.Features.DataSources.Queries.GetSyncRuns;

public sealed record SyncRunDto(
    string Source,
    DateTime StartedAt,
    DateTime FinishedAt,
    bool Succeeded,
    int Updated,
    int Skipped,
    IReadOnlyList<string> Notes,
    long DurationMs = 0);
