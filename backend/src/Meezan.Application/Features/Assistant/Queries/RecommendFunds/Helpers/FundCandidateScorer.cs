using Meezan.Application.Features.Assistant.Models.Candidates;

namespace Meezan.Application.Features.Assistant.Queries.RecommendFunds.Helpers;

public static class FundCandidateScorer
{
    public static List<ScoredCandidate> ScoreAndRank(IReadOnlyList<CandidateRaw> rawList)
    {
        var eligibleStarts = rawList
            .Where(r => r.EarliestDate.HasValue && r.AgeDays >= 45)
            .Select(r => r.EarliestDate!.Value)
            .OrderBy(d => d)
            .ToList();

        DateTime? majorityStart = null;
        if (eligibleStarts.Count > 0)
        {
            var idx75 = Math.Min(eligibleStarts.Count - 1, (int)Math.Floor((eligibleStarts.Count - 1) * 0.75));
            majorityStart = eligibleStarts[idx75];
        }

        var majorityReturns = rawList.ToDictionary(
            r => r.Fund.Id,
            r => majorityStart.HasValue
                ? FundReturnCalculator.ComputeReturnSince(r.History, majorityStart.Value, r.LatestPrice)
                : null);

        var ytdValues = rawList.Where(r => r.YtdReturnPct.HasValue).Select(r => r.YtdReturnPct!.Value).ToList();
        var oneYearValues = rawList.Where(r => r.OneYearReturnPct.HasValue).Select(r => r.OneYearReturnPct!.Value).ToList();
        var threeYearValues = rawList.Where(r => r.ThreeYearReturnPct.HasValue).Select(r => r.ThreeYearReturnPct!.Value).ToList();
        var majorityValues = majorityReturns.Values.Where(v => v.HasValue).Select(v => v!.Value).ToList();
        var use3YForLongTerm = threeYearValues.Count >= 2;

        return rawList.Select(r =>
        {
            var ytdRank = r.YtdReturnPct.HasValue
                ? FundPercentileRanker.ComputePercentileRank(r.YtdReturnPct.Value, ytdValues)
                : 50m;
            var oneYearRank = r.OneYearReturnPct.HasValue
                ? FundPercentileRanker.ComputePercentileRank(r.OneYearReturnPct.Value, oneYearValues)
                : 50m + 0.35m * (ytdRank - 50m);

            decimal longTermRank;
            if (use3YForLongTerm)
            {
                longTermRank = r.ThreeYearReturnPct.HasValue
                    ? FundPercentileRanker.ComputePercentileRank(r.ThreeYearReturnPct.Value, threeYearValues)
                    : 50m + 0.25m * (ytdRank - 50m);
            }
            else if (majorityReturns[r.Fund.Id].HasValue && majorityValues.Count >= 2)
            {
                longTermRank = FundPercentileRanker.ComputePercentileRank(majorityReturns[r.Fund.Id]!.Value, majorityValues);
            }
            else
            {
                longTermRank = oneYearRank;
            }

            var fairScore = 0.40m * ytdRank
                          + 0.30m * oneYearRank
                          + 0.30m * longTermRank
                          + 0.001m * (r.Fund.TotalScore ?? 0m);

            string longTermLabelAr;
            decimal? longTermReturnPct;
            bool isNewFund;

            if (r.ThreeYearReturnPct.HasValue)
            {
                longTermLabelAr = "آخر 3 سنوات";
                longTermReturnPct = r.ThreeYearReturnPct.Value;
                isNewFund = false;
            }
            else if (r.OneYearReturnPct.HasValue)
            {
                longTermLabelAr = "آخر سنة";
                longTermReturnPct = r.OneYearReturnPct.Value;
                isNewFund = false;
            }
            else
            {
                var incYear = r.EarliestDate?.Year;
                longTermLabelAr = incYear.HasValue ? $"منذ التأسيس ({incYear.Value})" : "منذ التأسيس";
                longTermReturnPct = r.SinceInceptionReturnPct;
                isNewFund = r.AgeDays < 365;
            }

            return new ScoredCandidate(
                r,
                majorityReturns[r.Fund.Id],
                fairScore,
                longTermLabelAr,
                longTermReturnPct,
                isNewFund);
        })
        .OrderByDescending(s => s.FairScore)
        .ToList();
    }
}
