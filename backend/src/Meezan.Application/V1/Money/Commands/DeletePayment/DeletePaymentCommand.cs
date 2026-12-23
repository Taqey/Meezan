using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Common.Behaviors;
using Meezan.Application.V1.Contracts.Money;

namespace Meezan.Application.V1.Money.Commands.DeletePayment;

/// <summary>Undo of the latest payment, with the month it opened and the money it moved.</summary>
public sealed record DeletePaymentCommand(long Id) : IRequest<ApiResponse<MoneyWriteResultDto>>, IChangesUserData;
