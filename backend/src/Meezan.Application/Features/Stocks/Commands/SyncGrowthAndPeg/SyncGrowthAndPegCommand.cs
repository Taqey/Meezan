using MediatR;
using Meezan.Application.Common.Interfaces.Admin;

namespace Meezan.Application.Features.Stocks.Commands.SyncGrowthAndPeg;

public sealed record SyncGrowthAndPegCommand : IRequest<GrowthPegSyncResultDto>;
