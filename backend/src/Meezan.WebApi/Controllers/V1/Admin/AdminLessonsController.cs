using MediatR;
using Meezan.Application.V1.Admin.Academy.Commands.DeleteLesson;
using Meezan.Application.V1.Admin.Academy.Commands.SaveLesson;
using Meezan.Application.V1.Admin.Academy.Queries.GetAdminLesson;
using Meezan.Application.V1.Admin.Academy.Queries.GetAdminLessons;
using Meezan.Application.V1.Contracts.Admin;
using Meezan.Application.V1.Contracts.Common;
using Meezan.WebApi.Contracts.Common;
using Meezan.WebApi.HostingV1;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Meezan.WebApi.Controllers.V1.Admin;

/// <summary>Lessons of the academy, drafts included.</summary>
[ApiController]
[Route("api/v1/admin/lessons")]
[Produces("application/json")]
[Authorize(Roles = AdminRole.Name)]
[ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
[ProducesResponseType<ApiErrorResponse>(StatusCodes.Status403Forbidden)]
public sealed class AdminLessonsController(IMediator mediator, ILogger<AdminLessonsController> logger) : ControllerBase
{
    /// <summary>Every lesson in the order of the tracks.</summary>
    [HttpGet]
    [ProducesResponseType<ApiHttpResponse<PageDto<AdminLessonRowDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiHttpResponse<PageDto<AdminLessonRowDto>>>> GetLessons([FromQuery] GetAdminLessonsQuery query, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(query, cancellationToken), logger);

    /// <summary>A lesson as the form edits it.</summary>
    [HttpGet("{slug}")]
    [ProducesResponseType<ApiHttpResponse<LessonBody>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<LessonBody>>> GetLesson(string slug, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new GetAdminLessonQuery(slug), cancellationToken), logger);

    /// <summary>Writes a new lesson or replaces the one with this slug.</summary>
    [HttpPut("{slug}")]
    [ProducesResponseType<ApiHttpMessageResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiHttpMessageResponse>> Save(string slug, LessonBody body, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new SaveLessonCommand(slug, body), cancellationToken), logger);

    /// <summary>Deletes a lesson.</summary>
    [HttpDelete("{slug}")]
    [ProducesResponseType<ApiHttpMessageResponse>(StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiHttpMessageResponse>> Delete(string slug, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new DeleteLessonCommand(slug), cancellationToken), logger);
}
