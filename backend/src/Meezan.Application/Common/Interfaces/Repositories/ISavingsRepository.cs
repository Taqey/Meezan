using Meezan.Domain.Entities.Money;
using Meezan.Domain.Enums.Money;

namespace Meezan.Application.Common.Interfaces.Repositories;

public interface ISavingsRepository
{
    Task<IReadOnlyList<SavingsAccount>> GetActiveAsync(string userId, CancellationToken cancellationToken = default);
    Task<SavingsAccount?> GetAsync(string userId, long id, CancellationToken cancellationToken = default);

    Task<EmergencyAccount?> GetEmergencyAsync(string userId, CancellationToken cancellationToken = default);

    /// <summary>With its account, debt and payment, so it can be undone.</summary>
    Task<SavingsMovement?> GetMovementAsync(string userId, long id, CancellationToken cancellationToken = default);
    Task<SavingsMovement?> GetMovementOfPaymentAsync(string userId, long paymentId, CancellationToken cancellationToken = default);
    Task<SavingsMovement?> GetLatestMovementAsync(string userId, SavingsMovementKind kind, CancellationToken cancellationToken = default);
    void Add(SavingsAccount account);
    void Add(EmergencyAccount fund);
    void Add(SavingsMovement movement);
    void Remove(SavingsMovement movement);
}
