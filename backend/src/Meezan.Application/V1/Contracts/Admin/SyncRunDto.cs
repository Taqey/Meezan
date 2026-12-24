namespace Meezan.Application.V1.Contracts.Admin;

public sealed record SyncRunDto(string Source, DateTime StartedAt, DateTime FinishedAt, bool Succeeded, int Updated, int Skipped, IReadOnlyList<string> Notes);
