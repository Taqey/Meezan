using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Expenses.Commands.AddExpense;
using Meezan.Application.Features.Expenses.Commands.AddExpenses;
using Meezan.Application.Features.Expenses.Commands.DeleteExpense;
using Meezan.Application.Features.Expenses.Commands.UpdateExpense;
using Meezan.Application.Features.Expenses.Common.Dtos;
using Meezan.Application.Features.Expenses.Queries.GetCategories;
using Meezan.Application.Features.Expenses.Queries.GetExpenses;
using Meezan.Application.Features.Expenses.Queries.GetUsualExpenses;
using Meezan.WebApi.Contracts.Common;
using Meezan.WebApi.HostingV1;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Meezan.WebApi.Controllers.V1;

/// <summary>Expenses and their categories.</summary>
[ApiController]
[Route("api/v1/money")]
[Produces("application/json")]
[Authorize]
public sealed class ExpensesController(IMediator mediator, ILogger<ExpensesController> logger) : ControllerBase
{
    /// <summary>Groups and their items.</summary>
    [HttpGet("categories")]
    [ProducesResponseType<ApiHttpResponse<IReadOnlyList<CategoryDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiHttpResponse<IReadOnlyList<CategoryDto>>>> GetCategories(CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new GetCategoriesQuery(), cancellationToken), logger);

    /// <summary>Expenses, newest first.</summary>
    [HttpGet("expenses")]
    [ProducesResponseType<ApiHttpResponse<PageDto<ExpenseDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiHttpResponse<PageDto<ExpenseDto>>>> GetExpenses([FromQuery] GetExpensesQuery query, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(query, cancellationToken), logger);

    /// <summary>Records an expense. The same clientId again returns the first result.</summary>
    [HttpPost("expenses")]
    [ProducesResponseType<ApiHttpResponse<MoneyWriteResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiHttpResponse<MoneyWriteResultDto>>> Add(ExpenseBody body, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new AddExpenseCommand(body), cancellationToken), logger);

    /// <summary>Changes an expense.</summary>
    [HttpPut("expenses/{id:long}")]
    [ProducesResponseType<ApiHttpResponse<MoneyWriteResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<MoneyWriteResultDto>>> Update(long id, ExpenseBody body, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new UpdateExpenseCommand(id, body), cancellationToken), logger);

    /// <summary>Deletes an expense.</summary>
    [HttpDelete("expenses/{id:long}")]
    [ProducesResponseType<ApiHttpResponse<MoneyWriteResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<MoneyWriteResultDto>>> Delete(long id, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new DeleteExpenseCommand(id), cancellationToken), logger);

    /// <summary>Records up to 200 expenses, all or none.</summary>
    [HttpPost("expenses/bulk")]
    [ProducesResponseType<ApiHttpResponse<MoneyWriteResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiHttpResponse<MoneyWriteResultDto>>> AddMany(BulkExpensesBody body, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new AddExpensesCommand(body), cancellationToken), logger);

    /// <summary>The items recorded most, with the last amount paid.</summary>
    [HttpGet("expenses/usual")]
    [ProducesResponseType<ApiHttpResponse<IReadOnlyList<UsualExpenseDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiHttpResponse<IReadOnlyList<UsualExpenseDto>>>> GetUsual(CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new GetUsualExpensesQuery(), cancellationToken), logger);
}
