using Meezan.Application.Common.Interfaces.Integrations;
using Meezan.Application.Common.Interfaces.Repositories.Funds;
using Meezan.Domain.Entities;

namespace Meezan.Infrastructure.Funds.Sync;

/// <summary>
/// Fetches and upserts quantitative fund analysis scores, metrics, and bilingual explanations.
/// </summary>
public sealed class FundAnalysisSyncer
{
    public async Task SyncAsync(
        Fund fund,
        IFundAnalysisRepository analysisRepo,
        ISndukFundClient sndukClient,
        CancellationToken cancellationToken = default)
    {
        var response = await sndukClient.GetFundAnalysisAsync(fund.SndukId, cancellationToken);
        if (response == null) return;

        var existing = await analysisRepo.GetByFundIdAsync(fund.Id, cancellationToken);
        var analysis = existing ?? new FundAnalysis { FundId = fund.Id, CreatedAt = DateTime.UtcNow };

        var scores = response.Scores;
        var metrics = response.RawMetrics;
        var explanations = response.Explanations;

        analysis.PerformanceScore = FundSyncParsers.NormalizeScore(scores?.Performance);
        analysis.RiskScore = FundSyncParsers.NormalizeScore(scores?.Risk);
        analysis.CostScore = FundSyncParsers.NormalizeScore(scores?.Cost);
        analysis.StabilityScore = FundSyncParsers.NormalizeScore(scores?.Stability);
        analysis.DiversificationScore = FundSyncParsers.NormalizeScore(scores?.Diversification);
        analysis.TotalScore = FundSyncParsers.NormalizeScore(scores?.Total);

        analysis.Cagr = metrics?.Cagr;
        analysis.Alpha = metrics?.Alpha;
        analysis.Volatility = metrics?.Volatility;
        analysis.Consistency = metrics?.Consistency;
        analysis.MaxDrawdown = metrics?.MaxDrawdown;
        analysis.SharpeRatio = metrics?.SharpeRatio;

        analysis.WeightsJson = response.Weights?.GetRawText() ?? string.Empty;

        analysis.PerformanceExplanationAr = string.Join(" ", explanations?.Performance?.Ar ?? []);
        analysis.PerformanceExplanationEn = string.Join(" ", explanations?.Performance?.En ?? []);
        analysis.RiskExplanationAr = string.Join(" ", explanations?.Risk?.Ar ?? []);
        analysis.RiskExplanationEn = string.Join(" ", explanations?.Risk?.En ?? []);
        analysis.CostExplanationAr = string.Join(" ", explanations?.Cost?.Ar ?? []);
        analysis.CostExplanationEn = string.Join(" ", explanations?.Cost?.En ?? []);
        analysis.StabilityExplanationAr = string.Join(" ", explanations?.Stability?.Ar ?? []);
        analysis.StabilityExplanationEn = string.Join(" ", explanations?.Stability?.En ?? []);
        analysis.DiversificationExplanationAr = string.Join(" ", explanations?.Diversification?.Ar ?? []);
        analysis.DiversificationExplanationEn = string.Join(" ", explanations?.Diversification?.En ?? []);

        analysis.CalculatedAt = DateTime.TryParse(response.CalculatedAt, out var calcAt)
            ? calcAt
            : DateTime.UtcNow;
        analysis.UpdatedAt = DateTime.UtcNow;

        if (existing == null)
            await analysisRepo.AddAsync(analysis, cancellationToken);
        else
            analysisRepo.Update(analysis);
    }
}
