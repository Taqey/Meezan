using MediatR;
using Meezan.Application.Common.Results;

namespace Meezan.Application.Abstractions.Messaging;

public interface ICommand<TResponse> : IRequest<Result<TResponse>>;
