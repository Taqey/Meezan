using System.Net;
using System.Net.Http.Headers;
using Meezan.Application.Common.Interfaces.Files;
using Meezan.Application.Features.Statements.Common.Dtos;
using Meezan.Infrastructure.Persistence.Mongo;
using Meezan.Infrastructure.Persistence.Mongo.Documents;
using MongoDB.Driver;

namespace Meezan.Infrastructure.Files;

/// <summary>Stores financial statement files in Cloudflare R2 (S3-compatible) with metadata in MongoDB.</summary>
public sealed class R2FinancialStatementStore(
    HttpClient httpClient,
    R2Options options,
    MeezanMongoContext mongo,
    TimeProvider? timeProvider = null) : IFinancialStatementStore
{
    private static readonly TimeSpan DefaultPresignedExpiry = TimeSpan.FromMinutes(15);
    private readonly TimeProvider _time = timeProvider ?? TimeProvider.System;

    public static string BuildObjectKey(
        string ticker,
        int year,
        string quarter,
        string statementType,
        string id,
        string extension)
    {
        var cleanTicker = ticker.Trim().ToUpperInvariant();
        var cleanQuarter = quarter.Trim().ToUpperInvariant();
        var cleanType = statementType.Trim();
        var cleanExt = string.IsNullOrWhiteSpace(extension)
            ? string.Empty
            : extension.StartsWith('.') ? extension.ToLowerInvariant() : "." + extension.ToLowerInvariant();

        return $"statements/{cleanTicker}/{year}/{cleanQuarter}_{cleanType}_{id}{cleanExt}";
    }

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
        var normalizedContentType = string.IsNullOrWhiteSpace(contentType) ? "application/octet-stream" : contentType;
        var objectKey = BuildObjectKey(ticker, year, quarter, statementType, id, extension);

        using var buffer = new MemoryStream();
        await content.CopyToAsync(buffer, cancellationToken);
        var payload = buffer.ToArray();

        await PutObjectAsync(objectKey, payload, normalizedContentType, cancellationToken);

        var doc = new FinancialStatementDocument
        {
            Id = id,
            Ticker = ticker,
            Year = year,
            Quarter = quarter,
            StatementType = statementType,
            FileName = safeFileName,
            StoredRelativePath = objectKey,
            ContentType = normalizedContentType,
            FileSizeBytes = payload.LongLength,
            Status = "PendingExtraction",
            UploadedAt = uploadedAt,
            UploadedBy = uploadedBy,
        };

        try
        {
            await mongo.FinancialStatements.InsertOneAsync(doc, cancellationToken: cancellationToken);
        }
        catch
        {
            await TryDeleteObjectQuietlyAsync(objectKey, CancellationToken.None);
            throw;
        }

        return ToDto(doc);
    }

    public async Task<bool> DeleteAsync(string id, CancellationToken cancellationToken = default)
    {
        var doc = await mongo.FinancialStatements.FindOneAndDeleteAsync(x => x.Id == id, cancellationToken: cancellationToken);
        if (doc is null) return false;

        await DeleteObjectAsync(doc.StoredRelativePath, cancellationToken);
        return true;
    }

    public async Task<FinancialStatementFileDto?> OpenReadAsync(string id, CancellationToken cancellationToken = default)
    {
        var doc = await mongo.FinancialStatements
            .Find(x => x.Id == id)
            .FirstOrDefaultAsync(cancellationToken);
        if (doc is null) return null;

        var stream = await GetObjectAsync(doc.StoredRelativePath, cancellationToken);
        if (stream is null) return null;

        var contentType = string.IsNullOrWhiteSpace(doc.ContentType) ? "application/octet-stream" : doc.ContentType;
        return new FinancialStatementFileDto(stream, contentType, doc.FileName);
    }

    public Uri CreateDownloadUrl(string objectKey, TimeSpan? expiresIn = null) =>
        AwsSigV4Signer.CreatePresignedGetUrl(
            options.BuildObjectUri(objectKey),
            options.AccessKeyId,
            options.SecretAccessKey,
            _time.GetUtcNow(),
            expiresIn ?? DefaultPresignedExpiry);

    public async Task PutObjectAsync(
        string objectKey,
        byte[] payload,
        string contentType,
        CancellationToken cancellationToken = default)
    {
        var uri = options.BuildObjectUri(objectKey);
        using var request = new HttpRequestMessage(HttpMethod.Put, uri)
        {
            Content = new ByteArrayContent(payload),
        };
        request.Content.Headers.ContentType = MediaTypeHeaderValue.Parse(
            string.IsNullOrWhiteSpace(contentType) ? "application/octet-stream" : contentType);

        AwsSigV4Signer.SignRequest(request, options.AccessKeyId, options.SecretAccessKey, payload, _time.GetUtcNow());

        using var response = await httpClient.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteObjectAsync(string objectKey, CancellationToken cancellationToken = default)
    {
        var uri = options.BuildObjectUri(objectKey);
        using var request = new HttpRequestMessage(HttpMethod.Delete, uri);

        AwsSigV4Signer.SignRequest(request, options.AccessKeyId, options.SecretAccessKey, ReadOnlySpan<byte>.Empty, _time.GetUtcNow());

        using var response = await httpClient.SendAsync(request, cancellationToken);
        if (response.StatusCode == HttpStatusCode.NotFound)
            return;

        response.EnsureSuccessStatusCode();
    }

    public async Task<Stream?> GetObjectAsync(string objectKey, CancellationToken cancellationToken = default)
    {
        var uri = options.BuildObjectUri(objectKey);
        using var request = new HttpRequestMessage(HttpMethod.Get, uri);

        AwsSigV4Signer.SignRequest(request, options.AccessKeyId, options.SecretAccessKey, ReadOnlySpan<byte>.Empty, _time.GetUtcNow());

        using var response = await httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();
        var memory = new MemoryStream();
        await using var body = await response.Content.ReadAsStreamAsync(cancellationToken);
        await body.CopyToAsync(memory, cancellationToken);
        memory.Position = 0;
        return memory;
    }

    private async Task TryDeleteObjectQuietlyAsync(string objectKey, CancellationToken cancellationToken)
    {
        try
        {
            await DeleteObjectAsync(objectKey, cancellationToken);
        }
        catch
        {
            // Best-effort cleanup when MongoDB insert fails after R2 upload.
        }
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
