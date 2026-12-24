using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Domain.Entities.Platform;
using Meezan.Domain.Entities.Users;
using Meezan.Domain.Enums.Platform;
using Microsoft.EntityFrameworkCore;

namespace Meezan.Infrastructure.Persistence.Sql.Repositories;

internal sealed class AccountRepository(MeezanDbContext context) : IAccountRepository
{
    public Task<PersonalDetails?> GetDetailsAsync(string userId, CancellationToken cancellationToken = default) =>
        context.PersonalDetails.SingleOrDefaultAsync(x => x.UserId == userId, cancellationToken);

    public Task<RefreshToken?> GetRefreshTokenAsync(string tokenHash, CancellationToken cancellationToken = default) =>
        context.RefreshTokens.SingleOrDefaultAsync(x => x.TokenHash == tokenHash, cancellationToken);

    public async Task<IReadOnlyList<RecoveryCode>> GetUnusedRecoveryCodesAsync(string userId, CancellationToken cancellationToken = default) =>
        await context.RecoveryCodes.Where(x => x.UserId == userId && x.UsedAt == null).ToListAsync(cancellationToken);

    public Task<bool> HasDetailsAsync(string userId, CancellationToken cancellationToken = default) => context.PersonalDetails.AnyAsync(x => x.UserId == userId, cancellationToken);

    public Task<LegalDocument?> GetCurrentLegalDocumentAsync(LegalKind kind, CancellationToken cancellationToken = default) =>
        context.LegalDocuments.Where(x => x.Kind == kind).OrderByDescending(x => x.Version).FirstOrDefaultAsync(cancellationToken);

    public Task<LegalDocument?> GetLegalDocumentAsync(LegalKind kind, int version, CancellationToken cancellationToken = default) =>
        context.LegalDocuments.SingleOrDefaultAsync(x => x.Kind == kind && x.Version == version, cancellationToken);

    public Task<DeviceToken?> GetDeviceAsync(string token, CancellationToken cancellationToken = default) =>
        context.DeviceTokens.SingleOrDefaultAsync(x => x.Token == token, cancellationToken);

    public void Add(PersonalDetails details) => context.Add(details);

    public void Add(RefreshToken token) => context.Add(token);

    public void Add(RecoveryCode code) => context.Add(code);

    public void Add(LegalAcceptance acceptance) => context.Add(acceptance);

    public void Add(DeviceToken device) => context.Add(device);

    public void Remove(DeviceToken device) => context.Remove(device);

    public Task RevokeRefreshTokensAsync(string userId, Guid? familyId, DateTime now, CancellationToken cancellationToken = default) =>
        context.RefreshTokens.Where(x => x.UserId == userId && x.RevokedAt == null && (familyId == null || x.FamilyId == familyId))
            .ExecuteUpdateAsync(set => set.SetProperty(x => x.RevokedAt, now), cancellationToken);

    public Task RevokeOtherSessionsAsync(string userId, Guid? keepFamilyId, DateTime now, CancellationToken cancellationToken = default) =>
        context.RefreshTokens.Where(x => x.UserId == userId && x.RevokedAt == null && (keepFamilyId == null || x.FamilyId != keepFamilyId))
            .ExecuteUpdateAsync(set => set.SetProperty(x => x.RevokedAt, now), cancellationToken);

    public Task DeleteRecoveryCodesAsync(string userId, CancellationToken cancellationToken = default) =>
        context.RecoveryCodes.Where(x => x.UserId == userId).ExecuteDeleteAsync(cancellationToken);

    public async Task<bool> DeleteUserAsync(string userId, CancellationToken cancellationToken = default) =>
        await context.Users.Where(x => x.Id == userId).ExecuteDeleteAsync(cancellationToken) == 1;
}
