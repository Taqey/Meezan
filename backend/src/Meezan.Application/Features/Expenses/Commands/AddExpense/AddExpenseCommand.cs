using MediatR;
using Meezan.Application.Common.Behaviors;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Expenses.Common.Dtos;

namespace Meezan.Application.Features.Expenses.Commands.AddExpense;

public sealed record AddExpenseCommand(ExpenseBody Body) : IRequest<ApiResponse<MoneyWriteResultDto>>, IChangesUserData;
