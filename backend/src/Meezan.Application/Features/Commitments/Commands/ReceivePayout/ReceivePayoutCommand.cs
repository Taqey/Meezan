using MediatR;
using Meezan.Application.Common.Behaviors;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Commitments.Commands.ReceivePayout;

/// <summary>A gam'eya's payout goes to savings: it is the user's own money coming back, not income.</summary>
public sealed record ReceivePayoutCommand(long Id) : IRequest<ApiResponse<MoneyWriteResultDto>>, IChangesUserData;
