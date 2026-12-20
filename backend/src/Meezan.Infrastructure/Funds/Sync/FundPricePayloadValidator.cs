using Meezan.Application.Common.Models.Funds;
using Meezan.Domain.Entities;

namespace Meezan.Infrastructure.Funds.Sync;

internal static class FundPricePayloadValidator
{
    public static void EnsureValid(
        IReadOnlyCollection<Fund> allDbFunds,
        Dictionary<long, Fund> dbFundsBySndukId,
        Dictionary<string, Fund> dbFundsByCode,
        IReadOnlyCollection<SndukFundDto> sndukFunds)
    {
        int matchedFoundCount = 0;
        int nullPriceCount = 0;

        foreach (var sf in sndukFunds)
        {
            bool matched = dbFundsBySndukId.ContainsKey(sf.Id) ||
                (!string.IsNullOrWhiteSpace(sf.Code) && dbFundsByCode.ContainsKey(sf.Code.Trim().ToUpperInvariant()));
            if (matched)
                matchedFoundCount++;

            var p = FundSyncParsers.ParseDecimal(sf.CurrentPrice);
            if (!p.HasValue || p.Value <= 0)
                nullPriceCount++;
        }

        if (allDbFunds.Count > 0 && matchedFoundCount < (allDbFunds.Count / 2))
        {
            throw new InvalidOperationException(
                $"Price sync payload broken: found only {matchedFoundCount}/{allDbFunds.Count} funds (<50%). Aborting sync with zero writes.");
        }

        if (sndukFunds.Count > 0 && nullPriceCount > (sndukFunds.Count / 2))
        {
            throw new InvalidOperationException(
                $"Price sync payload broken: {nullPriceCount}/{sndukFunds.Count} funds have null/missing prices (>50%). Aborting sync with zero writes.");
        }
    }
}
