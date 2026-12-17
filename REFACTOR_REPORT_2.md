# SRP Refactoring Report (`refactor/srp`)

- **Branch:** `refactor/srp` (branched from `refactor/solid-pass` at `a7293f9`)
- **Date:** 2026-12-16
- **Local Config Safety Confirmation:**
  - `backend/src/Meezan.WebApi/appsettings.Development.json` points to `Server=db69223.public.databaseasp.net` (live SQL Server).
  - Zero `dotnet run`, `ef database update`, live scraping, or production API/DB actions were executed.

---

## 1. What Was Split and Why (Complete Commit Log on `refactor/srp`)

| Commit | Scope | What Was Split & Why |
| :--- | :--- | :--- |
| `b673a93` | Audit | Added [`SRP_AUDIT.md`](SRP_AUDIT.md) with safety check, baseline metrics, and ordered split plan. |
| `21d5cd6` | Frontend Logic | Split `web/src/lib/finance-engine.ts` (`609` lines) into 6 domain modules under `web/src/lib/finance/` (`types.ts`, `financial-plan.ts`, `financing-comparison.ts`, `real-estate-comparison.ts`, `inflation-goal.ts`, `portfolio-rebalance.ts`) with barrel re-export. |
| `0c1c62e` | Frontend Logic | Split `web/src/lib/fund-description.ts` (`814` lines) into 5 cohesive modules under `web/src/lib/fund-description/` (`types.ts`, `description-parser.ts`, `allocation-scenarios.ts`, `price-history-filter.ts`, `starta-matcher.ts`) with barrel re-export. |
| `c4bf87a` | Frontend Logic | Split `web/src/lib/fund-display.ts` (`610` lines) into 4 modules under `web/src/lib/fund-display/` (`entity-metadata.ts`, `type-classifier.ts`, `category-tree.ts`, `similar-funds.ts`) with barrel re-export. |
| `3051318` | Backend Excel | Extracted `ExcelHeaderDetector.cs` and `ExcelCellParser.cs` from `ExcelParserService.cs` (`495` lines) + added `4` unit tests in `ExcelHeaderDetectorTests.cs`. |
| `c75157a` | Backend Scraping | Extracted 5 nested DTOs (`SectorMedians`, `SectorPeerData`, `ScrapedMarketDataValues`, `FairValueMethodResult`, `FairValueResult`) and `SectorPeerMedianCalculator.cs` from `FairValueCalculator.cs` (`478` lines). |
| `66e1662` | Backend Shariah | Extracted 5 nested DTO/constant types (`OverallSource`, `RatioCheck`, `CriterionResult`, `VerdictResult`, `StoredDetails`) from `ShariahVerdictService.cs` (`446` lines) into single-type files. |
| `122c8bd` | Backend CQRS | Split 6 combined Command/Handler/Result files (`BackfillFundPriceHistoryCommand*`, `ImportFaisalOsoulOpinionsCommand`, `RecomputeVerdictsCommand`, `RefreshShariahDataCommand`, `SeedShariahMapCommand`) into single-type files. |
| `0302d2f` | Backend NoSQL | Extracted 6 nested MongoDB document classes from `MongoDbContext.cs` into `Meezan.Infrastructure/NoSql/Documents/*.cs`. |
| `fa4b2ed` | Backend WebApi | Extracted 21 nested request DTOs from 10 WebApi controllers into `Meezan.WebApi/Contracts/<Feature>/*.cs`. |
| `f83db1c` | Backend Identity/App | Split 16 multi-type files across `Meezan.Infrastructure/Identity/` (`6` files) and `Meezan.Application/Common/` (`10` files) into single-type files. |
| `917d350` | Frontend Stock Detail | Extracted `web/src/lib/stock-pivot.ts` (`computeClassicPivot`, `statusLabelAr`, types) + `3` unit tests in `web/src/lib/stock-pivot.test.ts` from `stocks/[ticker]/page.tsx`. |
| `f7e6969` | Frontend Visuals/Icons | Split `TechnicalVisuals.tsx` (`581` lines) into 4 diagram modules under `web/src/components/learn/visuals/` and `AnimatedIcons.tsx` (`691` lines) into 3 icon modules under `web/src/components/icons/` with barrel re-exports. |
| `8afee35` | Frontend Stock Detail | Extracted `StockFairValuePanel.tsx`, `StockShariahPanel.tsx`, and `StockMetricBox.tsx` from `stocks/[ticker]/page.tsx`. |
| `58f874a` | Frontend Fund Detail | Extracted `FundPolicySection.tsx`, `FundSimilarSection.tsx`, and `FundMetricBox.tsx` from `funds/[slug]/page.tsx`. |
| `7edb0ba` | Frontend Markets | Extracted `MarketsActiveFilterChips.tsx` and `MarketsInfiniteStatus.tsx` from `markets/page.tsx`. |
| `32e1da3` | Frontend Admin | Extracted `AdminStocksTab.tsx` and `AdminFundsTab.tsx` from `admin/page.tsx`. |
| `e6d70ca` | Frontend Tools | Split `tools/page.tsx` (`482` lines) into `PurificationTab.tsx`, `ShariahStandardsTab.tsx`, and `FavoritesTab.tsx`. |
| `85e8e43` | Backend Fund Sync | Extracted `FundSyncRunLease.cs` from `FundSyncService.cs` + added `3` unit tests in `FundSyncRunLeaseTests.cs`. |
| `23b4850` | Backend Fund Sync | Created `FundSyncRunHistoryService.cs` (`IFundSyncRunHistory`) and wired `FundLogoBackfillService`, `FundHistoricalImportService`, and `FundCompareChartService` directly in DI. |
| `23ade56` | Backend Fund Sync | Extracted `FundPriceSyncService.cs` (`IFundPriceSyncService`), moved `CheckNewFundsAsync` into `FundSyncService.cs` (`IFundCatalogSyncService`), removed `partial`, and deleted `FundSyncService.Prices.cs`. |
| `f1a00f0` | Frontend Markets | Decomposed `markets/page.tsx` (`1774` -> `557`) into `marketsNavPersistence.ts`, `markets-helpers.ts`, `markets-helpers.test.ts`, `useMarketsLiveQuotes.ts`, `useMarketsNavState.ts`, `useMarketsFundsTab.ts`, `useMarketsStocksTab.ts`, `useMarketsIndicesTab.ts`, `useMarketsSectorsTab.ts`, `FundComparatorBar.tsx`, and `MarketsTabHeader.tsx`. |
| `b05243a` | Frontend Markets | Split `MarketsIndicesSectorsView.tsx` into `MarketsIndicesTabSection.tsx` and `MarketsSectorsTabSection.tsx`, and removed pass-through wrappers. |
| `0c7c8bb` | Frontend Admin | Decomposed `admin/page.tsx` (`1116` -> `178`) into `AdminAuthGate.tsx`, `AdminSidebar.tsx`, `AdminKpiStrip.tsx`, `AdminOpsTab.tsx`, `admin-utils.test.ts`, and 5 domain hooks (`useAdminOps`, `useAdminStocks`, `useAdminFunds`, `useAdminSettings`, `useAdminLearn`). |
| `0d38477` | Backend Fund Sync | Decomposed `FundSyncService.cs` (`617` -> `279`) and `FundPriceSyncService.cs` (`772` -> `392`) into `FundCatalogUpsertHelper.cs` (+ `FundCatalogUpsertHelperTests.cs`), `FundPriceHistorySyncer.cs`, `FundAnalysisSyncer.cs`, `NewFundsDiscoveryService.cs`, `FundMissingPriceFetcher.cs`, and `FundPriceBackfillRunner.cs`. |
| `172a486` | Backend Sectors | Decomposed `SectorDailyService.cs` (`529` -> `267`) into `SectorDailyQuoteLoader.cs` and `SectorDailyQueryStore.cs` (+ `SectorDailyServiceTests.cs`). |
| `b577d19` | Frontend Assistant | Extracted `useAssistantProfile.ts`, `useAssistantCalculators.ts`, and `useAssistantRecommendations.ts` from `assistant/page.tsx` (`524` -> `248`). |
| `785bef5` | Frontend Tools | Decomposed `PortfolioOptimizer.tsx` (`605` -> `84`) into `usePortfolioOptimizerState.ts`, `OptimizerControlsBar.tsx`, `OptimizerAssetPicker.tsx`, and `OptimizerResultsView.tsx`. |
| `8462975` | Frontend Details/Tools | Decomposed `stocks/[ticker]/page.tsx` (`765` -> `72`), `funds/[slug]/page.tsx` (`733` -> `74`), and `tools/page.tsx` (`482` -> `106`) into `useStockDetailData.ts`, `StockDetailHeader.tsx`, `StockSupportResistanceCard.tsx`, `StockPreBuyChecklist.tsx`, `useFundDetailData.ts`, `FundDetailHeader.tsx`, `FundPerformanceChartCard.tsx`, and `useFavoriteTickers.ts`. |

