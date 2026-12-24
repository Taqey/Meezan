using MediatR;
using Meezan.Application.Common.Behaviors;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Savings.Commands.MoveEmergency;

public sealed record MoveEmergencyCommand(EmergencyMoveBody Body) : IRequest<ApiResponse<MoneyWriteResultDto>>, IChangesUserData;
