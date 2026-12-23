using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Common;
using Meezan.Application.V1.Contracts.Money;

namespace Meezan.Application.V1.Money.Queries.GetExpenses;

public sealed record GetExpensesQuery(DateOnly? From, DateOnly? To, int? CategoryId, int Page = 1, int PageSize = 50) : IRequest<ApiResponse<PageDto<ExpenseDto>>>;
