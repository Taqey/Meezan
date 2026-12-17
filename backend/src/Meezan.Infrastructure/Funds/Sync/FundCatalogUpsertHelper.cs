using Meezan.Application.Common.Interfaces.Repositories.Funds;
using Meezan.Application.Common.Models.Funds;
using Meezan.Domain.Entities;

namespace Meezan.Infrastructure.Funds.Sync;

/// <summary>
/// Maps external SNDUK fund metadata into a tracked <see cref="Fund"/> entity and persists the upsert.
/// </summary>
public sealed class FundCatalogUpsertHelper
{
    public async Task<Fund> UpsertAsync(
        IFundRepository fundRepo,
        SndukFundDto dto,
        CancellationToken cancellationToken = default)
    {
        var existing = await fundRepo.GetBySndukIdAsync(dto.Id, cancellationToken);

        var fund = existing ?? new Fund
        {
            SndukId = dto.Id,
            CreatedAt = DateTime.UtcNow
        };

        fund.PublicId = dto.PublicId;
        fund.Slug = dto.CustomSlug ?? dto.Slug ?? string.Empty;
        if (existing == null || !fund.IsNameManuallyEdited)
        {
            fund.NameAr = dto.Name;
            if (existing == null || string.IsNullOrWhiteSpace(fund.DisplayName))
            {
                fund.DisplayName = dto.Name;
            }
        }
        fund.NameEn = dto.NameEn ?? string.Empty;
        fund.Code = dto.Code;
        fund.Type = FundSyncParsers.ParseFundType(dto.Type);
        fund.TypeNameAr = dto.TypeNameAr ?? string.Empty;
        fund.TypeNameEn = dto.TypeNameEn ?? string.Empty;
        fund.RiskLevel = FundSyncParsers.ParseRiskLevel(dto.RiskLevel);
        fund.IsIslamic = dto.IsIslamic ?? false;
        fund.IsFeatured = dto.IsFeatured ?? false;
        fund.IsActive = dto.IsActive ?? true;
        fund.CurrentPrice = FundSyncParsers.ParseDecimal(dto.CurrentPrice);
        fund.DailyChange = FundSyncParsers.ParseDecimal(dto.DailyChange);
        fund.Return1M = FundSyncParsers.ParseDecimal(dto.Returns?.M1);
        fund.Return3M = FundSyncParsers.ParseDecimal(dto.Returns?.M3);
        fund.Return6M = FundSyncParsers.ParseDecimal(dto.Returns?.M6);
        fund.Return1Y = FundSyncParsers.ParseDecimal(dto.Returns?.Y1);
        fund.Return3Y = FundSyncParsers.ParseDecimal(dto.Returns?.Y3);
        fund.TotalScore = FundSyncParsers.ParseDecimal(dto.TotalScore);
        fund.Aum = FundSyncParsers.ParseDecimal(dto.Aum);
        fund.ManagementFee = FundSyncParsers.ParseDecimal(dto.ManagementFee);
        fund.MinimumInvestment = dto.MinimumInvestment ?? string.Empty;
        fund.Currency = dto.Currency ?? "EGP";
        fund.AssetManagerId = dto.AssetManagerId;
        fund.AssetManagerName = dto.AssetManagerName ?? string.Empty;
        fund.AssetManagerNameEn = dto.AssetManagerNameEn ?? string.Empty;
        fund.AssetManagerCode = dto.AssetManagerCode ?? string.Empty;
        fund.LogoUrl = dto.LogoUrl ?? string.Empty;
        if (existing == null || !fund.IsDescriptionManuallyEdited)
        {
            fund.DescriptionAr = dto.Description ?? string.Empty;
        }
        fund.DescriptionEn = dto.DescriptionEn ?? string.Empty;
        fund.InvestmentStrategy = dto.InvestmentStrategy ?? string.Empty;
        fund.InceptionDate = FundSyncParsers.ParseDateTime(dto.InceptionDate);
        fund.ProspectusUrl = dto.ProspectusUrl ?? string.Empty;
        fund.SndukCreatedAt = FundSyncParsers.ParseDateTime(dto.CreatedAt) ?? DateTime.UtcNow;
        fund.SndukUpdatedAt = FundSyncParsers.ParseDateTime(dto.UpdatedAt) ?? DateTime.UtcNow;
        fund.LastSyncedAt = DateTime.UtcNow;
        fund.UpdatedAt = DateTime.UtcNow;

        if (existing == null)
        {
            await fundRepo.AddAsync(fund, cancellationToken);
        }
        else
        {
            fundRepo.Update(fund);
        }

        await fundRepo.SaveChangesAsync(cancellationToken);
        return fund;
    }
}
