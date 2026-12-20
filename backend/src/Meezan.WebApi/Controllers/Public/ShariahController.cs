using MediatR;
using Meezan.Application.Common.Models.Dto;
using Meezan.Application.Features.Shariah.Commands.ImportFaisalOsoulOpinions;
using Meezan.Application.Features.Shariah.Commands.RecomputeVerdicts;
using Meezan.Application.Features.Shariah.Commands.RefreshShariahData;
using Meezan.Application.Features.Shariah.Commands.SeedShariahMap;
using Meezan.Application.Features.Shariah.Commands.UploadSourceReportFile;
using Meezan.Application.Features.Shariah.DTOs;
using Meezan.Application.Features.Shariah.Queries.GetSourcePdf;
using Meezan.Application.Features.Shariah.Queries.GetSourcePdfsStatus;
using Meezan.WebApi.Common;
using Meezan.WebApi.Contracts.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Meezan.WebApi.Controllers.Public;

/// <summary>
/// Provides Shariah compliance data seeding, verdict recomputation, opinion imports, and source PDF management.
/// </summary>
[ApiController]
[Route("api/shariah")]
public class ShariahController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<ShariahController> _logger;

    public ShariahController(
        IMediator mediator,
        ILogger<ShariahController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Seeds ShariahCompliance records from shariah_map.json (bundled resource or uploaded payload).
    /// </summary>
    /// <param name="payload">Optional uploaded Shariah seed dictionary keyed by ticker symbol.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Summary of seeded Shariah records.</returns>
    /// <response code="200">Shariah map seeded successfully.</response>
    /// <response code="400">Failed to seed Shariah map.</response>
    [HttpPost("seed")]
    [Authorize(Policy = "AdminOnly")]
    [ProducesResponseType(typeof(ApiHttpResponse<SeedShariahMapResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiHttpResponse<SeedShariahMapResult>>> Seed(
        [FromBody] Dictionary<string, ShariahSeedItemDto>? payload,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new SeedShariahMapCommand(payload), cancellationToken);

        if (!result.IsSuccess)
        {
            _logger.LogWarning(
                "Seed Shariah map failed | Reason={Reason} | TraceId={TraceId}",
                result.Message,
                HttpContext.TraceIdentifier);

            return result.ToErrorActionResult(HttpContext.TraceIdentifier);
        }

        return Ok(new ApiHttpResponse<SeedShariahMapResult>(
            Message: "Shariah map seeded successfully",
            TraceId: HttpContext.TraceIdentifier,
            Data: result.Data));
    }

    /// <summary>
    /// Manually triggers a refresh of external Shariah data from stocks_merged.json.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Summary of the Shariah refresh operation.</returns>
    /// <response code="200">Shariah data refreshed successfully.</response>
    /// <response code="400">Failed to refresh Shariah data.</response>
    [HttpPost("refresh")]
    [Authorize(Policy = "AdminOnly")]
    [ProducesResponseType(typeof(ApiHttpResponse<RefreshShariahDataResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiHttpResponse<RefreshShariahDataResult>>> Refresh(
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new RefreshShariahDataCommand(TriggeredBy: "Manual"), cancellationToken);

        if (!result.IsSuccess)
        {
            _logger.LogWarning(
                "Refresh Shariah data failed | Reason={Reason} | TraceId={TraceId}",
                result.Message,
                HttpContext.TraceIdentifier);

            return result.ToErrorActionResult(HttpContext.TraceIdentifier);
        }

        return Ok(new ApiHttpResponse<RefreshShariahDataResult>(
            Message: "Shariah data refreshed successfully",
            TraceId: HttpContext.TraceIdentifier,
            Data: result.Data));
    }

    /// <summary>
    /// Recomputes and stores the Shariah verdict for all stocks using the shared verdict service.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Summary of recomputed verdicts.</returns>
    /// <response code="200">Shariah verdicts recomputed successfully.</response>
    /// <response code="400">Failed to recompute Shariah verdicts.</response>
    [HttpPost("recompute-verdicts")]
    [Authorize(Policy = "AdminOnly")]
    [ProducesResponseType(typeof(ApiHttpResponse<RecomputeVerdictsResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiHttpResponse<RecomputeVerdictsResult>>> RecomputeVerdicts(
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new RecomputeVerdictsCommand(), cancellationToken);

        if (!result.IsSuccess)
        {
            _logger.LogWarning(
                "Recompute Shariah verdicts failed | Reason={Reason} | TraceId={TraceId}",
                result.Message,
                HttpContext.TraceIdentifier);

            return result.ToErrorActionResult(HttpContext.TraceIdentifier);
        }

        return Ok(new ApiHttpResponse<RecomputeVerdictsResult>(
            Message: "Shariah verdicts recomputed successfully",
            TraceId: HttpContext.TraceIdentifier,
            Data: result.Data));
    }

    /// <summary>
    /// Imports Faisal Bank and Osoul boards' opinions from shariah_opinions_faisal_osoul.json.
    /// </summary>
    /// <param name="path">Optional path pointing to a specific opinions JSON file.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Import summary for both sources.</returns>
    /// <response code="200">Opinions imported successfully.</response>
    /// <response code="400">Failed to import opinions.</response>
    [HttpPost("import-faisal-osoul")]
    [Authorize(Policy = "AdminOnly")]
    [ProducesResponseType(typeof(ApiHttpResponse<ImportFaisalOsoulOpinionsResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiHttpResponse<ImportFaisalOsoulOpinionsResult>>> ImportFaisalOsoul(
        [FromQuery] string? path,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new ImportFaisalOsoulOpinionsCommand(path), cancellationToken);

        if (!result.IsSuccess)
        {
            _logger.LogWarning(
                "Import Faisal/Osoul opinions failed | Path={Path} | Reason={Reason} | TraceId={TraceId}",
                path,
                result.Message,
                HttpContext.TraceIdentifier);

            return result.ToErrorActionResult(HttpContext.TraceIdentifier);
        }

        return Ok(new ApiHttpResponse<ImportFaisalOsoulOpinionsResult>(
            Message: "Faisal and Osoul opinions imported successfully",
            TraceId: HttpContext.TraceIdentifier,
            Data: result.Data));
    }

    /// <summary>
    /// Returns per-source stored-PDF status across both database records and files on disk.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Paginated list of stored PDF statuses.</returns>
    /// <response code="200">Source PDF statuses retrieved successfully.</response>
    /// <response code="400">Failed to retrieve source PDF statuses.</response>
    [HttpGet("source-pdfs/status")]
    [ProducesResponseType(typeof(ApiHttpResponse<PaginationDto<SourcePdfStatusDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiHttpResponse<PaginationDto<SourcePdfStatusDto>>>> GetSourcePdfsStatus(
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetSourcePdfsStatusQuery(), cancellationToken);

        if (!result.IsSuccess)
        {
            _logger.LogWarning(
                "Get source PDFs status failed | Reason={Reason} | TraceId={TraceId}",
                result.Message,
                HttpContext.TraceIdentifier);

            return result.ToErrorActionResult(HttpContext.TraceIdentifier);
        }

        var items = result.Data ?? new List<SourcePdfStatusDto>();
        var data = new PaginationDto<SourcePdfStatusDto>
        {
            TotalItems = items.Count,
            TotalPages = items.Count == 0 ? 0 : 1,
            Items = items
        };

        if (items.Count == 0)
        {
            _logger.LogWarning(
                "Get source PDFs status returned empty | TraceId={TraceId}",
                HttpContext.TraceIdentifier);

            return Ok(new ApiHttpResponse<PaginationDto<SourcePdfStatusDto>>(
                Message: "No source PDF statuses found",
                TraceId: HttpContext.TraceIdentifier,
                Data: data));
        }

        return Ok(new ApiHttpResponse<PaginationDto<SourcePdfStatusDto>>(
            Message: "Source PDF statuses retrieved successfully",
            TraceId: HttpContext.TraceIdentifier,
            Data: data));
    }

    /// <summary>
    /// Serves the stored source PDF inline for Faisal Bank or Ostoul.
    /// </summary>
    /// <param name="sourceKey">Shariah source key identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>PDF file stream opened inline in the browser.</returns>
    /// <response code="200">Source PDF stream returned successfully.</response>
    /// <response code="404">Source PDF not found.</response>
    [HttpGet("source-pdf/{sourceKey}")]
    [ProducesResponseType(typeof(FileStreamResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult> GetSourcePdf(
        string sourceKey,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetSourcePdfQuery(sourceKey), cancellationToken);
        if (!result.IsSuccess || result.Data is null)
        {
            _logger.LogWarning(
                "Get source PDF failed | SourceKey={SourceKey} | Reason={Reason} | TraceId={TraceId}",
                sourceKey,
                result.Message,
                HttpContext.TraceIdentifier);

            return result.ToErrorActionResult(HttpContext.TraceIdentifier);
        }

        // No download file name -> inline disposition so the PDF opens in the
        // browser tab instead of forcing a download.
        return File(result.Data.FileStream, result.Data.ContentType);
    }

    /// <summary>
    /// Uploads a new PDF report for FaisalBank or Ostoul, replacing the existing file for that source.
    /// </summary>
    /// <param name="sourceKey">Shariah source key identifier.</param>
    /// <param name="file">Uploaded PDF report file (max 50 MB).</param>
    /// <param name="reportDate">Optional report date metadata string.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Upload result metadata for the stored report file.</returns>
    /// <response code="200">Report file uploaded successfully.</response>
    /// <response code="400">Invalid report file or request.</response>
    /// <response code="404">Source key not found.</response>
    [HttpPost("sources/{sourceKey}/report-file")]
    [Authorize(Policy = "AdminOnly")]
    [ProducesResponseType(typeof(ApiHttpResponse<UploadSourceReportFileResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    [RequestSizeLimit(50_000_000)] // 50 MB max
    public async Task<ActionResult<ApiHttpResponse<UploadSourceReportFileResultDto>>> UploadSourceReportFile(
        string sourceKey,
        IFormFile file,
        [FromForm] string? reportDate,
        CancellationToken cancellationToken)
    {
        var stream = file?.OpenReadStream() ?? Stream.Null;
        var command = new UploadSourceReportFileCommand(
            sourceKey,
            stream,
            file?.FileName ?? string.Empty,
            file?.ContentType ?? string.Empty,
            file?.Length ?? 0,
            reportDate);

        var result = await _mediator.Send(command, cancellationToken);

        if (!result.IsSuccess)
        {
            _logger.LogWarning(
                "Upload source report file failed | SourceKey={SourceKey} | Reason={Reason} | TraceId={TraceId}",
                sourceKey,
                result.Message,
                HttpContext.TraceIdentifier);

            return result.ToErrorActionResult(HttpContext.TraceIdentifier);
        }

        return Ok(new ApiHttpResponse<UploadSourceReportFileResultDto>(
            Message: "Source report file uploaded successfully",
            TraceId: HttpContext.TraceIdentifier,
            Data: result.Data));
    }
}
