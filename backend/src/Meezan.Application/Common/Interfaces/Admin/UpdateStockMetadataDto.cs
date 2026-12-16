using Meezan.Application.Common.Results;

namespace Meezan.Application.Common.Interfaces.Admin;

public sealed record UpdateStockMetadataDto(
    string? Ticker,
    string? NameAr,
    string? NameEn,
    bool? IsActive,
    int? SectorId);
