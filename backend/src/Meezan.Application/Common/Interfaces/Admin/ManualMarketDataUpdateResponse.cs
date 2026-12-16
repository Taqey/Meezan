namespace Meezan.Application.Common.Interfaces.Admin;

public sealed record ManualMarketDataUpdateResponse(
    string Ticker,
    bool LiveUpdated,
    bool SlowUpdated,
    DateTime FetchedAt,
    DateTime? SlowDataFetchedAt,
    decimal? FairValue = null);
