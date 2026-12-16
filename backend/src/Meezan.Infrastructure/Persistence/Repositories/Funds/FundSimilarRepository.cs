using Meezan.Application.Common.Interfaces.Repositories.Funds;
using Meezan.Domain.Entities;
using Meezan.Infrastructure.NoSql;
using Microsoft.EntityFrameworkCore;
using MongoDB.Driver;

namespace Meezan.Infrastructure.Persistence.Repositories.Funds;

public class FundSimilarRepository : IFundSimilarRepository
{
    private readonly ApplicationDbContext _context;
    private readonly MongoDbContext _mongo;

    public FundSimilarRepository(ApplicationDbContext context, MongoDbContext mongo)
    {
        _context = context;
        _mongo = mongo;
    }

    public async Task<List<FundSimilar>> GetByFundIdAsync(int fundId, CancellationToken cancellationToken = default)
    {
        var col = _mongo.FundSimilars;
        if (col is null) return new();

        var docs = await col.Find(x => x.FundId == fundId).ToListAsync(cancellationToken);
        if (docs.Count == 0) return new();

        var similarIds = docs.Select(d => d.SimilarFundId).Distinct().ToList();
        var fundsById = await _context.Funds
            .AsNoTracking()
            .Where(f => similarIds.Contains(f.Id))
            .ToDictionaryAsync(f => f.Id, cancellationToken);

        return docs.Select(d => new FundSimilar
        {
            FundId = d.FundId,
            SimilarFundId = d.SimilarFundId,
            CreatedAt = d.CreatedAt,
            SimilarFund = fundsById.GetValueOrDefault(d.SimilarFundId)!
        }).ToList();
    }

    public async Task<List<(int FundId, int SimilarFundId)>> GetAllSimilarLinksAsync(CancellationToken cancellationToken = default)
    {
        var col = _mongo.FundSimilars;
        if (col is null) return new();

        var docs = await col.Find(FilterDefinition<Meezan.Infrastructure.NoSql.Documents.FundSimilarDoc>.Empty).ToListAsync(cancellationToken);
        return docs.Select(d => (d.FundId, d.SimilarFundId)).ToList();
    }

    public async Task AddRangeAsync(IEnumerable<FundSimilar> similars, CancellationToken cancellationToken = default)
    {
        var col = _mongo.FundSimilars;
        if (col is null) return;

        var docs = similars.Select(s => new Meezan.Infrastructure.NoSql.Documents.FundSimilarDoc
        {
            FundId = s.FundId,
            SimilarFundId = s.SimilarFundId,
            CreatedAt = DateTime.SpecifyKind(s.CreatedAt == default ? DateTime.UtcNow : s.CreatedAt, DateTimeKind.Utc)
        }).ToList();

        if (docs.Count > 0)
            await col.InsertManyAsync(docs, cancellationToken: cancellationToken);
    }

    public void ClearByFundId(int fundId)
    {
        var col = _mongo.FundSimilars;
        if (col is null) return;
        col.DeleteMany(x => x.FundId == fundId);
    }
}
