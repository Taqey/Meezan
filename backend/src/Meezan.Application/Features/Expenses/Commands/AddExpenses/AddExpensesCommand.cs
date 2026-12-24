using MediatR;
using Meezan.Application.Common.Behaviors;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Expenses.Commands.AddExpenses;

public sealed record AddExpensesCommand(BulkExpensesBody Body) : IRequest<ApiResponse<MoneyWriteResultDto>>, IChangesUserData;
