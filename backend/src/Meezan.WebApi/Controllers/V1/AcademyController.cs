using MediatR;
using Meezan.Application.V1.Academy.Queries.GetLesson;
using Meezan.Application.V1.Academy.Queries.GetLessons;
using Meezan.Application.V1.Contracts.Academy;
using Meezan.Application.V1.Contracts.Common;
using Meezan.WebApi.Contracts.Common;
using Meezan.WebApi.HostingV1;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Meezan.WebApi.Controllers.V1;

/// <summary>The academy of the website, open to everyone.</summary>
[ApiController]
[Route("api/v1/academy")]
[Produces("application/json")]
public sealed class AcademyController(IMediator mediator, ILogger<AcademyController> logger) : ControllerBase
{
    /// <summary>Published lessons in the order of the tracks, without their text.</summary>
    [HttpGet("lessons")]
    [ProducesResponseType<ApiHttpResponse<PageDto<LessonRowDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiHttpResponse<PageDto<LessonRowDto>>>> GetLessons([FromQuery] GetLessonsQuery query, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(query, cancellationToken), logger);

    /// <summary>A lesson with its text and questions.</summary>
    [HttpGet("lessons/{slug}")]
    [ProducesResponseType<ApiHttpResponse<LessonDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<LessonDto>>> GetLesson(string slug, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new GetLessonQuery(slug), cancellationToken), logger);
}
