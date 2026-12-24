using Meezan.Application.Common.Results;

namespace Meezan.Application.Common.Models.Response;

public sealed class ApiResponse : IApiResponse
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; } = string.Empty;
    public ErrorType? ErrorType { get; set; }

    /// <summary>A stable key the client can act on, next to the sentence.</summary>
    public string? Code { get; set; }

    public static ApiResponse Success(string message = "")
        => new() { IsSuccess = true, Message = message };

    public static ApiResponse Failure(string message)
        => new() { IsSuccess = false, Message = message, ErrorType = Results.ErrorType.Validation };

    public static ApiResponse Failure(string message, ErrorType errorType)
        => new() { IsSuccess = false, Message = message, ErrorType = errorType };

    /// <summary>A refusal the app acts on by its code.</summary>
    public static ApiResponse Refused(string message, string code)
        => new() { IsSuccess = false, Message = message, ErrorType = Results.ErrorType.Validation, Code = code };

    public static ApiResponse NotFound(string message)
        => Failure(message, Results.ErrorType.NotFound);

    public static ApiResponse Conflict(string message)
        => Failure(message, Results.ErrorType.Conflict);

    public static ApiResponse Unauthorized(string message)
        => Failure(message, Results.ErrorType.Unauthorized);

    public static ApiResponse Forbidden(string message)
        => Failure(message, Results.ErrorType.Forbidden);
}
