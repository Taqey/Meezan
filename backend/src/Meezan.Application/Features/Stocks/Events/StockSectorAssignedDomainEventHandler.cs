using MediatR;
using Meezan.Application.Common.Events;
using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Domain.Events;

namespace Meezan.Application.Features.Stocks.Events;

public sealed class StockSectorAssignedDomainEventHandler : INotificationHandler<DomainEventNotification>
{
    private readonly IIndexStaticCache _indexStaticCache;

    public StockSectorAssignedDomainEventHandler(IIndexStaticCache indexStaticCache)
    {
        _indexStaticCache = indexStaticCache;
    }

    public async Task Handle(DomainEventNotification notification, CancellationToken cancellationToken)
    {
        if (notification.DomainEvent is not StockSectorAssignedDomainEvent)
            return;

        await _indexStaticCache.InvalidateAsync(null, cancellationToken);
    }
}
