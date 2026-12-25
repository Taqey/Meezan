using Meezan.Application.Features.Market.Queries.GetGold;

namespace Meezan.Application.Common.Interfaces.ReadServices;

public interface IGoldReadService
{
    /// <summary>Null until a price is known.</summary>
    Task<GoldDto?> GetAsync(CancellationToken cancellationToken = default);
}
