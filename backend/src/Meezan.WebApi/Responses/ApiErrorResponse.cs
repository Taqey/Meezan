namespace Meezan.WebApi.Responses;

public sealed record ApiErrorResponse(string Message, string TraceId, string? Code = null);
