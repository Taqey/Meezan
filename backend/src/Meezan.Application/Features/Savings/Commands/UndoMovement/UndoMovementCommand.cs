using MediatR;
using Meezan.Application.Common.Behaviors;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Savings.Commands.UndoMovement;

public sealed record UndoMovementCommand(long Id) : IRequest<ApiResponse<MoneyWriteResultDto>>, IChangesUserData;
