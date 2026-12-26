using MediatR;
using Meezan.Application.Features.Statements.Commands.DeleteFinancialStatement;
using Meezan.Application.Features.Statements.Commands.UploadFinancialStatement;
using Meezan.Application.Features.Statements.Common.Dtos;
using Meezan.Application.Features.Statements.Queries.DownloadFinancialStatement;
using Meezan.Application.Features.Statements.Queries.GetFinancialStatements;
using Meezan.WebApi.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Meezan.WebApi.Controllers.Admin;

/// <summary>Financial statement uploads (PDF/Excel) tagged by ticker, year, quarter and statement type for the AI extraction pipeline.</summary>
[ApiController]
[Route("api/v1/admin/statements")]
[Produces("application/json")]
[Authorize(Roles = AdminRole.MarketRead)]
[ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
[ProducesResponseType<ApiErrorResponse>(StatusCodes.Status403Forbidden)]
public sealed class AdminStatementsController(IMediator mediator, ILogger<AdminStatementsController> logger) : ControllerBase
{
    private const int LargestStatement = 25 * 1024 * 1024;

    /// <summary>Lists uploaded financial statements, newest first.</summary>
    [HttpGet]
    [ProducesResponseType<ApiHttpResponse<IReadOnlyList<FinancialStatementDto>>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiHttpResponse<IReadOnlyList<FinancialStatementDto>>>> List(
        [FromQuery] string? ticker,
        [FromQuery] int? year,
        [FromQuery] string? quarter,
        [FromQuery] string? statementType,
        CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new GetFinancialStatementsQuery(ticker, year, quarter, statementType), cancellationToken), logger);

    /// <summary>Uploads a PDF or Excel financial statement file tagged with ticker, year, quarter, and Consolidated/Standalone type.</summary>
    [HttpPost]
    [Authorize(Roles = AdminRole.MarketWrite)]
    [RequestSizeLimit(LargestStatement)]
    [ProducesResponseType<ApiHttpResponse<FinancialStatementDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiHttpResponse<FinancialStatementDto>>> Upload(
        [FromForm] string ticker,
        [FromForm] int year,
        [FromForm] string quarter,
        [FromForm] string statementType,
        IFormFile file,
        CancellationToken cancellationToken)
    {
        if (file is null)
            return this.Reply(Meezan.Application.Common.Models.ApiResponse<FinancialStatementDto>.Failure("File is required."), logger);

        await using var stream = file.OpenReadStream();
        return this.Reply(
            await mediator.Send(
                new UploadFinancialStatementCommand(ticker, year, quarter, statementType, file.FileName, file.ContentType, file.Length, stream),
                cancellationToken),
            logger);
    }

    /// <summary>Downloads a stored financial statement file.</summary>
    [HttpGet("{id}/download")]
    [Produces("application/pdf", "application/octet-stream", "application/json")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> Download(string id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new DownloadFinancialStatementQuery(id), cancellationToken);
        return result.IsSuccess
            ? File(result.Data!.Content, result.Data.ContentType, result.Data.FileName)
            : this.Refuse(result, logger);
    }

    /// <summary>Deletes a registered financial statement and its stored file.</summary>
    [HttpDelete("{id}")]
    [Authorize(Roles = AdminRole.MarketWrite)]
    [ProducesResponseType<ApiHttpMessageResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpMessageResponse>> Delete(string id, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new DeleteFinancialStatementCommand(id), cancellationToken), logger);
}
