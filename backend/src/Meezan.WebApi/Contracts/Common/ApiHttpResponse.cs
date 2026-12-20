namespace Meezan.WebApi.Contracts.Common;

public sealed record ApiHttpResponse<T>(string Message, string TraceId, T? Data);
