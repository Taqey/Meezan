using Meezan.Domain.Entities.Money;
using Meezan.Domain.Enums.Money;

namespace Meezan.Application.Common.Interfaces.Repositories;

public interface ICommitmentRepository
{
    /// <summary>Not removed and not finished, nearest due date first.</summary>
    Task<IReadOnlyList<Commitment>> GetActiveAsync(string userId, CancellationToken cancellationToken = default);
    Task<Commitment?> GetAsync(string userId, long id, CancellationToken cancellationToken = default);
    Task<CommitmentPayment?> GetLatestPaymentAsync(string userId, long commitmentId, CommitmentPaymentKind kind, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CommitmentPayment>> GetPaymentsAsync(string userId, DateOnly from, DateOnly until, CancellationToken cancellationToken = default);

    /// <summary>The monthly shares set aside for one commitment.</summary>
    Task<IReadOnlyList<CommitmentPayment>> GetSharesAsync(string userId, long commitmentId, CancellationToken cancellationToken = default);
    void Add(Commitment commitment);

    /// <summary>For good. Only for one without payments or movements, otherwise use <see cref="Commitment.Remove"/>.</summary>
    void Delete(Commitment commitment);
    void Add(CommitmentPayment payment);
    void Remove(CommitmentPayment payment);
}
