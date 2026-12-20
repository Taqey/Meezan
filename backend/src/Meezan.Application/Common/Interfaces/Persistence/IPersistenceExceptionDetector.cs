namespace Meezan.Application.Common.Interfaces.Persistence;

public interface IPersistenceExceptionDetector
{
    bool IsDatabaseUpdateException(Exception exception);
}
