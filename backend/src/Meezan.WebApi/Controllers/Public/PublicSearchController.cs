using MediatR;
using Meezan.Application.Common.Interfaces.Queries.Search;
using Meezan.Application.Features.Search.Queries.GlobalSearch;
using Meezan.WebApi.Common;
using Meezan.WebApi.Contracts.Common;
using Microsoft.AspNetCore.Mvc;

namespace Meezan.WebApi.Controllers.Public;

/// <summary>
/// Provides unified public search across EGX stocks, mutual funds, and market entities.
/// </summary>
[ApiController]
[Route("api/public/search")]
public class PublicSearchController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<PublicSearchController> _logger;

    public PublicSearchController(
        IMediator mediator,
        ILogger<PublicSearchController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Searches publicly available stocks and mutual funds by query string.
    /// </summary>
    /// <param name="q">Optional search term.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Matching stocks and funds search results.</returns>
    /// <response code="200">Search results retrieved successfully.</response>
    /// <response code="400">Failed to execute search.</response>
    [HttpGet]
    [ProducesResponseType(typeof(ApiHttpResponse<PublicSearchResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiHttpResponse<PublicSearchResultDto>>> Search(
        [FromQuery] string? q,
        CancellationToken ct)
    {
        var result = await _mediator.Send(new GlobalSearchQuery(q), ct);

        if (!result.IsSuccess)
        {
            _logger.LogWarning(
                "Global search failed | Query={Query} | Reason={Reason} | TraceId={TraceId}",
                q,
                result.Message,
                HttpContext.TraceIdentifier);

            return result.ToErrorActionResult(HttpContext.TraceIdentifier);
        }

        return Ok(new ApiHttpResponse<PublicSearchResultDto>(
            Message: "Search results retrieved successfully",
            TraceId: HttpContext.TraceIdentifier,
            Data: result.Data));
    }
}
