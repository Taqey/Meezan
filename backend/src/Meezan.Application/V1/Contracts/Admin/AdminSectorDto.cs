namespace Meezan.Application.V1.Contracts.Admin;

public sealed record AdminSectorDto(int Id, string NameAr, string NameEn, string Icon, bool IsFinancial, int Stocks);
