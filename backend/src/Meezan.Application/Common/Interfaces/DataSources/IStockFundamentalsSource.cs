using Meezan.Application.Features.DataSources.Common.Models;

namespace Meezan.Application.Common.Interfaces.DataSources;

public interface IStockFundamentalsSource
{
    /// <summary>Null when the page is missing or has no numbers. It waits between pages, so many stocks take minutes.</summary>
    Task<SourceStockFundamentals?> GetAsync(string ticker, CancellationToken cancellationToken = default);
}
