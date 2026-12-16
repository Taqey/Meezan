using MediatR;
using Meezan.Application.Common.Results;

namespace Meezan.Application.Abstractions.Messaging;

public interface ICommandHandler<in TCommand> : IRequestHandler<TCommand, Result>
    where TCommand : ICommand;
