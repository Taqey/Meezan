using MediatR;
using Meezan.Application.Common.Results;

namespace Meezan.Application.Abstractions.Messaging;

public interface IQuery<TResponse> : IRequest<Result<TResponse>>;
