using Meezan.Application.Common.Models;
using Meezan.Application.Features.DataSources.Common.Models;

namespace Meezan.Application.Common.Interfaces.DataSources;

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
