namespace Meezan.Application.Features.Stocks.Common.Dtos;

/// <summary>Names and place of a stock. A null display name shows the official one.</summary>
public sealed record SaveStockBody(string OfficialNameAr, string? OfficialNameEn, string? DisplayName, string? DisplayNameEn, int? SectorId, string Currency = "EGP", string? Logo = null);
