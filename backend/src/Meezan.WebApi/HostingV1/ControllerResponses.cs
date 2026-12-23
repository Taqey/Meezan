using Meezan.Application.Common.Models.Response;
using Meezan.Application.Common.Results;
using Meezan.WebApi.Contracts.Common;
using Microsoft.AspNetCore.Mvc;

namespace Meezan.WebApi.HostingV1;

/// <summary>Use case results as HTTP answers in the one envelope.</summary>
public static class ControllerResponses
{
    public static ActionResult<ApiHttpResponse<T>> Reply<T>(this ControllerBase controller, ApiResponse<T> response, ILogger logger) =>
        response.IsSuccess ? controller.Ok(new ApiHttpResponse<T>(response.Message, controller.TraceId(), response.Data)) : controller.Refuse(response, logger);

    public static ActionResult<ApiHttpMessageResponse> Reply(this ControllerBase controller, ApiResponse response, ILogger logger) =>
        response.IsSuccess ? controller.Ok(new ApiHttpMessageResponse(response.Message, controller.TraceId())) : controller.Refuse(response, logger);

    public static ActionResult Refuse(this ControllerBase controller, IApiResponse response, ILogger logger)
    {
        var status = Status(response.ErrorType);
        logger.LogWarning("Refused with {Status}, code {Code}, trace {TraceId}", status, response.Code, controller.TraceId());
        return controller.StatusCode(status, new ApiErrorResponse(response.Message, controller.TraceId(), response.Code));
    }

    private static string TraceId(this ControllerBase controller) => controller.HttpContext.TraceIdentifier;

    private static int Status(ErrorType? type) => type switch
    {
        ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
        ErrorType.Forbidden => StatusCodes.Status403Forbidden,
        ErrorType.NotFound => StatusCodes.Status404NotFound,
        ErrorType.Conflict => StatusCodes.Status409Conflict,
        ErrorType.Unprocessable => StatusCodes.Status422UnprocessableEntity,
        ErrorType.TooManyRequests => StatusCodes.Status429TooManyRequests,
        ErrorType.Failure => StatusCodes.Status500InternalServerError,
        _ => StatusCodes.Status400BadRequest,
    };
}
