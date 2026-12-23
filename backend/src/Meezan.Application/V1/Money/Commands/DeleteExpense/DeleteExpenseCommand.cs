using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Common.Behaviors;
using Meezan.Application.V1.Contracts.Money;

namespace Meezan.Application.V1.Money.Commands.DeleteExpense;

public sealed record DeleteExpenseCommand(long Id) : IRequest<ApiResponse<MoneyWriteResultDto>>, IChangesUserData;
