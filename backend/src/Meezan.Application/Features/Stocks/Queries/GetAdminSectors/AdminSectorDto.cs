namespace Meezan.Application.Features.Stocks.Queries.GetAdminSectors;

public sealed record AdminSectorDto(int Id, string NameAr, string NameEn, string Icon, bool IsFinancial, int Stocks);