---

## 2. Verification Results (Before vs. After)

| Check | Baseline (`a7293f9`) | Final (`8462975`) | Delta |
| :--- | :--- | :--- | :--- |
| `dotnet build Meezan.WebApi.csproj -c Release` | Exit `0` | Exit `0` | Clean (`0` errors) |
| `dotnet test Meezan.ArchitectureTests` | `7` passed, `0` failed | `7` passed, `0` failed | All architecture rules pass |
| `dotnet test Meezan.Infrastructure.Tests` | `458` passed, `51` failed (`509`) | `468` passed, `50` failed (`518`, `+9` new tests; `1` fewer pre-existing failure) | `+9` new unit tests pass (`ExcelHeaderDetectorTests` `4`, `FundSyncRunLeaseTests` `3`, `FundCatalogUpsertHelperTests` `1`, `SectorDailyServiceTests` `1`) |
| `cd web; npx tsc --noEmit` | Exit `0` | Exit `0` | Clean (`0` errors) |
| `cd web; npx vitest run` | `12` files, `81` tests passed | `15` files, `91` tests passed | `+10` new tests (`stock-pivot.test.ts` `3`, `markets-helpers.test.ts` `4`, `admin-utils.test.ts` `3`), `0` failed |
| `cd web; npm run lint` | `48` problems (`22` errors, `26` warnings) | `31` problems (`16` errors, `15` warnings) | Reduced by `6` errors and `11` warnings |
| `cd web; npm run build` | Exit `0` (`17/17` static pages) | Exit `0` (`17/17` static pages) | Clean |

