namespace Meezan.Application.Features.Indices.Common.Dtos;

/// <param name="Skipped">Rows that could not be matched, at most 50.</param>
public sealed record IndexImportDto(int Members, int Added, int Removed, IReadOnlyList<string> NewStocks, decimal? WeightsTotal, IReadOnlyList<string> Skipped);
