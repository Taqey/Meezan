using Microsoft.EntityFrameworkCore;

namespace Meezan.Infrastructure.Persistence.Sql;

public static class MeezanSqlServerExtensions
{
    public static DbContextOptionsBuilder UseMeezanSqlServer(this DbContextOptionsBuilder options, string connectionString) =>
        options.UseSqlServer(connectionString, sql => sql
            .MigrationsHistoryTable(MeezanDbContext.MigrationsTable, SqlSchemas.App)
            .EnableRetryOnFailure(3));

    public static DbContextOptionsBuilder<MeezanDbContext> UseMeezanSqlServer(this DbContextOptionsBuilder<MeezanDbContext> options, string connectionString)
    {
        UseMeezanSqlServer((DbContextOptionsBuilder)options, connectionString);
        return options;
    }
}
