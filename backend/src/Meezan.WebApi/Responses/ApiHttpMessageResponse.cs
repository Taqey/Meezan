namespace Meezan.WebApi.Responses;

/// <summary>
/// Standard HTTP response envelope for message-only operations.
/// </summary>
public sealed record ApiHttpMessageResponse(string Message, string TraceId);
