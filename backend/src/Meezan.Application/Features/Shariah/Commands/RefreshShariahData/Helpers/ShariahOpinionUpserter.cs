using Meezan.Application.Common.Interfaces.Repositories.Shariah;
using Meezan.Application.Common.Models.Stocks;
using Meezan.Application.Common.Services.Shariah;
using Meezan.Domain.Entities;
using Meezan.Domain.Enums;

namespace Meezan.Application.Features.Shariah.Commands.RefreshShariahData.Helpers;

public static class ShariahOpinionUpserter
{
    public static Dictionary<ShariahSourceKey, (string? Status, decimal? Percentage)> SnapshotNonHalalVotes(
        IEnumerable<ShariahSourceOpinion> opinions)
    {
        return opinions
            .Where(o => o.SourceKey != ShariahSourceKey.HalalBourse)
            .ToDictionary(
                o => o.SourceKey,
                o => (ShariahVerdictService.SanitizeOpinionStatus(o.Status), o.Percentage));
    }

    public static async Task UpdateOrAddOpinionAsync(
        IShariahSourceOpinionRepository opinionRepository,
        Dictionary<ShariahSourceKey, ShariahSourceOpinion> existingDict,
        int stockId,
        ShariahSourceKey key,
        ExternalSourceOpinionDto? dto,
        DateTime fetchedAt,
        CancellationToken cancellationToken)
    {
        if (dto == null) return;

        if (existingDict.TryGetValue(key, out var existing))
        {
            existing.Status = ShariahVerdictService.SanitizeOpinionStatus(dto.Status);
            existing.Percentage = dto.Percentage;
            existing.Note = dto.Note;
            existing.PdfUrl = ShariahPdfUrlNormalizer.Normalize(dto.PdfUrl);
            existing.SourceLastUpdated = dto.LastUpdated;
            existing.FetchedAt = fetchedAt;
            if (!string.IsNullOrEmpty(dto.ExtraDataJson))
            {
                existing.ExtraData = dto.ExtraDataJson;
            }
            opinionRepository.Update(existing);
        }
        else
        {
            var opinion = new ShariahSourceOpinion
            {
                StockId = stockId,
                SourceKey = key,
                Status = ShariahVerdictService.SanitizeOpinionStatus(dto.Status),
                Percentage = dto.Percentage,
                Note = dto.Note,
                PdfUrl = ShariahPdfUrlNormalizer.Normalize(dto.PdfUrl),
                SourceLastUpdated = dto.LastUpdated,
                FetchedAt = fetchedAt,
                ExtraData = dto.ExtraDataJson
            };
            await opinionRepository.AddAsync(opinion, cancellationToken);
            existingDict[key] = opinion;
        }
    }
}
