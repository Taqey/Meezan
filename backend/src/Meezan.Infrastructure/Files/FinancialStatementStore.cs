using Meezan.Application.Common.Interfaces.Files;
using Meezan.Application.Features.Statements.Common.Dtos;
using Meezan.Infrastructure.Persistence.Mongo;
using Meezan.Infrastructure.Persistence.Mongo.Documents;
using MongoDB.Driver;

namespace Meezan.Infrastructure.Files;

internal sealed class FinancialStatementStore(string folder, MeezanMongoContext mongo) : IFinancialStatementStore
{
    public async Task<IReadOnlyList<FinancialStatementDto>> ListAsync(
        string? ticker,
        int? year,
        string? quarter,
        string? statementType,
        CancellationToken cancellationToken = default)
    {
        var filters = new List<FilterDefinition<FinancialStatementDocument>>();
        var builder = Builders<FinancialStatementDocument>.Filter;
        if (!string.IsNullOrWhiteSpace(ticker))
            filters.Add(builder.Eq(x => x.Ticker, ticker.Trim().ToUpperInvariant()));
        if (year is { } y)
            filters.Add(builder.Eq(x => x.Year, y));
        if (!string.IsNullOrWhiteSpace(quarter))
            filters.Add(builder.Eq(x => x.Quarter, quarter.Trim().ToUpperInvariant()));
        if (!string.IsNullOrWhiteSpace(statementType))
            filters.Add(builder.Eq(x => x.StatementType, statementType.Trim()));

        var filter = filters.Count > 0 ? builder.And(filters) : builder.Empty;
        var docs = await mongo.FinancialStatements
            .Find(filter)
            .SortByDescending(x => x.UploadedAt)
            .Limit(200)
            .ToListAsync(cancellationToken);

        return [.. docs.Select(ToDto)];
    }

    public async Task<FinancialStatementDto> SaveAsync(
        string ticker,
        int year,
        string quarter,
        string statementType,
        string fileName,
        string contentType,
        Stream content,
        string? uploadedBy,
        DateTime uploadedAt,
        CancellationToken cancellationToken = default)
    {
        var id = Guid.NewGuid().ToString("N");
        var extension = Path.GetExtension(fileName).ToLowerInvariant();
        var safeFileName = Path.GetFileName(fileName);
        var tickerDir = Path.Combine(folder, ticker);
        Directory.CreateDirectory(tickerDir);

        var storedName = $"{year}-{quarter}-{statementType}-{id}{extension}";
        var fullPath = Path.Combine(tickerDir, storedName);
        var temporary = Path.Combine(tickerDir, Path.GetRandomFileName());

        long sizeBytes;
        try
        {
            await using (var target = File.Create(temporary))
            {
                await content.CopyToAsync(target, cancellationToken);
                sizeBytes = target.Length;
            }

            File.Move(temporary, fullPath, overwrite: true);
        }
        finally
        {
            if (File.Exists(temporary)) File.Delete(temporary);
        }

        var doc = new FinancialStatementDocument
        {
            Id = id,
            Ticker = ticker,
            Year = year,
            Quarter = quarter,
            StatementType = statementType,
            FileName = safeFileName,
            StoredRelativePath = Path.Combine(ticker, storedName),
            ContentType = contentType,
            FileSizeBytes = sizeBytes,
            Status = "PendingExtraction",
            UploadedAt = uploadedAt,
            UploadedBy = uploadedBy,
        };

        await mongo.FinancialStatements.InsertOneAsync(doc, cancellationToken: cancellationToken);
        return ToDto(doc);
    }

    public async Task<bool> DeleteAsync(string id, CancellationToken cancellationToken = default)
    {
        var doc = await mongo.FinancialStatements.FindOneAndDeleteAsync(x => x.Id == id, cancellationToken: cancellationToken);
        if (doc is null) return false;

        var fullPath = Path.Combine(folder, doc.StoredRelativePath);
        if (File.Exists(fullPath)) File.Delete(fullPath);
        return true;
    }

    public async Task<FinancialStatementFileDto?> OpenReadAsync(string id, CancellationToken cancellationToken = default)
    {
        var doc = await mongo.FinancialStatements
            .Find(x => x.Id == id)
            .FirstOrDefaultAsync(cancellationToken);
        if (doc is null) return null;

        var fullPath = Path.Combine(folder, doc.StoredRelativePath);
        if (!File.Exists(fullPath)) return null;

        var contentType = string.IsNullOrWhiteSpace(doc.ContentType) ? "application/octet-stream" : doc.ContentType;
        return new FinancialStatementFileDto(File.OpenRead(fullPath), contentType, doc.FileName);
    }

    private static FinancialStatementDto ToDto(FinancialStatementDocument doc) => new(
        doc.Id,
        doc.Ticker,
        doc.Year,
        doc.Quarter,
        doc.StatementType,
        doc.FileName,
        doc.ContentType,
        doc.FileSizeBytes,
        doc.Status,
        doc.UploadedAt,
        doc.UploadedBy);
}
