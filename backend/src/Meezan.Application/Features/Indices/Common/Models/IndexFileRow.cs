namespace Meezan.Application.Features.Indices.Common.Models;

public sealed record IndexFileRow(int Row, string? Ticker, string? NameAr, string? NameEn, string? SectorAr, string? SectorEn, decimal? WeightPct);
