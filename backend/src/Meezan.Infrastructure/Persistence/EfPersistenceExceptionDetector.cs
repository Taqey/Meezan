using Meezan.Application.Common.Interfaces.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Meezan.Infrastructure.Persistence;

public sealed class EfPersistenceExceptionDetector : IPersistenceExceptionDetector
{
    public bool IsDatabaseUpdateException(Exception exception)
        => exception is DbUpdateException;
}
