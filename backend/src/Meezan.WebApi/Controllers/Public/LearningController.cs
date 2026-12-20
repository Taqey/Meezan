using MediatR;
using Meezan.Application.Common.Interfaces.Queries.Learning;
using Meezan.Application.Common.Models.Dto;
using Meezan.Application.Features.Learning.Commands.CreateLesson;
using Meezan.Application.Features.Learning.Commands.DeleteLesson;
using Meezan.Application.Features.Learning.Commands.UpdateLesson;
using Meezan.Application.Features.Learning.Queries.GetAdminLessons;
using Meezan.Application.Features.Learning.Queries.GetLessonBySlug;
using Meezan.Application.Features.Learning.Queries.GetLessons;
using Meezan.WebApi.Contracts.Common;
using Meezan.WebApi.Contracts.Learning;
using Meezan.WebApi.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace Meezan.WebApi.Controllers.Public;

/// <summary>
/// Provides public published learning lessons and admin CRUD endpoints for managing educational content.
/// </summary>
[ApiController]
public class LearningController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<LearningController> _logger;

    public LearningController(
        IMediator mediator,
        ILogger<LearningController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Returns all published learning lessons for public browsing.
    /// </summary>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Paginated list of published lessons.</returns>
    /// <response code="200">Published lessons retrieved successfully.</response>
    /// <response code="400">Failed to retrieve published lessons.</response>
    [HttpGet("api/public/learn")]
    [OutputCache(PolicyName = WebApiPerformanceExtensions.MarketRead300Policy)]
    [ProducesResponseType(typeof(ApiHttpResponse<PaginationDto<LearningLessonDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiHttpResponse<PaginationDto<LearningLessonDto>>>> GetPublished(CancellationToken ct)
    {
        var result = await _mediator.Send(new GetLessonsQuery(), ct);

        if (!result.IsSuccess)
        {
            _logger.LogWarning(
                "Get published lessons failed | Reason={Reason} | TraceId={TraceId}",
                result.Message,
                HttpContext.TraceIdentifier);

            return BadRequest(new ApiErrorResponse(result.Message, HttpContext.TraceIdentifier));
        }

        if (result.Data == null || result.Data.Items.Count == 0)
        {
            _logger.LogWarning(
                "Get published lessons returned empty | TraceId={TraceId}",
                HttpContext.TraceIdentifier);

            return Ok(new ApiHttpResponse<PaginationDto<LearningLessonDto>>(
                Message: "No published lessons found",
                TraceId: HttpContext.TraceIdentifier,
                Data: result.Data ?? new PaginationDto<LearningLessonDto>()));
        }

        return Ok(new ApiHttpResponse<PaginationDto<LearningLessonDto>>(
            Message: "Published lessons retrieved successfully",
            TraceId: HttpContext.TraceIdentifier,
            Data: result.Data));
    }

    /// <summary>
    /// Returns a single published learning lesson by its unique slug.
    /// </summary>
    /// <param name="slug">Unique lesson slug.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Published lesson details if found.</returns>
    /// <response code="200">Lesson retrieved successfully.</response>
    /// <response code="404">Lesson not found.</response>
    [HttpGet("api/public/learn/{slug}")]
    [OutputCache(PolicyName = WebApiPerformanceExtensions.MarketRead300Policy)]
    [ProducesResponseType(typeof(ApiHttpResponse<LearningLessonDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<LearningLessonDto>>> GetBySlug(string slug, CancellationToken ct)
    {
        var result = await _mediator.Send(new GetLessonBySlugQuery(slug), ct);

        if (!result.IsSuccess)
        {
            _logger.LogWarning(
                "Get lesson by slug failed | Slug={Slug} | Reason={Reason} | TraceId={TraceId}",
                slug,
                result.Message,
                HttpContext.TraceIdentifier);

            return NotFound(new ApiErrorResponse(
                string.IsNullOrWhiteSpace(result.Message) ? "Lesson not found." : result.Message,
                HttpContext.TraceIdentifier));
        }

        return Ok(new ApiHttpResponse<LearningLessonDto>(
            Message: "Lesson retrieved successfully",
            TraceId: HttpContext.TraceIdentifier,
            Data: result.Data));
    }

    /// <summary>
    /// Returns all learning lessons (including drafts) for administrators.
    /// </summary>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Paginated list of all lessons.</returns>
    /// <response code="200">Lessons retrieved successfully.</response>
    /// <response code="400">Failed to retrieve lessons.</response>
    [Authorize(Roles = "Admin")]
    [HttpGet("api/admin/learn")]
    [ProducesResponseType(typeof(ApiHttpResponse<PaginationDto<LearningLessonDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiHttpResponse<PaginationDto<LearningLessonDto>>>> AdminGetAll(CancellationToken ct)
    {
        var result = await _mediator.Send(new GetAdminLessonsQuery(), ct);

        if (!result.IsSuccess)
        {
            _logger.LogWarning(
                "Admin get lessons failed | Reason={Reason} | TraceId={TraceId}",
                result.Message,
                HttpContext.TraceIdentifier);

            return BadRequest(new ApiErrorResponse(result.Message, HttpContext.TraceIdentifier));
        }

        if (result.Data == null || result.Data.Items.Count == 0)
        {
            _logger.LogWarning(
                "Admin get lessons returned empty | TraceId={TraceId}",
                HttpContext.TraceIdentifier);

            return Ok(new ApiHttpResponse<PaginationDto<LearningLessonDto>>(
                Message: "No lessons found",
                TraceId: HttpContext.TraceIdentifier,
                Data: result.Data ?? new PaginationDto<LearningLessonDto>()));
        }

        return Ok(new ApiHttpResponse<PaginationDto<LearningLessonDto>>(
            Message: "Lessons retrieved successfully",
            TraceId: HttpContext.TraceIdentifier,
            Data: result.Data));
    }

    /// <summary>
    /// Creates a new learning lesson.
    /// </summary>
    /// <param name="req">Lesson creation payload.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The created lesson details.</returns>
    /// <response code="200">Lesson created successfully.</response>
    /// <response code="400">Invalid lesson payload.</response>
    /// <response code="409">A lesson with the same slug already exists.</response>
    [Authorize(Roles = "Admin")]
    [HttpPost("api/admin/learn")]
    [ProducesResponseType(typeof(ApiHttpResponse<LearningLessonDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiHttpResponse<LearningLessonDto>>> Create(
        [FromBody] UpsertLessonRequest req,
        CancellationToken ct)
    {
        var result = await _mediator.Send(new CreateLessonCommand(
            req.Slug, req.TrackKey, req.TrackTitleAr, req.TrackOrder, req.LessonOrder,
            req.TitleAr, req.SummaryAr, req.ContentMarkdown, req.VisualKey, req.QuizJson,
            req.ActionRoute, req.ActionLabelAr, req.IsPublished), ct);

        if (!result.IsSuccess)
        {
            _logger.LogWarning(
                "Create lesson failed | Slug={Slug} | Reason={Reason} | TraceId={TraceId}",
                req.Slug,
                result.Message,
                HttpContext.TraceIdentifier);

            if (result.Message.StartsWith("Conflict:", StringComparison.Ordinal))
            {
                return Conflict(new ApiErrorResponse(
                    result.Message["Conflict:".Length..],
                    HttpContext.TraceIdentifier));
            }

            return BadRequest(new ApiErrorResponse(
                result.Message.Replace("Validation:", string.Empty),
                HttpContext.TraceIdentifier));
        }

        return Ok(new ApiHttpResponse<LearningLessonDto>(
            Message: "Lesson created successfully",
            TraceId: HttpContext.TraceIdentifier,
            Data: result.Data));
    }

    /// <summary>
    /// Updates an existing learning lesson by its ID.
    /// </summary>
    /// <param name="id">Lesson integer identifier.</param>
    /// <param name="req">Updated lesson payload.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The updated lesson details.</returns>
    /// <response code="200">Lesson updated successfully.</response>
    /// <response code="404">Lesson not found.</response>
    [Authorize(Roles = "Admin")]
    [HttpPut("api/admin/learn/{id:int}")]
    [ProducesResponseType(typeof(ApiHttpResponse<LearningLessonDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<LearningLessonDto>>> Update(
        int id,
        [FromBody] UpsertLessonRequest req,
        CancellationToken ct)
    {
        var result = await _mediator.Send(new UpdateLessonCommand(
            id, req.Slug, req.TrackKey, req.TrackTitleAr, req.TrackOrder, req.LessonOrder,
            req.TitleAr, req.SummaryAr, req.ContentMarkdown, req.VisualKey, req.QuizJson,
            req.ActionRoute, req.ActionLabelAr, req.IsPublished), ct);

        if (!result.IsSuccess)
        {
            _logger.LogWarning(
                "Update lesson failed | LessonId={LessonId} | Reason={Reason} | TraceId={TraceId}",
                id,
                result.Message,
                HttpContext.TraceIdentifier);

            return NotFound(new ApiErrorResponse(
                string.IsNullOrWhiteSpace(result.Message) ? "Lesson not found." : result.Message,
                HttpContext.TraceIdentifier));
        }

        return Ok(new ApiHttpResponse<LearningLessonDto>(
            Message: "Lesson updated successfully",
            TraceId: HttpContext.TraceIdentifier,
            Data: result.Data));
    }

    /// <summary>
    /// Deletes a learning lesson by its ID.
    /// </summary>
    /// <param name="id">Lesson integer identifier.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Deletion confirmation message.</returns>
    /// <response code="200">Lesson deleted successfully.</response>
    /// <response code="404">Lesson not found.</response>
    [Authorize(Roles = "Admin")]
    [HttpDelete("api/admin/learn/{id:int}")]
    [ProducesResponseType(typeof(ApiHttpMessageResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpMessageResponse>> Delete(int id, CancellationToken ct)
    {
        var result = await _mediator.Send(new DeleteLessonCommand(id), ct);

        if (!result.IsSuccess)
        {
            _logger.LogWarning(
                "Delete lesson failed | LessonId={LessonId} | Reason={Reason} | TraceId={TraceId}",
                id,
                result.Message,
                HttpContext.TraceIdentifier);

            return NotFound(new ApiErrorResponse(
                string.IsNullOrWhiteSpace(result.Message) ? "Lesson not found." : result.Message,
                HttpContext.TraceIdentifier));
        }

        return Ok(new ApiHttpMessageResponse(
            Message: "Lesson deleted successfully",
            TraceId: HttpContext.TraceIdentifier));
    }
}
