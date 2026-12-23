using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Money;

namespace Meezan.Application.V1.Money.Queries.GetUsualExpenses;

public sealed record GetUsualExpensesQuery : IRequest<ApiResponse<IReadOnlyList<UsualExpenseDto>>>;
