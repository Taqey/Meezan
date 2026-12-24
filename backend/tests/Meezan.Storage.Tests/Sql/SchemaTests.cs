using Meezan.Infrastructure.Persistence;
using Meezan.Infrastructure.Persistence.Sql;
using Meezan.Storage.Tests.Support;
using Microsoft.EntityFrameworkCore;

namespace Meezan.Storage.Tests.Sql;

[Collection(SqlCollection.Name)]
public sealed class SchemaTests
{
    [Fact]
    public async Task Migration_creates_every_table_from_zero()
    {
        await using var context = SqlDatabase.NewContext();
        var expected = context.Model.GetEntityTypes().Select(x => $"{x.GetSchema()}.{x.GetTableName()}").Order().ToList();
        var created = await context.Database.SqlQuery<string>($"SELECT TABLE_SCHEMA + '.' + TABLE_NAME AS Value FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME <> {MeezanDbContext.MigrationsTable}").ToListAsync();

        Assert.Equal(expected, created.Order());
        Assert.All(created, name => Assert.DoesNotContain("dbo.", name));
    }

    [Fact]
    public void Migration_matches_the_model()
    {
        using var context = SqlDatabase.NewContext();
        Assert.False(context.Database.HasPendingModelChanges());
    }

    [Fact]
    public async Task Idempotent_script_runs_on_a_database_that_already_has_the_schema()
    {
        var script = await File.ReadAllTextAsync(FindScript());
        foreach (var batch in script.Split("\nGO", StringSplitOptions.RemoveEmptyEntries).Where(x => !string.IsNullOrWhiteSpace(x)))
        {
            await SqlDatabase.ExecuteAsync(batch);
        }

        await using var context = SqlDatabase.NewContext();
        Assert.Equal(context.Database.GetMigrations().Count(), await SqlDatabase.ScalarAsync<int>("SELECT COUNT(*) FROM app.__MeezanMigrations"));
    }

    [Fact]
    public void Old_context_does_not_see_the_new_entities()
    {
        using var old = new ApplicationDbContext(new DbContextOptionsBuilder<ApplicationDbContext>().UseSqlServer("Server=localhost;Database=none").Options);
        string[] ours = ["Meezan.Domain.Identity", "Meezan.Domain.Market", "Meezan.Domain.Money", "Meezan.Domain.Assistant", "Meezan.Domain.App"];
        Assert.Empty(old.Model.GetEntityTypes().Where(x => ours.Contains(x.ClrType.Namespace)).Select(x => x.Name));
    }

    [Fact]
    public async Task Every_user_table_is_deleted_with_the_user()
    {
        var missing = await Query("""
            SELECT s.name + '.' + t.name FROM sys.columns c
            JOIN sys.tables t ON t.object_id = c.object_id JOIN sys.schemas s ON s.schema_id = t.schema_id
            WHERE c.name = 'UserId' AND NOT EXISTS (
                SELECT 1 FROM sys.foreign_key_columns k JOIN sys.foreign_keys f ON f.object_id = k.constraint_object_id
                WHERE k.parent_object_id = c.object_id AND k.parent_column_id = c.column_id AND f.delete_referential_action = 1)
            """);
        Assert.Empty(missing);
    }

    [Fact]
    public async Task No_column_uses_a_floating_type()
    {
        Assert.Empty(await Query("SELECT TABLE_NAME + '.' + COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE DATA_TYPE IN ('float', 'real', 'money', 'datetime')"));
    }

    private static async Task<List<string>> Query(string sql)
    {
        await using var context = SqlDatabase.NewContext();
        return await context.Database.SqlQueryRaw<string>(sql).ToListAsync();
    }

    private static string FindScript()
    {
        for (var folder = new DirectoryInfo(AppContext.BaseDirectory); folder is not null; folder = folder.Parent)
        {
            var file = Path.Combine(folder.FullName, "src", "Meezan.Infrastructure", "Persistence", "Sql", "Ddl", "meezan.sql");
            if (File.Exists(file)) return file;
        }

        throw new FileNotFoundException("meezan.sql");
    }
}
