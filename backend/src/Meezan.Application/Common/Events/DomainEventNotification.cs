using MediatR;
using Meezan.Domain.Primitives;

namespace Meezan.Application.Common.Events;

public sealed record DomainEventNotification(IDomainEvent DomainEvent) : INotification;
