using MediatR;
using Meezan.Application.Common.Interfaces.Repositories.Funds;
using Meezan.Application.Features.Funds.Sync.Dtos;

namespace Meezan.Application.Features.Funds.Sync.Commands.CommitFundHistoricalData;

public sealed class CommitFundHistoricalDataCommandHandler : IRequestHandler<CommitFundHistoricalDataCommand, HistoricalDataCommitResultDto>
{
    private readonly IFundHistoricalImportService _historicalImport;

    public CommitFundHistoricalDataCommandHandler(IFundHistoricalImportService historicalImport)
    {
        _historicalImport = historicalImport;
    }

    public Task<HistoricalDataCommitResultDto> Handle(CommitFundHistoricalDataCommand request, CancellationToken cancellationToken)
        => _historicalImport.CommitHistoricalDataAsync(request.FundId, request.OverwriteDifferent, cancellationToken);
}
