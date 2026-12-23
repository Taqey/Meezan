namespace Meezan.WebApi.Contracts.Common;

public sealed record ApiErrorResponse(string Message, string TraceId, string? Code = null);
