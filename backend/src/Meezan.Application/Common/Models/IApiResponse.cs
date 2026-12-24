namespace Meezan.Application.Common.Models;

public interface IApiResponse
{
    bool IsSuccess { get; }
    string Message { get; }
    ErrorType? ErrorType { get; }
    string? Code { get; }
}
