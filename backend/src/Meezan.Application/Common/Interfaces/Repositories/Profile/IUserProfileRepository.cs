using Meezan.Domain.Entities;

namespace Meezan.Application.Common.Interfaces.Repositories.Profile;

public interface IUserProfileRepository
{
    Task<UserFinancialProfile?> GetProfileByUserIdAsync(string userId, CancellationToken ct = default);
    void AddProfile(UserFinancialProfile profile);

    Task<UserPortfolioHolding?> GetHoldingByIdAndUserAsync(int id, string userId, CancellationToken ct = default);
    void AddHolding(UserPortfolioHolding holding);
    void RemoveHolding(UserPortfolioHolding holding);
}
