using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Common.Behaviors;
using Meezan.Application.V1.Contracts.Money;

namespace Meezan.Application.V1.Money.Commands.CloseMonth;

/// <summary>Moves what is left and not reserved to savings. The month itself goes on until the next income.</summary>
public sealed record CloseMonthCommand : IRequest<ApiResponse<MoneyWriteResultDto>>, IChangesUserData;
