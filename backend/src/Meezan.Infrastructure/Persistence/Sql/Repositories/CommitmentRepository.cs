using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Domain.Entities.Money;
using Meezan.Domain.Enums.Money;
using Microsoft.EntityFrameworkCore;

namespace Meezan.Infrastructure.Persistence.Sql.Repositories;

internal sealed class CommitmentRepository(MeezanDbContext context) : ICommitmentRepository
{
    public async Task<IReadOnlyList<Commitment>> GetActiveAsync(string userId, CancellationToken cancellationToken = default) =>
        await context.Commitments.Where(x => x.UserId == userId && x.RemovedAt == null && (x.PaymentsLeft == null || x.PaymentsLeft > 0))
            .OrderBy(x => x.NextDue).ThenBy(x => x.Id).ToListAsync(cancellationToken);

    public Task<Commitment?> GetAsync(string userId, long id, CancellationToken cancellationToken = default) =>
        context.Commitments.SingleOrDefaultAsync(x => x.UserId == userId && x.Id == id && x.RemovedAt == null, cancellationToken);

    public Task<CommitmentPayment?> GetLatestPaymentAsync(string userId, long commitmentId, CommitmentPaymentKind kind, CancellationToken cancellationToken = default) =>
        context.CommitmentPayments.Where(x => x.UserId == userId && x.CommitmentId == commitmentId && x.Kind == kind)
            .OrderByDescending(x => x.PaidOn).ThenByDescending(x => x.Id).FirstOrDefaultAsync(cancellationToken);

    public async Task<IReadOnlyList<CommitmentPayment>> GetPaymentsAsync(string userId, DateOnly from, DateOnly until, CancellationToken cancellationToken = default) =>
        await context.CommitmentPayments.Where(x => x.UserId == userId && x.PaidOn >= from && x.PaidOn < until).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<CommitmentPayment>> GetSharesAsync(string userId, long commitmentId, CancellationToken cancellationToken = default) =>
        await context.CommitmentPayments.Where(x => x.UserId == userId && x.CommitmentId == commitmentId && x.Kind == CommitmentPaymentKind.Reserved).ToListAsync(cancellationToken);

    public void Add(Commitment commitment) => context.Add(commitment);

    public void Delete(Commitment commitment) => context.Remove(commitment);

    public void Add(CommitmentPayment payment) => context.Add(payment);

    public void Remove(CommitmentPayment payment) => context.Remove(payment);
}
