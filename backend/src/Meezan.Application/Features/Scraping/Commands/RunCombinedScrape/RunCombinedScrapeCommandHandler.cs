using MediatR;
using Meezan.Application.Common.Interfaces.Integrations;
using Meezan.Application.Common.Interfaces.Repositories.Scraping;
using Meezan.Application.Common.Interfaces.Repositories.Sectors;
using Meezan.Application.Common.Interfaces.Repositories.Stocks;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Common.Services.Market;
using Meezan.Application.Features.Scraping.Commands.RunCombinedScrape.Helpers;
using Meezan.Application.Features.Scraping.Services;
using Meezan.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace Meezan.Application.Features.Scraping.Commands.RunCombinedScrape;

public class RunCombinedScrapeCommandHandler
    : IRequestHandler<RunCombinedScrapeCommand, ApiResponse<RunCombinedScrapeResult>>
{
    private readonly IStockRepository _stockRepository;
    private readonly IStockScraperClient _scraperClient;
    private readonly IScrapeBatchCommitter _batchCommitter;
    private readonly IScrapeRunLogRepository _runLogRepo;
    private readonly IScrapeProgressTracker _progress;
    private readonly ISectorDailyService _sectorDailyService;
    private readonly ILogger<RunCombinedScrapeCommandHandler> _logger;

    public RunCombinedScrapeCommandHandler(
        IStockRepository stockRepository,
        IStockScraperClient scraperClient,
        IScrapeBatchCommitter batchCommitter,
        IScrapeRunLogRepository runLogRepo,
        IScrapeProgressTracker progress,
        ISectorDailyService sectorDailyService,
        ILogger<RunCombinedScrapeCommandHandler> logger)
    {
        _stockRepository = stockRepository;
        _scraperClient = scraperClient;
        _batchCommitter = batchCommitter;
        _runLogRepo = runLogRepo;
        _progress = progress;
        _sectorDailyService = sectorDailyService;
        _logger = logger;
    }

    public async Task<ApiResponse<RunCombinedScrapeResult>> Handle(
        RunCombinedScrapeCommand request,
        CancellationToken cancellationToken)
    {
        var startedAt = DateTime.UtcNow;
        var jobKey = request.Bucket == ScrapeDataBucket.LiveDaily ? "LiveDaily" : "SlowQuarterly";

        // Overlap guard — check if this job or an overlapping run is in progress
        var activeSnapshot = _progress.GetSnapshot(jobKey);
        if (activeSnapshot.Status is ScrapeRunStatus.Running or ScrapeRunStatus.Committing)
        {
            var busyMsg = $"Another scrape run ('{activeSnapshot.TriggeredBy}') is already in progress " +
                $"({activeSnapshot.ProcessedCount}/{activeSnapshot.TotalStocks} processed). " +
                "Wait for it to finish before starting a new one.";
            _logger.LogWarning("Scrape run '{TriggeredBy}' rejected: {Reason}", request.TriggeredBy, busyMsg);
            return ApiResponse<RunCombinedScrapeResult>.Success(new RunCombinedScrapeResult(
                Success: false,
                TotalStocks: activeSnapshot.TotalStocks,
                Succeeded: activeSnapshot.SucceededCount,
                Failed: activeSnapshot.FailedCount,
                Duration: TimeSpan.Zero,
                ErrorSummary: busyMsg));
        }

        // Record the run start — the row is FINALISED in the finally block below,
        // so it is ALWAYS updated, even if the run crashes midway.
        var log = await _runLogRepo.CreateAsync(new ScrapeRunLog
        {
            TriggeredBy = request.TriggeredBy,
            StartedAt = startedAt
        }, cancellationToken);

        List<Stock> stocks;
        try
        {
            stocks = await _stockRepository.GetAllWithMarketDataAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            // Stock-list load failure — fail fast with a persisted log entry
            // instead of leaving a zero-filled run row behind.
            _logger.LogError(ex, "Scrape run '{TriggeredBy}': failed to load stock list.", request.TriggeredBy);
            _progress.SetFailed($"Failed to load stock list: {ex.Message}");
            var loadFinished = DateTime.UtcNow;
            log.FinishedAt = loadFinished;
            log.TotalStocks = 0;
            log.SucceededStocks = 0;
            log.FailedStocks = 0;
            log.ErrorSummary = $"Failed to load stock list: {ex.Message}";
            await _runLogRepo.UpdateAsync(log, CancellationToken.None);
            return ApiResponse<RunCombinedScrapeResult>.Success(new RunCombinedScrapeResult(false, 0, 0, 0, loadFinished - startedAt, log.ErrorSummary));
        }

        int total = stocks.Count;
        int succeeded = 0;
        int failed = 0;
        var errors = new List<string>();
        string? fatalError = null;
        string? errorSummary = null;

        // Informational only: tickers whose Mubasher page shows a historical date.
        // Stale data is STAGED NORMALLY (it is still the latest known-good data) and
        // NEVER triggers any automatic write, flag change, or deactivation — it only
        // surfaces in the operator review checklist (GET /api/scraping/removal-candidates).
        var staleTickers = new List<string>();

        // Initialise the live progress tracker so polling starts immediately.
        _progress.StartRun(jobKey, request.TriggeredBy, total);

        try
        {
            // ── Phase 1: scrape raw data for all stocks into memory ──────────────
            // No fair-value computation yet — we need ALL stocks' PE/PB values
            // before we can compute sector-peer medians.

            var rawScraped = new List<RawStockScrape>(total);

            foreach (var stock in stocks)
            {
                if (cancellationToken.IsCancellationRequested) break;

                _progress.SetCurrentItem(jobKey, stock.Ticker);

                bool stockSucceeded = false;
                try
                {
                    var raw = await StockRawScrapeExecutor.ScrapeRawAsync(_scraperClient, stock, request.Bucket, cancellationToken);

                    // Check 1: 404 Not Found on Mubasher — nothing to stage.
                    // Count as failed for this run; the stock's existing data is left
                    // EXACTLY as-is (no deactivation, no flag change). It surfaces in
                    // the operator review checklist as NotFoundOnSource.
                    if (raw.IsNotFound)
                    {
                        _logger.LogWarning(
                            "Ticker {Ticker} returned 404 Not Found on Mubasher — leaving existing data untouched.",
                            stock.Ticker);
                        failed++;
                        errors.Add($"{stock.Ticker}: 404 Not Found on Mubasher");
                        continue;
                    }

                    // No usable payload at all (every retry failed) — failed for this
                    // run, no state touched.
                    if (raw.MarketData is null && raw.SupportResistance is null)
                    {
                        _logger.LogWarning(
                            "No data returned for {Ticker} — leaving existing data untouched.",
                            stock.Ticker);
                        failed++;
                        errors.Add($"{stock.Ticker}: no market data returned");
                        continue;
                    }

                    // Check 2: Mubasher last-update shows a historical date.
                    // The data is STAGED NORMALLY (a date-stamped close is still the
                    // latest known-good data) and counts as SUCCEEDED. Recorded here
                    // for the review checklist only — never acted upon automatically.
                    if (raw.IsStale)
                    {
                        staleTickers.Add($"{stock.Ticker} ({raw.MarketData?.SourceLastUpdateText ?? "?"})");
                    }

                    rawScraped.Add(raw);
                    succeeded++;
                    stockSucceeded = true;
                }
                catch (Exception ex)
                {
                    failed++;
                    var msg = $"{stock.Ticker}: {ex.Message}";
                    _logger.LogWarning("Scrape failed for {Ticker}: {Error}", stock.Ticker, ex.Message);
                    if (errors.Count < 20) errors.Add(msg);
                }
                finally
                {
                    _progress.RecordItemCompleted(jobKey, stock.Ticker, stockSucceeded);
                }
            }

            // ── No automatic state changes, ever ─────────────────────────────────
            // Stale / 404 / missing-data stocks are NEVER deactivated, flagged, or
            // otherwise written by the scraper. They only appear in the operator
            // review checklist (GET /api/scraping/removal-candidates) where a human
            // explicitly confirms deactivation or triggers a selective refresh.

            // ── Phase 2: compute sector-peer medians from the full scraped batch ──

            var peerSource = request.Bucket == ScrapeDataBucket.LiveDaily
                ? rawScraped.Where(r => r.MarketData is not null)
                : rawScraped;

            var peerData = peerSource
                .Where(r => r.Stock.SectorId.HasValue)
                .Select(StockScrapeValuationResolver.ToPeerData)
                .ToList();

            var sectorMedians = FairValueCalculator.ComputeSectorMedians(peerData);

            _logger.LogInformation(
                "Sector medians computed for {Count} sectors from {Peers} scraped stocks.",
                sectorMedians.Count, peerData.Count);

            // Log sector-median detail at debug level for verification
            foreach (var (sid, med) in sectorMedians)
            {
                var medPe = StockScrapeValuationResolver.ComputeListMedian(med.PeValues);
                var medPb = StockScrapeValuationResolver.ComputeListMedian(med.PbValues);
                _logger.LogDebug(
                    "Sector {SectorId}: {PeCount} PE peers (median={MedianPE:F2}), " +
                    "{PbCount} PB peers (median={MedianPB:F2})",
                    sid, med.PeValues.Count, medPe, med.PbValues.Count, medPb);
            }

            // ── Phase 3: compute fair values and assemble final snapshots ─────────

            var snapshots = new List<StockScrapedSnapshot>(rawScraped.Count);

            foreach (var raw in rawScraped)
            {
                sectorMedians.TryGetValue(raw.Stock.SectorId ?? -1, out var medians);
                var snapshot = StockScrapeValuationResolver.BuildSnapshot(raw, medians);
                snapshots.Add(snapshot);
            }

            // ── Phase 4: atomic commit ── signal Committing status, then write ────

            _progress.SetCommitting(jobKey);

            if (snapshots.Count > 0)
            {
                try
                {
                    if (request.Bucket == ScrapeDataBucket.LiveDaily)
                    {
                        await _batchCommitter.CommitLiveAsync(snapshots, cancellationToken);
                        try
                        {
                            await _sectorDailyService.RecalculateSectorsAsync(
                                affectedSectorIds: null,
                                reason: request.TriggeredBy,
                                ct: cancellationToken);
                        }
                        catch (Exception secEx)
                        {
                            _logger.LogError(secEx, "Post-scrape sector daily recalculation failed.");
                        }
                    }
                    else
                    {
                        await _batchCommitter.CommitSlowAsync(snapshots, cancellationToken);
                    }
                    _logger.LogInformation(
                        "Batch commit succeeded. {Count} stocks written atomically.", snapshots.Count);
                    _progress.SetCompleted(jobKey);
                }
                catch (Exception ex)
                {
                    // The transaction was rolled back — live tables are unchanged.
                    // Record the failure and fall through to the finally block so the
                    // ScrapeRunLog row is still finalised (Succeeded = 0, Failed = total).
                    _logger.LogError(ex,
                        "Batch commit FAILED — live tables have NOT been modified. " +
                        "Scrape run will be logged as failed.");

                    fatalError = $"Commit failed: {ex.Message}";
                    succeeded = 0;
                    failed = total;
                    _progress.SetFailed(jobKey, ex.Message);
                }
            }
            else
            {
                _progress.SetFailed(jobKey, "No stocks were successfully scraped.");
                _logger.LogWarning("No stocks were successfully scraped — skipping commit. Live tables unchanged.");
            }
        } // ── end outer try ──
        catch (Exception fatalEx)
        {
            // Any unexpected crash (fair-value calc, sector medians, commit plumbing…).
            // The finally block below still persists the ScrapeRunLog row.
            fatalError = fatalEx.Message;
            _logger.LogError(fatalEx,
                "Scrape run '{TriggeredBy}' crashed unexpectedly — persisting partial results.",
                request.TriggeredBy);
            _progress.SetFailed(jobKey, fatalEx.Message);
        }
        finally
        {
            errorSummary = ScrapeSummaryBuilder.BuildErrorSummary(staleTickers, errors, fatalError);

            var finishedAt = DateTime.UtcNow;
            log.FinishedAt = finishedAt;
            log.TotalStocks = total;
            log.SucceededStocks = succeeded;
            log.FailedStocks = failed;
            log.ErrorSummary = errorSummary;
            await _runLogRepo.UpdateAsync(log, CancellationToken.None); // use None so a cancel doesn't skip the log

            _logger.LogInformation(
                "Scrape run complete. Total: {Total}, Succeeded: {Succeeded}, Failed: {Failed}, Duration: {Duration}s",
                total, succeeded, failed, (int)(finishedAt - startedAt).TotalSeconds);
        }

        return ApiResponse<RunCombinedScrapeResult>.Success(new RunCombinedScrapeResult(
            Success: fatalError is null && failed == 0,
            TotalStocks: total,
            Succeeded: succeeded,
            Failed: failed,
            Duration: DateTime.UtcNow - startedAt,
            ErrorSummary: errorSummary
        ));
    }
}
