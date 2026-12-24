using FluentValidation;
using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Common.Results;

namespace Meezan.Application.Common.Behaviors;

/// <summary>Checks a request before its handler and answers with the first sentence that is wrong.</summary>
public sealed class ValidationBehavior<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators) : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        foreach (var validator in validators)
        {
            var result = await validator.ValidateAsync(request, cancellationToken);
            if (!result.IsValid) return ApiResponseFactory.CreateFailure<TResponse>(result.Errors[0].ErrorMessage, ErrorType.Validation);
        }

        return await next(cancellationToken);
    }
}
