using Meezan.Application.V1.Common.Text;
using Meezan.WebApi.Contracts.Common;

namespace Meezan.WebApi.HostingV1;

/// <summary>Answers that no controller wrote: missing sign-in, unknown route, too many requests, a crash.</summary>
public static class ErrorReplies
{
    public static Task WriteAsync(HttpContext http, int status)
    {
        if (http.Response.HasStarted) return Task.CompletedTask;
        http.Response.StatusCode = status;
        return http.Response.WriteAsJsonAsync(Of(http, status), http.RequestAborted);
    }

    public static ApiErrorResponse Of(HttpContext http, int status) => new(Sentence(status), http.TraceIdentifier);

    private static string Sentence(int status) => status switch
    {
        StatusCodes.Status401Unauthorized => Messages.SignInFirst,
        StatusCodes.Status403Forbidden => Messages.NotAllowed,
        StatusCodes.Status404NotFound => Messages.NotFound,
        StatusCodes.Status409Conflict => Messages.ChangedMeanwhile,
        StatusCodes.Status429TooManyRequests => Messages.TooManyRequests,
        >= 500 => Messages.ServerError,
        _ => Messages.InvalidRequest,
    };
}
