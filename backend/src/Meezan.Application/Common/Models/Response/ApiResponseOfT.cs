using Meezan.Application.Common.Results;

namespace Meezan.Application.Common.Models.Response;

public sealed class ApiResponse<T> : IApiResponse
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }
    public ErrorType? ErrorType { get; set; }

    /// <summary>A stable key the client can act on, next to the sentence.</summary>
    public string? Code { get; set; }

    public static ApiResponse<T> Success(T data, string message = "")
        => new() { IsSuccess = true, Message = message, Data = data };

    public static ApiResponse<T> Failure(string message)
        => new() { IsSuccess = false, Message = message, Data = default, ErrorType = Results.ErrorType.Validation };

    public static ApiResponse<T> Failure(string message, ErrorType errorType)
        => new() { IsSuccess = false, Message = message, Data = default, ErrorType = errorType };

    /// <summary>A refusal the app acts on by its code.</summary>
    public static ApiResponse<T> Refused(string message, string code)
        => new() { IsSuccess = false, Message = message, ErrorType = Results.ErrorType.Validation, Code = code };

    public static ApiResponse<T> NotFound(string message)
        => Failure(message, Results.ErrorType.NotFound);

    public static ApiResponse<T> Conflict(string message)
        => Failure(message, Results.ErrorType.Conflict);

    public static ApiResponse<T> Unauthorized(string message)
        => Failure(message, Results.ErrorType.Unauthorized);

    public static ApiResponse<T> Forbidden(string message)
        => Failure(message, Results.ErrorType.Forbidden);
}
