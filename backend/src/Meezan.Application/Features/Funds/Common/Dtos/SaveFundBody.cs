namespace Meezan.Application.Features.Funds.Common.Dtos;

/// <summary>The fields the admin owns. Prices, returns and scores come from the source.</summary>
public sealed record SaveFundBody(
    bool IsShariah, bool IsActive, string? DisplayName = null, string? DisplayNameEn = null, int? RiskLevel = null, decimal? ManagementFeePct = null,
    string? MinimumAr = null, string? MinimumEn = null, string? TracksIndex = null, string? Logo = null, string? DescriptionAr = null, string? DescriptionEn = null);
