using Meezan.Application.Common.Interfaces.Integrations;
using Meezan.Application.Common.Interfaces.Repositories.Funds;
using Meezan.Domain.Entities;

namespace Meezan.Infrastructure.Funds.Sync;

internal static class FundSimilarSyncer
{
    public static async Task SyncAsync(
        Fund fund,
        IFundSimilarRepository similarRepo,
        IFundRepository fundRepo,
        ISndukFundClient sndukClient,
        CancellationToken cancellationToken)
    {
        var response = await sndukClient.GetFundCompetingAsync(fund.SndukId, cancellationToken);
        if (response == null) return;

        var competingFunds = response.Funds ?? [];
        similarRepo.ClearByFundId(fund.Id);

        var similars = new List<FundSimilar>();
        foreach (var competing in competingFunds)
        {
            var similarFund = await fundRepo.GetBySndukIdAsync(competing.Id, cancellationToken);
            if (similarFund != null)
            {
                similars.Add(new FundSimilar
                {
                    FundId = fund.Id,
                    SimilarFundId = similarFund.Id,
                    CreatedAt = DateTime.UtcNow
                });
            }
        }

        if (similars.Count > 0)
            await similarRepo.AddRangeAsync(similars, cancellationToken);
    }
}
