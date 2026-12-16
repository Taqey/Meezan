using Meezan.Application.Features.Funds.Sync.Dtos;

namespace Meezan.Application.Common.Interfaces.Repositories.Funds;

public interface IFundHistoricalImportService
{
    Task<HistoricalDataPreviewResultDto> PreviewHistoricalDataAsync(int? fundId = null, CancellationToken cancellationToken = default);
    Task<HistoricalDataCommitResultDto> CommitHistoricalDataAsync(int? fundId = null, bool overwriteDifferent = false, CancellationToken cancellationToken = default);
}
