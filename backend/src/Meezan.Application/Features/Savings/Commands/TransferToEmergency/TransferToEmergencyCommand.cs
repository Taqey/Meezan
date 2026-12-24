using MediatR;
using Meezan.Application.Common.Behaviors;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Savings.Commands.TransferToEmergency;

/// <summary>From the money in hand to the emergency fund.</summary>
public sealed record TransferToEmergencyCommand(TransferBody Body) : IRequest<ApiResponse<MoneyWriteResultDto>>, IChangesUserData;
