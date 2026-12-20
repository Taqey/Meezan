using MediatR;
using Meezan.Application.Features.Funds.Sync.Dtos;

namespace Meezan.Application.Features.Funds.Sync.Commands.CheckNewFunds;

public sealed record CheckNewFundsCommand(string TriggeredBy) : IRequest<CheckNewFundsResultDto>;
