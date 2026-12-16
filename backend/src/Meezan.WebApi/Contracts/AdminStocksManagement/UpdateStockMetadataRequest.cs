namespace Meezan.WebApi.Contracts.AdminStocksManagement;

public sealed record UpdateStockMetadataRequest(
    string? Ticker,
    string? NameAr,
    string? NameEn,
    bool? IsActive,
    int? SectorId);
