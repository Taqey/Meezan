using Meezan.Application.Features.Funds.Common.Dtos;
using Meezan.Domain.Entities.Funds;

namespace Meezan.Application.Features.Funds.Common.Helpers;

public static class FundEdits
{
    /// <summary>What the audit keeps.</summary>
    public static object Snapshot(Fund fund) => new
    {
        fund.DisplayName,
        fund.DisplayNameEn,
        fund.IsShariah,
        fund.IsActive,
        fund.RiskLevel,
        fund.ManagementFeePct,
        fund.MinimumAr,
        fund.MinimumEn,
        fund.TracksIndexId,
        fund.Logo,
    };

    public static void Apply(Fund fund, SaveFundBody body, int? indexId)
    {
        (fund.DisplayName, fund.DisplayNameEn) = (Clean(body.DisplayName), Clean(body.DisplayNameEn));
        (fund.IsShariah, fund.IsActive, fund.RiskLevel, fund.ManagementFeePct) = (body.IsShariah, body.IsActive, (byte?)body.RiskLevel, body.ManagementFeePct);
        (fund.MinimumAr, fund.MinimumEn, fund.TracksIndexId, fund.Logo) = (Clean(body.MinimumAr), Clean(body.MinimumEn), indexId, Clean(body.Logo));
    }

    /// <summary>An empty box in the form means no value, so the official name or the first letter shows again.</summary>
    private static string? Clean(string? text) => string.IsNullOrWhiteSpace(text) ? null : text.Trim();
}
