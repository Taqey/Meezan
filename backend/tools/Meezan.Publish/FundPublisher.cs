using Meezan.Application.Common.Interfaces.Caching;
using Microsoft.Data.SqlClient;
using MongoDB.Bson;
using MongoDB.Driver;
using System.Text.Json;

namespace Meezan.Publish;

/// <summary>An owner's decision about one fund, taken to the server. A fund the server does not have is added, without prices. Categories are matched by slug, never by id.</summary>
internal sealed class FundPublisher(SqlConnection from, string targetSql, IMongoDatabase fromMongo, IMongoDatabase toMongo)
{
    private const string Update = """
        DECLARE @fund int = (SELECT Id FROM market.Funds WHERE Code = @code), @category int = (SELECT Id FROM market.FundCategories WHERE Slug = @slug);
        IF @fund IS NULL
        BEGIN
            INSERT market.Funds (Code, OfficialNameAr, OfficialNameEn, DisplayName, DisplayNameEn, AssetManagerId, Logo, Currency, IsShariah, RiskLevel, ManagementFeePct, MinimumAr, MinimumEn, InceptionOn, IsActive)
            SELECT @code, @officialAr, @officialEn, @displayAr, @displayEn, Id, @logo, @currency, @shariah, @risk, @fee, @minimumAr, @minimumEn, @inception, @active FROM market.AssetManagers WHERE Code = @manager;
            SET @fund = (SELECT Id FROM market.Funds WHERE Code = @code);
        END;
        IF @fund IS NULL OR @category IS NULL THROW 50001, 'The fund, its manager or its category is not on the server.', 1;
        UPDATE market.Funds SET IsActive = @active WHERE Id = @fund;
        UPDATE market.FundCategoryAssignments SET FundCategoryId = @category, Origin = @origin, AssignedAt = SYSUTCDATETIME() WHERE FundId = @fund;
        IF @@ROWCOUNT = 0 INSERT market.FundCategoryAssignments (FundId, FundCategoryId, Origin, AssignedAt) VALUES (@fund, @category, @origin, SYSUTCDATETIME());
        INSERT app.OutboxMessages (Type, Payload, OccurredAt, Attempts, AvailableAt) VALUES (N'cache.tags-changed', @tags, SYSUTCDATETIME(), 0, SYSUTCDATETIME());
        """;

    public async Task RunAsync(string code, bool write, TextWriter output, CancellationToken cancellationToken)
    {
        await using var read = new SqlCommand("SELECT f.IsActive, c.Slug, a.Origin, f.OfficialNameAr, f.OfficialNameEn, f.DisplayName, f.DisplayNameEn, f.Logo, f.Currency, f.IsShariah, f.RiskLevel, f.ManagementFeePct, f.MinimumAr, f.MinimumEn, f.InceptionOn, m.Code FROM market.Funds f JOIN market.AssetManagers m ON m.Id = f.AssetManagerId JOIN market.FundCategoryAssignments a ON a.FundId = f.Id JOIN market.FundCategories c ON c.Id = a.FundCategoryId WHERE f.Code = @code", from);
        read.Parameters.AddWithValue("@code", code);
        await using var row = await read.ExecuteReaderAsync(cancellationToken);
        if (!await row.ReadAsync(cancellationToken)) throw new InvalidOperationException($"{code} has no category here.");
        var (active, slug, origin) = (row.GetBoolean(0), row.GetString(1), row.GetString(2));
        string[] own = ["@officialAr", "@officialEn", "@displayAr", "@displayEn", "@logo", "@currency", "@shariah", "@risk", "@fee", "@minimumAr", "@minimumEn", "@inception", "@manager"];
        var values = own.Select((name, i) => new SqlParameter(name, row.GetValue(i + 3))).ToArray();
        output.WriteLine($"{code}: shown {active}, {slug}.");
        if (!write) return;

        var byId = Builders<BsonDocument>.Filter.Eq("_id", code);
        var details = await fromMongo.GetCollection<BsonDocument>("fund_details").Find(byId).FirstOrDefaultAsync(cancellationToken) ?? throw new InvalidOperationException($"{code} has no details here.");
        await using var to = new SqlConnection(targetSql);
        await to.OpenAsync(cancellationToken);
        await using var transaction = (SqlTransaction)await to.BeginTransactionAsync(cancellationToken);
        await using var update = new SqlCommand(Update, to, transaction);
        update.Parameters.AddRange(values);
        update.Parameters.AddWithValue("@code", code);
        update.Parameters.AddWithValue("@slug", slug);
        update.Parameters.AddWithValue("@origin", origin);
        update.Parameters.AddWithValue("@active", active);
        update.Parameters.AddWithValue("@tags", JsonSerializer.Serialize(new { Tags = new[] { CacheTags.Funds, CacheTags.Fund(code) } }));
        await update.ExecuteNonQueryAsync(cancellationToken);
        await toMongo.GetCollection<BsonDocument>("fund_details").ReplaceOneAsync(byId, details, new ReplaceOptions { IsUpsert = true }, cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        output.WriteLine("Done.");
    }
}
