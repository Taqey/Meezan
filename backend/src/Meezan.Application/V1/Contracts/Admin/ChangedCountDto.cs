namespace Meezan.Application.V1.Contracts.Admin;

/// <param name="Unknown">Codes that match nothing; the rest was still changed.</param>
public sealed record ChangedCountDto(int Changed, IReadOnlyList<string> Unknown);
