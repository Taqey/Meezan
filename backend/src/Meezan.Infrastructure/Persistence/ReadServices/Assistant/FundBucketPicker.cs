using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Interfaces.Repositories.Funds;
using Meezan.Application.Features.Assistant.Enums;
using Meezan.Application.Features.Assistant.Models.Buckets;
using Meezan.Application.Features.Assistant.Models.Candidates;
using Meezan.Application.Features.Assistant.Models.Shariah;
using Meezan.Application.Features.Assistant.Queries.RecommendFunds.Helpers;
using Meezan.Application.Features.Funds.Listing.Dtos;

namespace Meezan.Infrastructure.Persistence.ReadServices.Assistant;

public static class FundBucketPicker
{
    public static async Task<BucketPickResult> PickForBucketAsync(
        string bucket,
        IReadOnlyList<FundListItemDto> allFunds,
        bool halalOnly,
        IReadOnlySet<int> usedIds,
        IFundPriceHistoryRepository historyRepo,
        IMarketCacheService cache,
        CancellationToken ct)
    {
        var selection = FundBucketCandidateFilter.SelectCandidates(bucket, allFunds, halalOnly);

        var shortlist = selection.Candidates
            .OrderByDescending(f => (f.TotalScore ?? 0m) * 10m + (f.Return1Y ?? -999m))
            .Take(15)
            .ToList();

        var rawList = new List<CandidateRaw>(shortlist.Count);
        foreach (var fund in shortlist)
        {
            var hist = await FundHistoryCacheLoader.GetCachedHistoryAsync(historyRepo, cache, fund.Id, ct);
            DateTime? earliest = hist.Count > 0 ? hist[0].Date.Date : null;
            DateTime? latest = hist.Count > 0 ? hist[^1].Date.Date : null;
            decimal? latestPrice = hist.Count > 0 ? hist[^1].Price : fund.CurrentPrice;
            var ageDays = earliest.HasValue && latest.HasValue
                ? Math.Max(0, (int)(latest.Value - earliest.Value).TotalDays)
                : 0;

            var ytd = FundReturnCalculator.ComputeYtdReturn(hist, latest, latestPrice);
            decimal? oneYear = fund.Return1Y.HasValue ? Math.Round(fund.Return1Y.Value, 1) : null;
            decimal? threeYear = fund.Return3Y.HasValue ? Math.Round(fund.Return3Y.Value, 1) : null;
            var sinceInc = FundReturnCalculator.ComputeReturnSince(hist, earliest ?? DateTime.UtcNow.Date, latestPrice);

            rawList.Add(new CandidateRaw(fund, hist, earliest, latest, latestPrice, ytd, oneYear, threeYear, sinceInc, ageDays));
        }

        var scored = FundCandidateScorer.ScoreAndRank(rawList);

        var primary = scored.FirstOrDefault(s => !usedIds.Contains(s.Raw.Fund.Id)) ?? scored.FirstOrDefault();
        var alternatives = primary is null
            ? new List<ScoredCandidate>()
            : scored
                .Where(s => s.Raw.Fund.Id != primary.Raw.Fund.Id)
                .OrderBy(s => usedIds.Contains(s.Raw.Fund.Id) ? 1 : 0)
                .ThenByDescending(s => s.FairScore)
                .Take(5)
                .ToList();

        string? shariahReviewNote = null;
        if (FundRecommendationBucketParser.Parse(bucket) == FundRecommendationBucket.Satellite
            && halalOnly
            && primary is not null
            && !primary.Raw.Fund.IsIslamic)
        {
            shariahReviewNote = FundShariahReviewNotes.SectorShariahReviewNote;
        }

        return new BucketPickResult(primary, alternatives, selection.ReasonAr, shariahReviewNote);
    }
}
