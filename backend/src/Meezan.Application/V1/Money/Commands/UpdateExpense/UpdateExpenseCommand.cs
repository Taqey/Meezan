using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Common.Behaviors;
using Meezan.Application.V1.Contracts.Money;

namespace Meezan.Application.V1.Money.Commands.UpdateExpense;

public sealed record UpdateExpenseCommand(long Id, ExpenseBody Body) : IRequest<ApiResponse<MoneyWriteResultDto>>, IChangesUserData;
