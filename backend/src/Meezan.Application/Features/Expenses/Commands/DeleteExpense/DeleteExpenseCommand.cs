using MediatR;
using Meezan.Application.Common.Behaviors;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Expenses.Commands.DeleteExpense;

public sealed record DeleteExpenseCommand(long Id) : IRequest<ApiResponse<MoneyWriteResultDto>>, IChangesUserData;
