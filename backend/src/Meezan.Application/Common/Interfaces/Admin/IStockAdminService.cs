using Meezan.Application.Common.Results;

namespace Meezan.Application.Common.Interfaces.Admin;

public interface IStockAdminService
{
    Task<Result<UpdatedStockMetadataResult>> UpdateStockMetadataAsync(int stockId, UpdateStockMetadataDto request, CancellationToken ct = default);
    Task<Result<GrowthPegImportResultDto>> ImportGrowthAndPegAsync(IReadOnlyList<GrowthPegImportRowDto> rows, CancellationToken ct = default);
    Task<GrowthPegSyncResultDto> SyncGrowthAndPegFromSimplyWallStAsync(CancellationToken ct = default);
}
