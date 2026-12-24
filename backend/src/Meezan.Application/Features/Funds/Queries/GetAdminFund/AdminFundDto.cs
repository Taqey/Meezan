namespace Meezan.Application.Features.Funds.Queries.GetAdminFund;

public sealed record AdminFundDto(
    string Code, string OfficialNameAr, string? OfficialNameEn, string? DisplayName, string? DisplayNameEn, string ManagerCode, string? Category, bool IsManualCategory,
    bool IsShariah, bool IsActive, string Currency, int? RiskLevel, decimal? ManagementFeePct, string? MinimumAr, string? MinimumEn, DateOnly? InceptionOn, string? TracksIndex, string? Logo,
    decimal? Price, DateOnly? PriceOn, decimal? Return1Y, decimal? Return3Y, decimal? Score, string? DescriptionAr, string? DescriptionEn);
