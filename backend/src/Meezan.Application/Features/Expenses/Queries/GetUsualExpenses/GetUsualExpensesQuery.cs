using MediatR;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Expenses.Queries.GetUsualExpenses;

public sealed record GetUsualExpensesQuery : IRequest<ApiResponse<IReadOnlyList<UsualExpenseDto>>>;
