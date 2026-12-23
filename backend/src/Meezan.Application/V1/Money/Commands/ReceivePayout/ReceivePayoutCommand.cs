using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Common.Behaviors;
using Meezan.Application.V1.Contracts.Money;

namespace Meezan.Application.V1.Money.Commands.ReceivePayout;

/// <summary>A gam'eya's payout goes to savings: it is the user's own money coming back, not income.</summary>
public sealed record ReceivePayoutCommand(long Id) : IRequest<ApiResponse<MoneyWriteResultDto>>, IChangesUserData;
