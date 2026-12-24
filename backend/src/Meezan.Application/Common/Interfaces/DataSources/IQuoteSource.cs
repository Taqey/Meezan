using Meezan.Application.Features.DataSources.Common.Models;

namespace Meezan.Application.Common.Interfaces.DataSources;

public interface IQuoteSource
{
    /// <summary>Prices of these stocks. The ones no source knows are left out; a source that fails gives nothing, never an exception.</summary>
    Task<IReadOnlyList<SourceQuote>> GetAsync(IReadOnlyCollection<string> tickers, CancellationToken cancellationToken = default);
}
