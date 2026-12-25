using Meezan.Application.Features.Portfolio.Common.Models;

namespace Meezan.Application.Common.Interfaces.ReadServices;

public interface IPortfolioReadService
{
    Task<IReadOnlyList<string>> GetPicksAsync(string userId, CancellationToken cancellationToken = default);

    /// <summary>Measured on weekly returns of the last three years against EGX 30. Null when the history of the index is not stored.</summary>
    Task<PortfolioRisk?> GetRiskAsync(IReadOnlyCollection<string> tickers, CancellationToken cancellationToken = default);
}
