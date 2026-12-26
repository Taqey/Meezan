namespace Meezan.Application.Features.Statements.Common.Dtos;

public sealed record FinancialStatementDto(
    string Id,
    string Ticker,
    int Year,
    string Quarter,
    string StatementType,
    string FileName,
    string ContentType,
    long FileSizeBytes,
    string Status,
    DateTime UploadedAt,
    string? UploadedBy);
