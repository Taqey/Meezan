namespace Meezan.Application.V1.Contracts.Admin;

public sealed record ReportFileDto(string Source, bool Exists, DateTime? UploadedAt, long? Size);
