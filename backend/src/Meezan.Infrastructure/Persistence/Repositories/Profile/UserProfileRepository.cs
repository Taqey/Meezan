using Meezan.Application.Common.Interfaces.Repositories.Profile;
using Meezan.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Meezan.Infrastructure.Persistence.Repositories.Profile;

public sealed class UserProfileRepository : IUserProfileRepository
{
    private readonly ApplicationDbContext _db;

    public UserProfileRepository(ApplicationDbContext db) => _db = db;

    public Task<UserFinancialProfile?> GetProfileByUserIdAsync(string userId, CancellationToken ct = default) =>
        _db.UserFinancialProfiles.FirstOrDefaultAsync(p => p.UserId == userId, ct);

    public void AddProfile(UserFinancialProfile profile) => _db.UserFinancialProfiles.Add(profile);

    public Task<UserPortfolioHolding?> GetHoldingByIdAndUserAsync(int id, string userId, CancellationToken ct = default) =>
        _db.UserPortfolioHoldings.FirstOrDefaultAsync(h => h.Id == id && h.UserId == userId, ct);

    public void AddHolding(UserPortfolioHolding holding) => _db.UserPortfolioHoldings.Add(holding);
    public void RemoveHolding(UserPortfolioHolding holding) => _db.UserPortfolioHoldings.Remove(holding);
}
