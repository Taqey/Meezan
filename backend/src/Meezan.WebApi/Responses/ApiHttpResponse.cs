namespace Meezan.WebApi.Responses;

public sealed record ApiHttpResponse<T>(string Message, string TraceId, T? Data);