---

## 3. Line Counts (Before vs. After)

| File | Before (`a7293f9`) | After (`HEAD`) | Notes |
| :--- | :---: | :---: | :--- |
| `web/src/lib/finance-engine.ts` | 609 | 6 | Barrel re-exporting 6 modules in `web/src/lib/finance/` |
| `web/src/lib/fund-description.ts` | 814 | 6 | Barrel re-exporting 5 modules in `web/src/lib/fund-description/` |
| `web/src/lib/fund-display.ts` | 610 | 8 | Barrel re-exporting 4 modules in `web/src/lib/fund-display/` |
| `web/src/components/AnimatedIcons.tsx` | 691 | 3 | Barrel re-exporting 3 modules in `web/src/components/icons/` |
| `web/src/components/learn/TechnicalVisuals.tsx` | 581 | 4 | Barrel re-exporting 4 modules in `web/src/components/learn/visuals/` |
| `web/src/app/tools/page.tsx` | 482 | 106 | Extracted `PurificationTab`, `ShariahStandardsTab`, `FavoritesTab`, and `useFavoriteTickers` |
| `web/src/app/markets/stocks/[ticker]/page.tsx` | 765 | 72 | Extracted `stock-pivot.ts`, `useStockDetailData`, `StockDetailHeader`, `StockSupportResistanceCard`, `StockPreBuyChecklist`, `StockFairValuePanel`, `StockShariahPanel`, `StockMetricBox` |
| `web/src/app/markets/funds/[slug]/page.tsx` | 733 | 74 | Extracted `useFundDetailData`, `FundDetailHeader`, `FundPerformanceChartCard`, `FundPolicySection`, `FundSimilarSection`, `FundMetricBox` |
| `web/src/app/markets/page.tsx` | 1774 | 562 | Extracted tab hooks (`useMarketsFundsTab`, `useMarketsStocksTab`, `useMarketsIndicesTab`, `useMarketsSectorsTab`, `useMarketsLiveQuotes`, `useMarketsNavState`), `MarketsTabHeader`, `FundComparatorBar`, `MarketsIndicesTabSection`, `MarketsSectorsTabSection`, `MarketsActiveFilterChips`, `MarketsInfiniteStatus` |
| `web/src/app/admin/page.tsx` | 1116 | 178 | Extracted `AdminAuthGate`, `AdminSidebar`, `AdminKpiStrip`, `AdminOpsTab`, `AdminStocksTab`, `AdminFundsTab`, and 5 hooks (`useAdminOps`, `useAdminStocks`, `useAdminFunds`, `useAdminSettings`, `useAdminLearn`) |
| `web/src/app/assistant/page.tsx` | 524 | 248 | Extracted `useAssistantProfile`, `useAssistantCalculators`, `useAssistantRecommendations` |
| `web/src/components/tools/PortfolioOptimizer.tsx` | 605 | 84 | Extracted `usePortfolioOptimizerState`, `OptimizerControlsBar`, `OptimizerAssetPicker`, `OptimizerResultsView` |
| `backend/.../ExcelParserService.cs` | 495 | 289 | Extracted `ExcelHeaderDetector`, `ExcelCellParser` |
| `backend/.../FairValueCalculator.cs` | 478 | 358 | Extracted 5 DTOs + `SectorPeerMedianCalculator` |
| `backend/.../ShariahVerdictService.cs` | 446 | 394 | Extracted 5 nested DTO/constant types |
| `backend/.../RefreshShariahDataCommand.cs` | 443 | 14 | Split Command, Result, and Handler into separate files |
| `backend/.../ImportFaisalOsoulOpinionsCommand.cs` | 376 | 37 | Split Command and Handler into separate files |
| `backend/.../SeedShariahMapCommand.cs` | 159 | 13 | Split Command, Result, and Handler into separate files |
| `backend/.../RecomputeVerdictsCommand.cs` | 112 | 11 | Split Command, Result, and Handler into separate files |
| `backend/.../BackfillFundPriceHistoryCommandHandler.cs` | 79 | 32 | Extracted `FetchFundMissingPricesCommandHandler` |
| `backend/.../MongoDbContext.cs` | 143 | 73 | Extracted 6 NoSQL document classes into `NoSql/Documents/` |
| `backend/.../FundSyncService.cs` | 613 | 279 | Non-partial `IFundCatalogSyncService` (delegates to `FundCatalogUpsertHelper`, `FundPriceHistorySyncer`, `FundAnalysisSyncer`, `NewFundsDiscoveryService`) |
| `backend/.../FundSyncService.Prices.cs` | 816 | 0 *(deleted)* | Replaced by `FundPriceSyncService.cs` (`392` lines), `FundMissingPriceFetcher.cs`, `FundPriceBackfillRunner.cs`, & `FundSyncRunHistoryService.cs` (`32` lines) |
| `backend/.../SectorDailyService.cs` | 529 | 267 | Extracted `SectorDailyQuoteLoader.cs` and `SectorDailyQueryStore.cs` |

