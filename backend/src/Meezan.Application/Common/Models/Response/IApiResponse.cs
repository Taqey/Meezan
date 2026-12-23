using Meezan.Application.Common.Results;

namespace Meezan.Application.Common.Models.Response;

public interface IApiResponse
{
    bool IsSuccess { get; }
    string Message { get; }
    ErrorType? ErrorType { get; }
    string? Code { get; }
}
