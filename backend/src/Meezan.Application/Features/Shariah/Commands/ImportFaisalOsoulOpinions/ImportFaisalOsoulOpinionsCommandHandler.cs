using MediatR;
using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Interfaces.Repositories.Shariah;
using Meezan.Application.Common.Interfaces.Repositories.Stocks;
using Meezan.Application.Common.Interfaces.Storage;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.Shariah.Commands.ImportFaisalOsoulOpinions.Helpers;
using Meezan.Domain.Entities;
using Meezan.Domain.Enums;
using System.Text.Json;

namespace Meezan.Application.Features.Shariah.Commands.ImportFaisalOsoulOpinions;

public class ImportFaisalOsoulOpinionsCommandHandler
    : IRequestHandler<ImportFaisalOsoulOpinionsCommand, ApiResponse<ImportFaisalOsoulOpinionsResult>>
{
    private const string FileName = "shariah_opinions_faisal_osoul.json";
    private const string FaisalPdfName = "Faisal compliance-list.pdf";
    private const string OsoulPdfName = "Ostoul compliance-list .pdf";
    private const string StorageSubPath = "uploads/shariah";

    private readonly IStockRepository _stockRepository;
    private readonly IShariahSourceOpinionRepository _opinionRepository;
    private readonly IShariahComplianceRepository _complianceRepository;
    private readonly IStockShariahMetricsRepository _metricsRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IShariahReportFileStore _fileStore;

    public ImportFaisalOsoulOpinionsCommandHandler(
        IStockRepository stockRepository,
        IShariahSourceOpinionRepository opinionRepository,
        IShariahComplianceRepository complianceRepository,
        IStockShariahMetricsRepository metricsRepository,
        IUnitOfWork unitOfWork,
        IShariahReportFileStore fileStore)
    {
        _stockRepository = stockRepository;
        _opinionRepository = opinionRepository;
        _complianceRepository = complianceRepository;
        _metricsRepository = metricsRepository;
        _unitOfWork = unitOfWork;
        _fileStore = fileStore;
    }

    public async Task<ApiResponse<ImportFaisalOsoulOpinionsResult>> Handle(
        ImportFaisalOsoulOpinionsCommand request, CancellationToken cancellationToken)
    {
        var jsonPath = _fileStore.ResolveOpinionsJsonPath(request.JsonPath, FileName);
        if (jsonPath == null)
        {
            var err = new ImportFaisalOsoulOpinionsResult(
                false,
                $"Could not find {FileName}. Pass an explicit path or place the file in the working directory or any parent folder.",
                request.JsonPath ?? FileName,
                Array.Empty<ImportSourceOpinionsResult>());
            return ApiResponse<ImportFaisalOsoulOpinionsResult>.Failure(err.Message ?? "File not found.");
        }

        // Resolve PDF paths (same directory as JSON)
        var jsonDir = Path.GetDirectoryName(jsonPath)!;
        var faisalPdfPath = Path.Combine(jsonDir, FaisalPdfName);
        var osoulPdfPath = Path.Combine(jsonDir, OsoulPdfName);

        // Copy PDFs to persistent storage (wwwroot/uploads/shariah) and get their relative URLs
        var faisalPdfUrl = await _fileStore.StorePdfAsync(faisalPdfPath, FaisalPdfName, StorageSubPath, cancellationToken);
        var osoulPdfUrl = await _fileStore.StorePdfAsync(osoulPdfPath, OsoulPdfName, StorageSubPath, cancellationToken);

        FaisalOsoulOpinionsFile? file;
        try
        {
            var json = await _fileStore.ReadTextFileAsync(jsonPath, cancellationToken);
            file = JsonSerializer.Deserialize<FaisalOsoulOpinionsFile>(
                json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }
        catch (Exception ex)
        {
            var err = new ImportFaisalOsoulOpinionsResult(
                false, $"Failed to read {jsonPath}: {ex.Message}", jsonPath, Array.Empty<ImportSourceOpinionsResult>());
            return ApiResponse<ImportFaisalOsoulOpinionsResult>.Failure(err.Message ?? "Failed to read opinions file.");
        }

        if (file == null || (file.FaisalBank == null && file.Ostoul == null))
        {
            var err = new ImportFaisalOsoulOpinionsResult(
                false, $"No FaisalBank/Ostoul block found in {jsonPath}.", jsonPath, Array.Empty<ImportSourceOpinionsResult>());
            return ApiResponse<ImportFaisalOsoulOpinionsResult>.Failure(err.Message ?? "Invalid opinions file structure.");
        }

        var stocks = await _stockRepository.GetAllAsync(cancellationToken);
        var byTicker = new Dictionary<string, Stock>(StringComparer.OrdinalIgnoreCase);
        foreach (var stock in stocks)
        {
            var ticker = stock.Ticker?.Trim();
            if (!string.IsNullOrEmpty(ticker)) byTicker[ticker] = stock;
        }

        var now = DateTime.UtcNow;
        var results = new List<ImportSourceOpinionsResult>();
        // Stocks whose opinions changed in this run (inserted/updated/removed rows).
        // Only these get their overall verdict recomputed — same operation.
        var affectedStockIds = new HashSet<int>();

        if (file.FaisalBank != null)
        {
            results.Add(await OpinionBlockImporter.ImportBlockAsync(
                _opinionRepository,
                ShariahSourceKey.FaisalBank, "بنك فيصل الإسلامي", file.FaisalBank,
                byTicker, now, faisalPdfUrl, affectedStockIds, cancellationToken));
        }

        if (file.Ostoul != null)
        {
            results.Add(await OpinionBlockImporter.ImportBlockAsync(
                _opinionRepository,
                ShariahSourceKey.Osoul, "أسطول", file.Ostoul,
                byTicker, now, osoulPdfUrl, affectedStockIds, cancellationToken));
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // ── Persist resolved compliance status ──────────────────────────────
        // After writing opinions, re-evaluate each AFFECTED stock's stored overall
        // verdict via the shared service, so readers that bypass EffectiveStatus
        // always see the right answer. Untouched stocks keep their stored values.
        await ImportedStatusPersister.PersistResolvedStatusesAsync(
            _complianceRepository,
            _metricsRepository,
            _opinionRepository,
            _stockRepository,
            byTicker,
            affectedStockIds,
            cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var message = string.Join("; ", results.Select(r =>
            $"{r.SourceKey}: +{r.InsertedCount} / ~{r.UpdatedCount} / -{r.RemovedCount} " +
            $"(board-listed skipped {r.BoardListedSkippedCount}, unknown {r.UnknownTickers.Count}, conflicts {r.Conflicts.Count})"));

        return ApiResponse<ImportFaisalOsoulOpinionsResult>.Success(new ImportFaisalOsoulOpinionsResult(true, message, jsonPath, results));
    }
}
