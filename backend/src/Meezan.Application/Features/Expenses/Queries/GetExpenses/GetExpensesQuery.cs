using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Expenses.Common.Dtos;

namespace Meezan.Application.Features.Expenses.Queries.GetExpenses;

public sealed record GetExpensesQuery(DateOnly? From, DateOnly? To, int? CategoryId, int Page = 1, int PageSize = 50) : IRequest<ApiResponse<PageDto<ExpenseDto>>>;
