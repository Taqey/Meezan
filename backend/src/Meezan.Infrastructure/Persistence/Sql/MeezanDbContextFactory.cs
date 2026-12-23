using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Meezan.Infrastructure.Persistence.Sql;

/// <summary>For <c>dotnet ef</c> only. It never reads a settings file, so a migration command cannot reach a remote server.</summary>
public sealed class MeezanDbContextFactory : IDesignTimeDbContextFactory<MeezanDbContext>
{
    private const string LocalConnection = "Server=localhost;Database=MeezanDev;Trusted_Connection=True;TrustServerCertificate=True";

    public MeezanDbContext CreateDbContext(string[] args) =>
        new(new DbContextOptionsBuilder<MeezanDbContext>().UseMeezanSqlServer(LocalConnection).Options);
}
