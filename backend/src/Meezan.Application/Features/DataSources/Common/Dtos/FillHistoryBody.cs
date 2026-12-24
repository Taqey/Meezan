namespace Meezan.Application.Features.DataSources.Common.Dtos;

/// <param name="Overwrite">Also replace the days that differ from the source.</param>
public sealed record FillHistoryBody(IReadOnlyList<string> Codes, bool Overwrite = false);
