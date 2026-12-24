using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Domain.Entities.Money;
using Meezan.Domain.Enums.Money;
using Microsoft.EntityFrameworkCore;

namespace Meezan.Infrastructure.Persistence.Sql.Repositories;

internal sealed class SavingsRepository(MeezanDbContext context) : ISavingsRepository
{
    public async Task<IReadOnlyList<SavingsAccount>> GetActiveAsync(string userId, CancellationToken cancellationToken = default) =>
        await context.SavingsAccounts.Where(x => x.UserId == userId && x.RemovedAt == null).OrderBy(x => x.Id).ToListAsync(cancellationToken);

    public Task<SavingsAccount?> GetAsync(string userId, long id, CancellationToken cancellationToken = default) =>
        context.SavingsAccounts.SingleOrDefaultAsync(x => x.UserId == userId && x.Id == id && x.RemovedAt == null, cancellationToken);

    public Task<EmergencyAccount?> GetEmergencyAsync(string userId, CancellationToken cancellationToken = default) =>
        context.EmergencyAccounts.SingleOrDefaultAsync(x => x.UserId == userId, cancellationToken);

    public Task<SavingsMovement?> GetMovementAsync(string userId, long id, CancellationToken cancellationToken = default) =>
        Movements(userId).SingleOrDefaultAsync(x => x.Id == id, cancellationToken);

    public Task<SavingsMovement?> GetMovementOfPaymentAsync(string userId, long paymentId, CancellationToken cancellationToken = default) =>
        Movements(userId).SingleOrDefaultAsync(x => x.PaymentId == paymentId, cancellationToken);

    public Task<SavingsMovement?> GetLatestMovementAsync(string userId, SavingsMovementKind kind, CancellationToken cancellationToken = default) =>
        Movements(userId).Where(x => x.Kind == kind).OrderByDescending(x => x.MovedOn).ThenByDescending(x => x.Id).FirstOrDefaultAsync(cancellationToken);

    public void Add(SavingsAccount account) => context.Add(account);

    public void Add(EmergencyAccount fund) => context.Add(fund);
    public void Add(SavingsMovement movement) => context.Add(movement);

    public void Remove(SavingsMovement movement) => context.Remove(movement);

    private IQueryable<SavingsMovement> Movements(string userId) =>
        context.SavingsMovements.Include(x => x.SavingsAccount).Include(x => x.Commitment).Include(x => x.Payment).Where(x => x.UserId == userId);
}
