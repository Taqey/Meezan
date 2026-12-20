using FluentValidation;
using Meezan.Application.Common.Interfaces.Persistence;
using System.Net;
using System.Text.Json;

namespace Meezan.WebApi.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;
    private readonly IPersistenceExceptionDetector _persistenceExceptionDetector;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger,
        IPersistenceExceptionDetector persistenceExceptionDetector)
    {
        _next = next;
        _logger = logger;
        _persistenceExceptionDetector = persistenceExceptionDetector;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An unhandled exception occurred: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex, _persistenceExceptionDetector);
        }
    }

    private static Task HandleExceptionAsync(
        HttpContext context,
        Exception exception,
        IPersistenceExceptionDetector persistenceExceptionDetector)
    {
        var code = HttpStatusCode.InternalServerError;
        object response;

        switch (exception)
        {
            case Meezan.Application.Common.Exceptions.ApplicationExceptionBase appEx:
                code = appEx.StatusCode;
                response = appEx.Payload ?? new
                {
                    status = (int)code,
                    title = code.ToString(),
                    message = appEx.Message
                };
                break;

            case ValidationException validationEx:
                code = HttpStatusCode.BadRequest;
                response = new
                {
                    status = (int)code,
                    title = "Validation Error",
                    errors = validationEx.Errors.Select(e => new { field = e.PropertyName, message = e.ErrorMessage })
                };
                break;

            case KeyNotFoundException keyNotFoundEx:
                code = HttpStatusCode.NotFound;
                response = new
                {
                    status = (int)code,
                    title = "Not Found",
                    message = keyNotFoundEx.Message
                };
                break;

            case ArgumentException argEx:
                code = HttpStatusCode.BadRequest;
                response = new
                {
                    status = (int)code,
                    title = "Invalid Request",
                    message = argEx.Message
                };
                break;

            case var _ when persistenceExceptionDetector.IsDatabaseUpdateException(exception):
                code = HttpStatusCode.InternalServerError;
                response = new
                {
                    status = (int)code,
                    title = "Database Update Error",
                    message = "A database error occurred."
                };
                break;

            default:
                code = HttpStatusCode.InternalServerError;
                response = new
                {
                    status = (int)code,
                    title = "Server Error",
                    message = "An unexpected error occurred."
                };
                break;
        }

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)code;

        var json = JsonSerializer.Serialize(response, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        return context.Response.WriteAsync(json);
    }
}
