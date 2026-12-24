using Meezan.Application.Common.Interfaces.Persistence.V1;

namespace Meezan.Application.V1.Admin.Sync.Interfaces;

/// <summary>Where funds come from. A source that fails gives nothing, never an exception.</summary>
public interface IFundSource
{
    /// <summary>Every fund in one answer.</summary>
    Task<IReadOnlyList<SourceFund>> GetFundsAsync(CancellationToken cancellationToken = default);

    /// <summary>Daily prices with their days, oldest first, without weekends. Recent means the last month.</summary>
    Task<IReadOnlyList<PricePoint>> GetHistoryAsync(long id, bool onlyRecent, CancellationToken cancellationToken = default);
    Task<SourceFundAnalysis?> GetAnalysisAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>Codes of similar funds, best match first.</summary>
    Task<IReadOnlyList<string>> GetSimilarAsync(long id, CancellationToken cancellationToken = default);
}
