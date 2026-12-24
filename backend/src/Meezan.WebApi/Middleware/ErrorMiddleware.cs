using Meezan.Application.Common.Exceptions;
using Meezan.WebApi.Responses;

namespace Meezan.WebApi.Middleware;

/// <summary>Turns exceptions into the error envelope. Nothing from the exception reaches the client.</summary>
public sealed class ErrorMiddleware(RequestDelegate next, ILogger<ErrorMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext http)
    {
        try
        {
            await next(http);
        }
        catch (OperationCanceledException) when (http.RequestAborted.IsCancellationRequested)
        {
            // The caller left.
        }
        catch (Exception exception)
        {
            var status = Status(exception);
            if (status >= 500) logger.LogError("Request failed, trace {TraceId}: {Failure}", http.TraceIdentifier, FailureText.Of(exception));
            else logger.LogWarning("Request refused with {Status} after {Exception}, trace {TraceId}", status, exception.GetType().Name, http.TraceIdentifier);
            await ErrorReplies.WriteAsync(http, status);
        }
    }

    private static int Status(Exception exception) => exception switch
    {
        DuplicateRowException or StaleRowException => StatusCodes.Status409Conflict,
        UnauthorizedAccessException => StatusCodes.Status401Unauthorized,
        BadHttpRequestException bad => bad.StatusCode,
        _ => StatusCodes.Status500InternalServerError,
    };
}
