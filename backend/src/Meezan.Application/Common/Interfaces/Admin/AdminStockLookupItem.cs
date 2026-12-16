namespace Meezan.Application.Common.Interfaces.Admin;

public sealed record AdminStockLookupItem(
    string Ticker,
    string? NameAr,
    string? NameEn);
