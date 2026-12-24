using MediatR;
using Meezan.Application.Common.Behaviors;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Commitments.Commands.UndoSetAside;

/// <summary>Takes this month's mark back.</summary>
public sealed record UndoSetAsideCommand(long Id) : IRequest<ApiResponse<MoneyWriteResultDto>>, IChangesUserData;
