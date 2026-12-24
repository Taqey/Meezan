using Meezan.Application.Common.Events;
using Meezan.Application.Common.Exceptions;

namespace Meezan.Application.Common.Interfaces.Repositories;

/// <summary>The only way commands write. Repositories never save; <see cref="SaveChangesAsync"/> writes the rows and the queued events together.</summary>
public interface IUnitOfWork
{
    IStockRepository Stocks { get; }
    IFundRepository Funds { get; }
    IIndexRepository Indices { get; }
    ISectorRepository Sectors { get; }
    IShariahRepository Shariah { get; }
    IMoneyRepository Money { get; }
    ICommitmentRepository Commitments { get; }
    ISavingsRepository Savings { get; }
    IAssistantRepository Assistant { get; }
    IAccountRepository Accounts { get; }
    IUserSettingsRepository Settings { get; }
    IFavouriteRepository Favourites { get; }
    IAlertRepository Alerts { get; }
    ILessonRepository Lessons { get; }
    ISystemRepository System { get; }

    /// <summary>Runs after the save that carries it: cache eviction, MongoDB updates.</summary>
    void Enqueue(OutboxEvent message);

    /// <exception cref="DuplicateRowException">A unique key already exists, for example the same clientId sent twice at once.</exception>
    /// <exception cref="StaleRowException">The row was changed by someone else since it was read.</exception>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    /// <summary>For work that needs more than one save. It may run again after a lost connection, so it must read what it changes inside the callback.</summary>
    Task ExecuteInTransactionAsync(Func<CancellationToken, Task> work, CancellationToken cancellationToken = default);
}
