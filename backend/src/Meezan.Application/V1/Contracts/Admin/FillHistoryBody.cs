namespace Meezan.Application.V1.Contracts.Admin;

/// <param name="Overwrite">Also replace the days that differ from the source.</param>
public sealed record FillHistoryBody(IReadOnlyList<string> Codes, bool Overwrite = false);
