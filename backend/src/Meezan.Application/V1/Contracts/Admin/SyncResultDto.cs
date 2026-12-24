namespace Meezan.Application.V1.Contracts.Admin;

/// <param name="Skipped">Items the source had nothing usable for.</param>
/// <param name="Notes">What was skipped or needs a look, at most 50.</param>
public sealed record SyncResultDto(int Updated, int Skipped, IReadOnlyList<string> Notes);
