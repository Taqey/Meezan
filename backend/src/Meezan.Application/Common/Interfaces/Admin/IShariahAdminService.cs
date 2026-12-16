using Meezan.Application.Common.Results;

namespace Meezan.Application.Common.Interfaces.Admin;

public sealed record AdminShariahOpinionItem(
    int Id,
    string SourceKey,
    string? Status,
    decimal? Percentage,
    string? Note,
    DateTime? SourceLastUpdated,
    DateTime FetchedAt);

public sealed record AdminShariahOpinionsResponse(
    string Ticker,
    IReadOnlyList<AdminShariahOpinionItem> Opinions);

public interface IShariahAdminService
{
    Task<Result<AdminShariahOpinionsResponse>> GetOpinionsAsync(string ticker, CancellationToken ct = default);
    Task<Result<AdminShariahOpinionItem>> UpsertOpinionAsync(string ticker, string sourceKey, string? status, decimal? percentage, string? note, CancellationToken ct = default);
    Task<Result<ShariahOverridesDto>> GetOverridesAsync(string ticker, CancellationToken ct = default);
    Task<Result<ShariahOverridesDto>> SaveOverridesAsync(string ticker, SaveShariahOverridesRequest request, CancellationToken ct = default);
    Task<Result<ShariahOverridesDto>> ResetOverrideAsync(string ticker, string fieldName, CancellationToken ct = default);
}
