using Meezan.Application.Common.Results;

namespace Meezan.Application.Common.Interfaces.Admin;

public sealed record UpdateStockMetadataDto(
    string? Ticker,
    string? NameAr,
    string? NameEn,
    bool? IsActive,
    int? SectorId);

public sealed record UpdatedStockMetadataResult(
    int Id,
    string Ticker,
    string? NameAr,
    string? NameEn,
    bool IsActive,
    int? SectorId);

public sealed record GrowthPegImportRowDto(
    string Ticker,
    decimal? EarningsGrowthRate,
    decimal? EpsGrowthRate,
    decimal? PegRatio);

public sealed record GrowthPegImportResultDto(int Updated, int TotalRequested);
public sealed record GrowthPegSyncResultDto(int Updated, int Fetched);

public interface IStockAdminService
{
    Task<Result<UpdatedStockMetadataResult>> UpdateStockMetadataAsync(int stockId, UpdateStockMetadataDto request, CancellationToken ct = default);
    Task<Result<GrowthPegImportResultDto>> ImportGrowthAndPegAsync(IReadOnlyList<GrowthPegImportRowDto> rows, CancellationToken ct = default);
    Task<GrowthPegSyncResultDto> SyncGrowthAndPegFromSimplyWallStAsync(CancellationToken ct = default);
}
