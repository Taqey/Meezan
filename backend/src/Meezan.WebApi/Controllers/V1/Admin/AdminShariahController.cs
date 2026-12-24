using MediatR;
using Meezan.Application.Features.Shariah.Commands.ImportOpinions;
using Meezan.Application.Features.Shariah.Commands.RecomputeVerdicts;
using Meezan.Application.Features.Shariah.Commands.ReleaseVerdict;
using Meezan.Application.Features.Shariah.Commands.SaveOpinion;
using Meezan.Application.Features.Shariah.Commands.SaveReport;
using Meezan.Application.Features.Shariah.Commands.SaveVerdict;
using Meezan.Application.Features.Shariah.Common.Dtos;
using Meezan.Application.Features.Shariah.Queries.GetAdminShariah;
using Meezan.Application.Features.Shariah.Queries.GetReports;
using Meezan.Application.Features.Shariah.Queries.OpenReport;
using Meezan.WebApi.Contracts.Common;
using Meezan.WebApi.HostingV1;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net.Mime;

namespace Meezan.WebApi.Controllers.V1.Admin;

/// <summary>Shariah verdicts, opinions and published lists, for the admin.</summary>
[ApiController]
[Route("api/v1/admin/shariah")]
[Produces("application/json")]
[Authorize(Roles = AdminRole.Name)]
[ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
[ProducesResponseType<ApiErrorResponse>(StatusCodes.Status403Forbidden)]
public sealed class AdminShariahController(IMediator mediator, ILogger<AdminShariahController> logger) : ControllerBase
{
    private const int LargestReport = 10 * 1024 * 1024;

    /// <summary>The verdict, the numbers behind it and every opinion.</summary>
    [HttpGet("stocks/{ticker}")]
    [ProducesResponseType<ApiHttpResponse<AdminShariahDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<AdminShariahDto>>> Get(string ticker, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new GetAdminShariahQuery(ticker), cancellationToken), logger);

    /// <summary>Sets the verdict's numbers by hand; the feed stops changing them.</summary>
    [HttpPut("stocks/{ticker}/verdict")]
    [ProducesResponseType<ApiHttpMessageResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpMessageResponse>> SaveVerdict(string ticker, SaveVerdictBody body, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new SaveVerdictCommand(ticker, body), cancellationToken), logger);

    /// <summary>Gives the verdict back to the rule and the feed.</summary>
    [HttpDelete("stocks/{ticker}/verdict")]
    [ProducesResponseType<ApiHttpMessageResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpMessageResponse>> ReleaseVerdict(string ticker, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new ReleaseVerdictCommand(ticker), cancellationToken), logger);

    /// <summary>What one source says about the stock.</summary>
    [HttpPut("stocks/{ticker}/opinions/{source}")]
    [ProducesResponseType<ApiHttpMessageResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpMessageResponse>> SaveOpinion(string ticker, string source, SaveOpinionBody body, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new SaveOpinionCommand(ticker, source, body), cancellationToken), logger);

    /// <summary>Replaces a source's opinions with its published list.</summary>
    [HttpPut("sources/{source}/opinions")]
    [ProducesResponseType<ApiHttpResponse<ImportOpinionsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<ImportOpinionsDto>>> ImportOpinions(string source, ImportOpinionsBody body, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new ImportOpinionsCommand(source, body), cancellationToken), logger);

    /// <summary>Decides every verdict again.</summary>
    [HttpPost("recompute")]
    [ProducesResponseType<ApiHttpResponse<RecomputeDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiHttpResponse<RecomputeDto>>> Recompute(CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new RecomputeVerdictsCommand(), cancellationToken), logger);

    /// <summary>Which sources have their PDF here.</summary>
    [HttpGet("reports")]
    [ProducesResponseType<ApiHttpResponse<IReadOnlyList<ReportFileDto>>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiHttpResponse<IReadOnlyList<ReportFileDto>>>> GetReports(CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new GetReportsQuery(), cancellationToken), logger);

    /// <summary>Uploads a source's PDF list.</summary>
    [HttpPut("reports/{source}")]
    [RequestSizeLimit(LargestReport)]
    [ProducesResponseType<ApiHttpMessageResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiHttpMessageResponse>> SaveReport(string source, IFormFile file, CancellationToken cancellationToken)
    {
        await using var stream = file.OpenReadStream();
        return this.Reply(await mediator.Send(new SaveReportCommand(source, stream), cancellationToken), logger);
    }

    /// <summary>Downloads a source's PDF list.</summary>
    [HttpGet("reports/{source}")]
    [Produces(MediaTypeNames.Application.Pdf, MediaTypeNames.Application.Json)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> OpenReport(string source, CancellationToken cancellationToken)
    {
        var report = await mediator.Send(new OpenReportQuery(source), cancellationToken);
        return report.IsSuccess ? File(report.Data!, MediaTypeNames.Application.Pdf, $"{source}.pdf") : this.Refuse(report, logger);
    }
}
