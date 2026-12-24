using Meezan.Domain.Entities.Platform;
using Meezan.Domain.Entities.Users;
using Meezan.Domain.Enums.Platform;

namespace Meezan.Application.Common.Interfaces.Repositories;

public interface IAccountRepository
{
    Task<PersonalDetails?> GetDetailsAsync(string userId, CancellationToken cancellationToken = default);
    Task<bool> HasDetailsAsync(string userId, CancellationToken cancellationToken = default);
    Task<RefreshToken?> GetRefreshTokenAsync(string tokenHash, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<RecoveryCode>> GetUnusedRecoveryCodesAsync(string userId, CancellationToken cancellationToken = default);
    Task<LegalDocument?> GetLegalDocumentAsync(LegalKind kind, int version, CancellationToken cancellationToken = default);
    Task<LegalDocument?> GetCurrentLegalDocumentAsync(LegalKind kind, CancellationToken cancellationToken = default);
    Task<DeviceToken?> GetDeviceAsync(string token, CancellationToken cancellationToken = default);
    void Add(PersonalDetails details);
    void Add(RefreshToken token);
    void Add(RecoveryCode code);
    void Add(LegalAcceptance acceptance);
    void Add(DeviceToken device);
    void Remove(DeviceToken device);

    /// <summary>Runs at once, not at SaveChanges. Null family revokes every session of the user.</summary>
    Task RevokeRefreshTokensAsync(string userId, Guid? familyId, DateTime now, CancellationToken cancellationToken = default);

    /// <summary>Runs at once, not at SaveChanges. Null keeps none.</summary>
    Task RevokeOtherSessionsAsync(string userId, Guid? keepFamilyId, DateTime now, CancellationToken cancellationToken = default);

    /// <summary>Runs at once, not at SaveChanges.</summary>
    Task DeleteRecoveryCodesAsync(string userId, CancellationToken cancellationToken = default);

    /// <summary>Runs at once: one DELETE on the user, and the database removes every row of theirs with it. False when there is no such user.</summary>
    Task<bool> DeleteUserAsync(string userId, CancellationToken cancellationToken = default);
}
