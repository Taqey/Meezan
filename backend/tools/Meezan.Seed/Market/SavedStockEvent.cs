using Meezan.Application.Common.Models;

namespace Meezan.Seed.Market;

internal sealed record SavedStockEvent(StockEvent Event, DateTime SeenAt);
