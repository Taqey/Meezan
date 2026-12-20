using Meezan.Application.Common.Results;
using System.Reflection;

namespace Meezan.Application.Common.Models.Response;

public static class ApiResponseFactory
{
    public static TResponse CreateFailure<TResponse>(string message, ErrorType errorType = ErrorType.Validation)
    {
        var type = typeof(TResponse);
        if (type == typeof(ApiResponse))
        {
            return (TResponse)(object)ApiResponse.Failure(message, errorType);
        }

        if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(ApiResponse<>))
        {
            var failureMethod = type.GetMethod(
                nameof(ApiResponse<object>.Failure),
                BindingFlags.Public | BindingFlags.Static,
                binder: null,
                types: new[] { typeof(string), typeof(ErrorType) },
                modifiers: null);

            if (failureMethod is not null)
            {
                return (TResponse)failureMethod.Invoke(null, new object[] { message, errorType })!;
            }
        }

        throw new InvalidOperationException($"Unsupported ApiResponse type '{type.FullName}'.");
    }
}
