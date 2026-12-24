using MediatR;
using Meezan.Application.Common.Behaviors;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Income.Commands.DeletePayment;

/// <summary>Undo of the latest payment, with the month it opened and the money it moved.</summary>
public sealed record DeletePaymentCommand(long Id) : IRequest<ApiResponse<MoneyWriteResultDto>>, IChangesUserData;
