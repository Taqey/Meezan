using MediatR;
using Meezan.Application.Common.Behaviors;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Commitments.Commands.SetAside;

/// <summary>Puts this month's share of something due later aside. The money stays in hand; it only stops being something to do.</summary>
public sealed record SetAsideCommand(long Id) : IRequest<ApiResponse<MoneyWriteResultDto>>, IChangesUserData;
