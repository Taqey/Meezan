

namespace Meezan.Application.Common.Interfaces.Repositories.Funds;

/// <summary>
/// Aggregate of the fund-sync role interfaces, implemented by a single infrastructure class.
/// Consumers should depend on the narrowest role interface they actually use.
/// </summary>
public interface IFundSyncService :
    IFundCatalogSyncService,
    IFundPriceSyncService,
    IFundSyncRunHistory,
    IFundLogoBackfillService,
    IFundHistoricalImportService,
    IFundCompareChartService;
