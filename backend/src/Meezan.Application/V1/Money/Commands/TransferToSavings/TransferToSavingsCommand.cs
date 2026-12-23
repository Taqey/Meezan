using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Common.Behaviors;
using Meezan.Application.V1.Contracts.Money;

namespace Meezan.Application.V1.Money.Commands.TransferToSavings;

/// <summary>From the money in hand to cash savings, which count for the emergency fund.</summary>
public sealed record TransferToSavingsCommand(TransferBody Body) : IRequest<ApiResponse<MoneyWriteResultDto>>, IChangesUserData;
