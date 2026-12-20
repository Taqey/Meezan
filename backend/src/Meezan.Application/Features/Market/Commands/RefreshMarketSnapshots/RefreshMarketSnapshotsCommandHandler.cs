using MediatR;
using Meezan.Application.Common.Interfaces.Integrations;
using Meezan.Application.Common.Interfaces.Repositories.Indices;
using Meezan.Application.Common.Interfaces.Repositories.Market;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Common.Services.Market;
using Meezan.Application.Features.Market.DTOs;
using Meezan.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace Meezan.Application.Features.Market.Commands.RefreshMarketSnapshots;

public class RefreshMarketSnapshotsCommandHandler
    : IRequestHandler<RefreshMarketSnapshotsCommand, ApiResponse<RefreshMarketSnapshotsResultDto>>
{
    /// <summary>Politeness gap between page fetches (robots.txt asks crawl-delay 5).</summary>
    private static readonly TimeSpan PolitenessDelay = TimeSpan.FromSeconds(5);
    private static readonly SemaphoreSlim RunLock = new(1, 1);

    private readonly IIndexRepository _indexRepository;
    private readonly IMarketSnapshotRepository _snapshotRepository;
    private readonly IMubasherMarketSnapshotClient _snapshotClient;
    private readonly IScrapeProgressTracker _progress;
    private readonly Meezan.Application.Common.Interfaces.Repositories.Sectors.ISectorDailyService _sectorDailyService;
    private readonly ILogger<RefreshMarketSnapshotsCommandHandler> _logger;

    public RefreshMarketSnapshotsCommandHandler(
        IIndexRepository indexRepository,
        IMarketSnapshotRepository snapshotRepository,
        IMubasherMarketSnapshotClient snapshotClient,
        IScrapeProgressTracker progress,
        Meezan.Application.Common.Interfaces.Repositories.Sectors.ISectorDailyService sectorDailyService,
        ILogger<RefreshMarketSnapshotsCommandHandler> logger)
    {
        _indexRepository = indexRepository;
        _snapshotRepository = snapshotRepository;
        _snapshotClient = snapshotClient;
        _progress = progress;
        _sectorDailyService = sectorDailyService;
        _logger = logger;
    }

    public async Task<ApiResponse<RefreshMarketSnapshotsResultDto>> Handle(
        RefreshMarketSnapshotsCommand request, CancellationToken cancellationToken)
    {
        if (!await RunLock.WaitAsync(0, cancellationToken))
        {
            _logger.LogWarning("RefreshMarketSnapshotsCommand rejected: another refresh is already running.");
            return ApiResponse<RefreshMarketSnapshotsResultDto>.Conflict("Another market snapshot refresh is already in progress.");
        }

        try
        {
            var started = DateTime.UtcNow;
            var targets = new List<(string Kind, string Code, string MubasherCode, int? SectorId)>();

            // Indices: every DB index code that has a Mubasher slug.
            var indices = await _indexRepository.GetAllSummariesAsync(cancellationToken);
            foreach (var idx in indices)
            {
                var slug = MubasherMarketMap.IndexSlugs.TryGetValue(
                    (idx.Code ?? string.Empty).Trim(), out var s) ? s : null;
                if (slug != null) targets.Add(("Index", idx.Code, slug, null));
            }

            // Sectors: every sector ID present in the map.
            // (Sector rows are resolved by ID at upsert time; unknown IDs skipped.)
            var externalSectorPullEnabled = await _sectorDailyService.IsExternalSectorPullEnabledAsync(cancellationToken);
            if (externalSectorPullEnabled)
            {
                foreach (var (sectorId, slug) in MubasherMarketMap.SectorSlugs)
                {
                    targets.Add(("Sector", sectorId.ToString(), slug, sectorId));
                }
            }
            else
            {
                _logger.LogInformation("EXTERNAL_SECTOR_PULL_ENABLED is false; external sector quotes scrape skipped.");
            }

            _progress.StartRun("MarketSnapshots", request.TriggeredBy, targets.Count);

            var succeeded = 0;
            var failed = 0;
            var first = true;
            foreach (var (kind, code, slug, _) in targets)
            {
                _progress.SetCurrentItem("MarketSnapshots", $"{kind}:{code}");

                if (!first)
                {
                    try { await Task.Delay(PolitenessDelay, cancellationToken); }
                    catch (OperationCanceledException) { break; }
                }
                first = false;

                var itemSuccess = false;
                try
                {
                    // One retry on transient failure; a failed target keeps its last good row.
                    var quote = await _snapshotClient.ScrapeIndexSummaryAsync(slug, cancellationToken)
                        ?? await _snapshotClient.ScrapeIndexSummaryAsync(slug, cancellationToken);
                    if (quote?.Value == null || quote?.ChangePct == null)
                    {
                        failed++;
                        continue;
                    }
                    await _snapshotRepository.UpsertAsync(new MarketIndexSnapshot
                    {
                        Kind = kind,
                        Code = code,
                        MubasherCode = slug,
                        Value = quote.Value,
                        Change = quote.Change,
                        ChangePct = quote.ChangePct,
                        SourceDateText = quote.SourceDateText,
                        Source = "Mubasher",
                        FetchedAt = DateTime.UtcNow
                    }, cancellationToken);
                    succeeded++;
                    itemSuccess = true;
                }
                catch (OperationCanceledException) { throw; }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Market snapshot refresh failed for {Kind}/{Code}", kind, code);
                    failed++;
                }
                finally
                {
                    _progress.RecordItemCompleted("MarketSnapshots", $"{kind}:{code}", itemSuccess);
                }
            }

            if (failed == targets.Count && targets.Count > 0)
            {
                _progress.SetFailed("MarketSnapshots", "All market snapshot requests failed.");
            }
            else
            {
                _progress.SetCompleted("MarketSnapshots");
            }

            return ApiResponse<RefreshMarketSnapshotsResultDto>.Success(new RefreshMarketSnapshotsResultDto(succeeded, failed, targets.Count, DateTime.UtcNow - started));
        }
        catch (Exception ex)
        {
            _progress.SetFailed("MarketSnapshots", ex.Message);
            throw;
        }
        finally
        {
            RunLock.Release();
        }
    }
}
