using Dapper;
using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Interfaces.Repositories.Market;
using Meezan.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Meezan.Infrastructure.Persistence.Repositories.Market;

public class MarketSnapshotRepository : IMarketSnapshotRepository
{
    private readonly ApplicationDbContext _context;
    private readonly ISqlConnectionFactory? _sqlFactory;

    public MarketSnapshotRepository(ApplicationDbContext context, ISqlConnectionFactory? sqlFactory = null)
    {
        _context = context;
        _sqlFactory = sqlFactory;
    }

    public async Task<List<MarketIndexSnapshot>> GetLatestAsync(CancellationToken cancellationToken = default)
    {
        if (_sqlFactory is not null)
        {
            using var conn = await _sqlFactory.CreateOpenConnectionAsync(cancellationToken);
            const string sql = """
                SELECT Id, Kind, Code, MubasherCode, Value, Change, ChangePct, SourceDateText, Source, FetchedAt
                FROM MarketIndexSnapshots
                ORDER BY Kind, Code
                """;
            var rows = await conn.QueryAsync<MarketIndexSnapshot>(new CommandDefinition(sql, cancellationToken: cancellationToken));
            return rows.AsList();
        }

        return await _context.MarketIndexSnapshots
            .AsNoTracking()
            .OrderBy(s => s.Kind)
            .ThenBy(s => s.Code)
            .ToListAsync(cancellationToken);
    }

    public async Task UpsertAsync(MarketIndexSnapshot snapshot, CancellationToken cancellationToken = default)
    {
        var existing = await _context.MarketIndexSnapshots
            .FirstOrDefaultAsync(s => s.Kind == snapshot.Kind && s.Code == snapshot.Code, cancellationToken);
        if (existing == null)
        {
            await _context.MarketIndexSnapshots.AddAsync(snapshot, cancellationToken);
        }
        else
        {
            existing.MubasherCode = snapshot.MubasherCode;
            existing.Value = snapshot.Value;
            existing.Change = snapshot.Change;
            existing.ChangePct = snapshot.ChangePct;
            existing.SourceDateText = snapshot.SourceDateText;
            existing.Source = snapshot.Source;
            existing.FetchedAt = snapshot.FetchedAt;
        }
        await _context.SaveChangesAsync(cancellationToken);
    }
}
