using MediatR;
using Meezan.Application.Common.Behaviors;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Savings.Commands.TransferToSavings;

/// <summary>From the money in hand to cash savings, which count for the emergency fund.</summary>
public sealed record TransferToSavingsCommand(TransferBody Body) : IRequest<ApiResponse<MoneyWriteResultDto>>, IChangesUserData;
