using Meezan.Application.Features.Portfolio.Common.Models;

namespace Meezan.Application.Common.Interfaces.ReadServices;

public interface IPortfolioReadService
{
    Task<IReadOnlyList<string>> GetPicksAsync(string userId, CancellationToken cancellationToken = default);

    /// <summary>Measured over the last three years against the average of the stocks with a stored history.</summary>
    Task<PortfolioRisk> GetRiskAsync(IReadOnlyCollection<string> tickers, CancellationToken cancellationToken = default);
}
