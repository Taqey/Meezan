using MediatR;
using Meezan.Application.Common.Interfaces.Repositories.Funds;
using Meezan.Application.Features.Funds.Sync.Dtos;

namespace Meezan.Application.Features.Funds.Sync.Queries.PreviewFundHistoricalData;

public sealed class PreviewFundHistoricalDataQueryHandler : IRequestHandler<PreviewFundHistoricalDataQuery, HistoricalDataPreviewResultDto>
{
    private readonly IFundHistoricalImportService _historicalImport;

    public PreviewFundHistoricalDataQueryHandler(IFundHistoricalImportService historicalImport)
    {
        _historicalImport = historicalImport;
    }

    public Task<HistoricalDataPreviewResultDto> Handle(PreviewFundHistoricalDataQuery request, CancellationToken cancellationToken)
        => _historicalImport.PreviewHistoricalDataAsync(request.FundId, cancellationToken);
}