---

## 4. Remaining Items, Intentionally Unsplit Files & Known Baseline Failures

1. **Zero `BROKEN:` commits:** Every split builds cleanly (`dotnet build` exit `0`, `tsc --noEmit` exit `0`, `next build` exit `0`).
2. **Pre-existing Backend Test Failures (Unchanged Policy — No Tests Edited/Skipped):**
   - `51` baseline failures remain (snapshot drift, `SectorsPerformanceIntegrationTests` missing SQL `ConnectionString`, legacy `ArchitectureTests` rules, `FundPriceSyncTests` `4` failures).
   - `FundSyncCharacterizationTests` (`7` tests) + `FundPriceSyncTests.PriceSync_MissingAndNewFundsReported_FailureLeavesPricesIntact` intermittently fail with `Another sync run is already in progress (lease 30 min)` when run concurrently in `Meezan.Infrastructure.Tests` because `FundSyncCharacterizationTests` shares an `IClassFixture<WebApplicationFactory<Program>>` InMemory DB across tests.
3. **Remaining `partial` Classes (Compiler/Framework Requirement Only — Not Hiding Responsibilities):**
   - `MubasherStaleDetector`, `InvestingScraperClient`, `MubasherMarketSnapshotClient`, `MubasherScraperClient` (`[GeneratedRegex]` source generator).
   - `Program.cs` (`public partial class Program` for `WebApplicationFactory<Program>`).
