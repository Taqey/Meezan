using Meezan.Application.Common.Exceptions;
using Meezan.Application.Common.Interfaces.Repositories;

namespace Meezan.Application.Common;

/// <summary>For writes that carry a clientId.</summary>
public static class Repeats
{
    /// <summary>
    /// Two copies of one request can pass the check together, and the database refuses the second. Running it again finds the first one's row,
    /// so both get the same answer. A refusal for any other reason comes back the second time and is thrown.
    /// </summary>
    public static async Task ExecuteOnceAsync(this IUnitOfWork work, Func<CancellationToken, Task> action, CancellationToken cancellationToken)
    {
        try
        {
            await work.ExecuteInTransactionAsync(action, cancellationToken);
        }
        catch (Exception exception) when (exception is DuplicateRowException or StaleRowException)
        {
            await work.ExecuteInTransactionAsync(action, cancellationToken);
        }
    }
}
