using Meezan.Application.Features.Funds.Queries.GetAdminFund;

namespace Meezan.Infrastructure.Persistence.Sql.ReadServices.Admin.Funds;

internal sealed class AdminFundDetailRow
{
    public string Code { get; init; } = string.Empty;
    public string OfficialNameAr { get; init; } = string.Empty;
    public string? OfficialNameEn { get; init; }
    public string? DisplayName { get; init; }
    public string? DisplayNameEn { get; init; }
    public string ManagerCode { get; init; } = string.Empty;
    public string? Category { get; init; }
    public bool IsManualCategory { get; init; }
    public bool IsShariah { get; init; }
    public bool IsActive { get; init; }
    public string Currency { get; init; } = string.Empty;
    public int? RiskLevel { get; init; }
    public decimal? ManagementFeePct { get; init; }
    public string? MinimumAr { get; init; }
    public string? MinimumEn { get; init; }
    public DateOnly? InceptionOn { get; init; }
    public string? TracksIndex { get; init; }
    public string? Logo { get; init; }
    public decimal? Price { get; init; }
    public DateOnly? PriceOn { get; init; }
    public decimal? Return1Y { get; init; }
    public decimal? Return3Y { get; init; }
    public decimal? Score { get; init; }

    public AdminFundDto ToDto(string? descriptionAr, string? descriptionEn) => new(
        Code, OfficialNameAr, OfficialNameEn, DisplayName, DisplayNameEn, ManagerCode, Category, IsManualCategory, IsShariah, IsActive, Currency, RiskLevel, ManagementFeePct,
        MinimumAr, MinimumEn, InceptionOn, TracksIndex, Logo, Price, PriceOn, Return1Y, Return3Y, Score, descriptionAr, descriptionEn);
}
