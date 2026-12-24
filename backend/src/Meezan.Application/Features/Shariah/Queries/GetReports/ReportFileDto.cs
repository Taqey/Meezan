namespace Meezan.Application.Features.Shariah.Queries.GetReports;

public sealed record ReportFileDto(string Source, bool Exists, DateTime? UploadedAt, long? Size);
