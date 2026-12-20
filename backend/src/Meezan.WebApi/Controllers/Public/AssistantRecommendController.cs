using MediatR;
using Meezan.Application.Common.Models.Dto;
using Meezan.Application.Features.Assistant.Dtos;
using Meezan.Application.Features.Assistant.Queries.RecommendFunds;
using Meezan.WebApi.Contracts.Assistant;
using Meezan.WebApi.Contracts.Common;
using Microsoft.AspNetCore.Mvc;

namespace Meezan.WebApi.Controllers.Public;

/// <summary>
/// Provides fund recommendations for the personal economic assistant based on requested buckets and Shariah preference.
/// </summary>
[ApiController]
[Route("api/public/assistant")]
public class AssistantRecommendController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<AssistantRecommendController> _logger;

    public AssistantRecommendController(
        IMediator mediator,
        ILogger<AssistantRecommendController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Recommends top-ranked Egyptian mutual funds for each requested portfolio bucket.
    /// </summary>
    /// <param name="request">Requested buckets and Shariah compliance filter.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Paginated list of recommended funds per bucket.</returns>
    /// <response code="200">Recommendations retrieved successfully.</response>
    /// <response code="400">Failed to compute recommendations.</response>
    [HttpPost("recommend-funds")]
    [ProducesResponseType(typeof(ApiHttpResponse<PaginationDto<FundRecommendationDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiHttpResponse<PaginationDto<FundRecommendationDto>>>> RecommendFunds(
        [FromBody] RecommendFundsRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new RecommendFundsQuery(request.Buckets ?? new List<string>(), request.HalalOnly),
            cancellationToken);

        if (!result.IsSuccess)
        {
            _logger.LogWarning(
                "Recommend funds failed | Reason={Reason} | TraceId={TraceId}",
                result.Message,
                HttpContext.TraceIdentifier);

            return BadRequest(new ApiErrorResponse(result.Message, HttpContext.TraceIdentifier));
        }

        if (result.Data == null || result.Data.Items.Count == 0)
        {
            _logger.LogWarning(
                "Recommend funds returned empty | TraceId={TraceId}",
                HttpContext.TraceIdentifier);

            return Ok(new ApiHttpResponse<PaginationDto<FundRecommendationDto>>(
                Message: "No fund recommendations found",
                TraceId: HttpContext.TraceIdentifier,
                Data: result.Data));
        }

        return Ok(new ApiHttpResponse<PaginationDto<FundRecommendationDto>>(
            Message: "Fund recommendations retrieved successfully",
            TraceId: HttpContext.TraceIdentifier,
            Data: result.Data));
    }
}
