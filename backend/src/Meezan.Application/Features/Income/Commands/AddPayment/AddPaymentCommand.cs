using MediatR;
using Meezan.Application.Common.Behaviors;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Income.Commands.AddPayment;

public sealed record AddPaymentCommand(PaymentBody Body) : IRequest<ApiResponse<MoneyWriteResultDto>>, IChangesUserData;
