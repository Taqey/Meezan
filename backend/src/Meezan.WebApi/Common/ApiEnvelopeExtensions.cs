using Meezan.Application.Common.Models.Response;
using Meezan.Application.Common.Results;
using Meezan.WebApi.Contracts.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Meezan.WebApi.Common;

/// <summary>
/// Maps application <see cref="Error"/> values to standard <see cref="ApiErrorResponse"/> HTTP action results.
/// </summary>
public static class ApiEnvelopeExtensions
{
    public static ActionResult ToErrorActionResult(this IApiResponse response, string traceId)
    {
        var message = string.IsNullOrWhiteSpace(response.Message) ? "Request failed." : response.Message;

        return response.ErrorType switch
        {
            ErrorType.NotFound => new NotFoundObjectResult(new ApiErrorResponse(message, traceId)),
            ErrorType.Conflict => new ConflictObjectResult(new ApiErrorResponse(message, traceId)),
            ErrorType.Unauthorized => new UnauthorizedObjectResult(new ApiErrorResponse(message, traceId)),
            ErrorType.Forbidden => new ObjectResult(new ApiErrorResponse(message, traceId))
            {
                StatusCode = StatusCodes.Status403Forbidden
            },
            ErrorType.Failure => new ObjectResult(new ApiErrorResponse(
                string.IsNullOrWhiteSpace(response.Message) ? "An unexpected error occurred." : response.Message,
                traceId))
            {
                StatusCode = StatusCodes.Status500InternalServerError
            },
            _ => new BadRequestObjectResult(new ApiErrorResponse(message, traceId))
        };
    }

    public static ActionResult ToErrorActionResult(this Error error, string traceId)
    {
        var message = string.IsNullOrWhiteSpace(error.Message) ? "Request failed." : error.Message;

        return error.Type switch
        {
            ErrorType.Validation => new BadRequestObjectResult(new ApiErrorResponse(message, traceId)),
            ErrorType.NotFound => new NotFoundObjectResult(new ApiErrorResponse(message, traceId)),
            ErrorType.Conflict => new ConflictObjectResult(new ApiErrorResponse(message, traceId)),
            ErrorType.Unauthorized => new UnauthorizedObjectResult(new ApiErrorResponse(message, traceId)),
            ErrorType.Forbidden => new ObjectResult(new ApiErrorResponse(message, traceId))
            {
                StatusCode = StatusCodes.Status403Forbidden
            },
            _ => new ObjectResult(new ApiErrorResponse(
                string.IsNullOrWhiteSpace(error.Message) ? "An unexpected error occurred." : error.Message,
                traceId))
            {
                StatusCode = StatusCodes.Status500InternalServerError
            }
        };
    }
}
