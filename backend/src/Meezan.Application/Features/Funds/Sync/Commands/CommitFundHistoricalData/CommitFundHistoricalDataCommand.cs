using MediatR;
using Meezan.Application.Features.Funds.Sync.Dtos;

namespace Meezan.Application.Features.Funds.Sync.Commands.CommitFundHistoricalData;

public sealed record CommitFundHistoricalDataCommand(int? FundId = null, bool OverwriteDifferent = false) : IRequest<HistoricalDataCommitResultDto>;
