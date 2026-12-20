using MediatR;
using Meezan.Application.Common.Models.Dto;
using Meezan.Application.Features.Sectors.DTOs;
using Meezan.Application.Features.Sectors.Queries.GetSectors;
using Meezan.WebApi.Common;
using Meezan.WebApi.Contracts.Common;
using Meezan.WebApi.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace Meezan.WebApi.Controllers.Public;

/// <summary>
/// Provides public EGX sector summaries and constituent counts.
/// </summary>
[ApiController]
[Route("api/sectors")]
public class SectorsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<SectorsController> _logger;

    public SectorsController(
        IMediator mediator,
        ILogger<SectorsController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Returns all sectors that contain at least one stock, sorted by stock count descending.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Paginated list of sectors.</returns>
    /// <response code="200">Sectors retrieved successfully.</response>
    /// <response code="400">Failed to retrieve sectors.</response>
    [HttpGet]
    [OutputCache(PolicyName = WebApiPerformanceExtensions.MarketRead300Policy)]
    [ProducesResponseType(typeof(ApiHttpResponse<PaginationDto<SectorSummaryDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiHttpResponse<PaginationDto<SectorSummaryDto>>>> GetAll(
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetSectorsQuery(), cancellationToken);

        if (!result.IsSuccess)
        {
            _logger.LogWarning(
                "Get sectors failed | Reason={Reason} | TraceId={TraceId}",
                result.Message,
                HttpContext.TraceIdentifier);

            return result.ToErrorActionResult(HttpContext.TraceIdentifier);
        }

        var items = result.Data ?? new List<SectorSummaryDto>();
        var data = new PaginationDto<SectorSummaryDto>
        {
            TotalItems = items.Count,
            TotalPages = items.Count == 0 ? 0 : 1,
            Items = items
        };

        if (items.Count == 0)
        {
            _logger.LogWarning(
                "Get sectors returned empty | TraceId={TraceId}",
                HttpContext.TraceIdentifier);

            return Ok(new ApiHttpResponse<PaginationDto<SectorSummaryDto>>(
                Message: "No sectors found",
                TraceId: HttpContext.TraceIdentifier,
                Data: data));
        }

        return Ok(new ApiHttpResponse<PaginationDto<SectorSummaryDto>>(
            Message: "Sectors retrieved successfully",
            TraceId: HttpContext.TraceIdentifier,
            Data: data));
    }
}
