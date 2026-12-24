using Meezan.Application.Common.Events;
using Meezan.Application.Common.Exceptions;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Infrastructure.Outbox;
using Meezan.Infrastructure.Persistence.Sql.Repositories;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Meezan.Infrastructure.Persistence.Sql;

public sealed class UnitOfWork(MeezanDbContext context, OutboxSignal outbox, TimeProvider time) : IUnitOfWork
{
    private const int UniqueConstraint = 2627;
    private const int UniqueIndex = 2601;
    private bool _hasQueuedEvents;

    public IStockRepository Stocks => field ??= new StockRepository(context);
    public IFundRepository Funds => field ??= new FundRepository(context);
    public IIndexRepository Indices => field ??= new IndexRepository(context);
    public ISectorRepository Sectors => field ??= new SectorRepository(context);
    public IShariahRepository Shariah => field ??= new ShariahRepository(context);
    public IMoneyRepository Money => field ??= new MoneyRepository(context);
    public ICommitmentRepository Commitments => field ??= new CommitmentRepository(context);
    public ISavingsRepository Savings => field ??= new SavingsRepository(context);
    public IAssistantRepository Assistant => field ??= new AssistantRepository(context);
    public IAccountRepository Accounts => field ??= new AccountRepository(context);
    public IUserSettingsRepository Settings => field ??= new UserSettingsRepository(context);
    public IFavouriteRepository Favourites => field ??= new FavouriteRepository(context);
    public IAlertRepository Alerts => field ??= new AlertRepository(context);
    public ILessonRepository Lessons => field ??= new LessonRepository(context);
    public ISystemRepository System => field ??= new SystemRepository(context);

    public void Enqueue(OutboxEvent message)
    {
        context.OutboxMessages.Add(OutboxSerializer.ToMessage(message, time.GetUtcNow().UtcDateTime));
        _hasQueuedEvents = true;
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var written = await context.SaveChangesAsync(cancellationToken);
            if (context.Database.CurrentTransaction is null) WakeOutbox();
            return written;
        }
        catch (DbUpdateConcurrencyException exception)
        {
            throw new StaleRowException("The row changed since it was read.", exception);
        }
        catch (DbUpdateException exception) when (exception.InnerException is SqlException { Number: UniqueConstraint or UniqueIndex })
        {
            throw new DuplicateRowException("A row with the same unique key exists.", exception);
        }
    }

    public async Task ExecuteInTransactionAsync(Func<CancellationToken, Task> work, CancellationToken cancellationToken = default)
    {
        if (context.ChangeTracker.HasChanges()) throw new InvalidOperationException("Make every change inside the callback, so a retry can repeat it.");

        await context.Database.CreateExecutionStrategy().ExecuteAsync(async token =>
        {
            context.ChangeTracker.Clear();
            try
            {
                await using var transaction = await context.Database.BeginTransactionAsync(token);
                await work(token);
                await transaction.CommitAsync(token);
            }
            catch
            {
                // Nothing was written, so nothing may stay waiting to be saved by the next attempt.
                context.ChangeTracker.Clear();
                _hasQueuedEvents = false;
                throw;
            }
        }, cancellationToken);
        WakeOutbox();
    }

    private void WakeOutbox()
    {
        if (!_hasQueuedEvents) return;
        _hasQueuedEvents = false;
        outbox.Raise();
    }
}