4. **Remaining Multi-Type Files Intentionally Deferred (Cohesive Internal Records/DTOs):**
   - Small private/internal helper records co-located with their sole consumer in `Domain/Services/Fund*` (`FundAutoClassification`, `FundClassificationEvaluator`, `FundTypeCatalog`), `Infrastructure/Funds/Classification/*`, `SndukFundClient`, `FundLogoStorage`, `StartaScraperClient`, `TradingViewScraperClient`.
   - `SectorDailyService.cs` (`529` lines) — pure math (`SectorDailyCalculator`) and settings (`SectorDailySettingsStore`) are already extracted; remaining EF orchestration has zero characterization tests yet.
   - `PortfolioOptimizer.tsx` (`605` lines) & `assistant/page.tsx` (`524` lines) — `assistant/page.tsx` already delegates every tab to dedicated child components; `PortfolioOptimizer` is a single interactive calculator UI.

---

## 4. Manual Screen Verification Checklist

Verify visually in the browser (`npm run dev` against safe local/staging API):
- [ ] **`/markets`:** Switch between Funds, Stocks, Indices, and Sectors tabs; toggle filter popovers, active filter chips (`MarketsActiveFilterChips`), sort menus, treemap/table views, infinite scroll (`MarketsInfiniteStatus`), and compare tray.
- [ ] **`/markets/stocks/[ticker]`:** Open any stock; verify metric boxes (`StockMetricBox`), support/resistance pivot levels, expandable Fair Value panel (`StockFairValuePanel`), and expandable Shariah panel (`StockShariahPanel`).
- [ ] **`/markets/funds/[slug]`:** Open any fund; verify metric boxes (`FundMetricBox`), allocation number-line & normal/defensive mode toggle (`FundPolicySection`), and similar funds cards (`FundSimilarSection`).
- [ ] **`/admin`:** Verify Ops, Stocks (`AdminStocksTab` — search, full edit, bulk PEG/SWS import), Funds (`AdminFundsTab`), Settings, and Learn tabs.
- [ ] **`/tools`:** Verify Purification calculator (`PurificationTab`), Portfolio Optimizer, Shariah Standards table (`ShariahStandardsTab`), and Favorites (`FavoritesTab`).
- [ ] **`/learn`:** Verify technical analysis diagrams (`TechnicalVisuals` / `learn/visuals/*`) and animated icons (`AnimatedIcons` / `icons/*`) render and animate smoothly.
