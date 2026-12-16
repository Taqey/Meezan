# SRP Audit & Split Plan (`refactor/srp`)

- **Branch:** `refactor/srp` (branched from `refactor/solid-pass`)
- **Date:** 2026-12-16
- **Local Config Safety Confirmation:**
  - `backend/src/Meezan.WebApi/appsettings.Development.json` points to `Server=db69223.public.databaseasp.net` (live SQL Server).
  - **Safety rule:** Zero `dotnet run`, `ef database update`, or live API/DB calls are executed. Only `dotnet build`, `dotnet test` (InMemory/SQLite), `npx vitest run`, `npx tsc --noEmit`, `npm run lint`, and `npm run build` are run.

---

## 1. Baseline Verification Results

| Check | Baseline Result |
| :--- | :--- |
| `dotnet build backend/Meezan.slnx` | **Passed** (`Exit: 0`) |
| `dotnet test backend/Meezan.slnx` (`Meezan.ArchitectureTests`) | **Passed** (`7` passed, `0` failed, `0` skipped) |
| `dotnet test backend/Meezan.slnx` (`Meezan.Infrastructure.Tests`) | `458` passed, `51` failed, `0` skipped (`509` total; `51` baseline failing tests saved) |
| `cd web; npx vitest run` | **Passed** (`12` files, `81` tests) |
| `cd web; npx tsc --noEmit` | **Passed** (`Exit: 0`) |
| `cd web; npm run lint` | `Exit: 1` (`48` problems: `22` errors, `26` warnings — baseline) |
| `cd web; npm run build` | **Passed** (`Exit: 0`, `17/17` static pages) |

---

## 2. Files to Split (Ordered by Execution Batch)

> **Excluded:** `Migrations/`, `bin/`, `obj/`, `node_modules/`, `.next/`, `*.g.cs`, `*.Designer.cs`, `*.d.ts`, `*.test.*`, `*.spec.*`.
> **Kept as `partial` (compiler/framework requirement, not hidden responsibilities):** `MubasherStaleDetector` (`[GeneratedRegex]`), `InvestingScraperClient` (`[GeneratedRegex]`), `MubasherMarketSnapshotClient` (`[GeneratedRegex]`), `MubasherScraperClient` (`[GeneratedRegex]`), `Program.cs` (`WebApplicationFactory<Program>` entry-point convention).

### Batch A — Low-Risk Pure Logic (With Existing or New Unit Tests)

| # | File | Responsibilities / Sub-Parts | Planned New Files |
| :-: | :--- | :--- | :--- |
| A1 | `web/src/lib/finance-engine.ts` | 5 distinct financial calculators + shared normalization types | `web/src/lib/finance/types.ts`, `financial-plan.ts`, `financing-comparison.ts`, `real-estate-comparison.ts`, `inflation-goal.ts` (barrel re-export in `finance-engine.ts`) |
| A2 | `web/src/lib/fund-description.ts` | Types/constants, asset classification, allocation normalization, main parser | `web/src/lib/fund-description/types.ts`, `asset-classifier.ts`, `allocation-normalizer.ts`, `parser.ts` (barrel re-export in `fund-description.ts`) |
| A3 | `web/src/lib/fund-display.ts` | Metadata maps, logo resolution, short-name resolution | `web/src/lib/fund-display/metadata.ts`, `logo-resolver.ts`, `name-resolver.ts` (barrel re-export in `fund-display.ts`) |
| A4 | `backend/src/Meezan.Infrastructure/Integrations/Excel/ExcelParserService.cs` | Header/column detection (Arabic & English heuristics), cell parsing, row extraction | `ExcelHeaderDetector.cs`, `ExcelCellParser.cs` (+ unit tests in `ExcelHeaderDetectorTests.cs`) |
| A5 | `backend/src/Meezan.Application/Features/Scraping/Services/FairValueCalculator.cs` | 5 co-located DTOs + peer median calculation + fair-value formulas | `SectorPeerData.cs`, `SectorMedians.cs`, `StockValuationInput.cs`, `FairValueCalculationResult.cs`, `ValuationMethodSummary.cs`, `SectorPeerMedianCalculator.cs` |
| A6 | `backend/src/Meezan.Application/Common/Services/Shariah/ShariahVerdictService.cs` | 5 co-located DTO/record types + verdict computation | Single-type files in `Common/Services/Shariah/` for each record/DTO |

### Batch B — Backend Single-Type-Per-File & Co-Located Type Cleanup

| # | File(s) | Responsibilities / Sub-Parts | Planned New Files |
| :-: | :--- | :--- | :--- |
| B1 | `BackfillFundPriceHistoryCommand.cs`, `BackfillFundPriceHistoryCommandHandler.cs`, `ImportFaisalOsoulOpinionsCommand.cs`, `RecomputeVerdictsCommand.cs`, `RefreshShariahDataCommand.cs`, `SeedShariahMapCommand.cs` | Combined Command + Handler + Result DTOs in single files | One file per Command, Handler, and Result DTO |
| B2 | `backend/src/Meezan.Infrastructure/NoSql/MongoDbContext.cs` | `MongoDbContext` + 6 NoSQL document classes | `backend/src/Meezan.Infrastructure/NoSql/Documents/<DocName>.cs` |
| B3 | 10 WebApi controllers (`AuthController`, `TwoFactorController`, `PasswordResetController`, `MeController`, `OAuthController`, `AdminStocksManagementController`, `AdminSettingsController`, `AdminShariahOpinionsController`, `AssistantRecommendController`, `LearningController`) | HTTP action routing + inline request/response DTO records | Single-type files under `backend/src/Meezan.WebApi/Contracts/<Feature>/` |
| B4 | Identity services (`AuthTokenService`, `JwtTokenService`, `OAuthProviderService`, `OtpDeliveryService`, `OtpService`, `TwoFactorService`) & Application interfaces/converters (`IShariahAdminService`, `IStockAdminService`, `ISimplyWallStClient`, `IMarketNoSqlStore`, `ILearningReadQuery`, `IUserProfileReadQuery`, `IPublicSearchReadQuery`, `ISiteSettingsReadQuery`, `SndukJsonConverters`, `ShariahStandardsEvaluator`) | Service/interface + co-located DTOs/enums/converters | Single-type file per DTO/enum/converter |

### Batch C — Frontend UI Pages & Multi-Responsibility Components

| # | File | Responsibilities / Sub-Parts | Planned New Files |
| :-: | :--- | :--- | :--- |
| C1 | `web/src/app/markets/stocks/[ticker]/page.tsx` | Pivot/status math + header + valuation + S/R + Shariah sections | `web/src/lib/stock-pivot.ts` (+ `stock-pivot.test.ts`), `web/src/components/markets/stock-detail/StockDetailHeader.tsx`, `StockValuationSection.tsx`, `StockSupportResistanceSection.tsx`, `StockShariahSection.tsx` |
| C2 | `web/src/app/markets/funds/[slug]/page.tsx` | Header, NAV performance chart, policy breakdown, similar/competing funds | `web/src/components/markets/fund-detail/FundDetailHeader.tsx`, `FundPerformanceSection.tsx`, `FundPolicySection.tsx`, `FundPeersSection.tsx` |
| C3 | `web/src/app/markets/page.tsx` (`1774` lines, `43` `useState`) | Nav/URL persistence + 4 independent market tabs (stocks, funds, indices, sectors) | `useMarketsNavState.ts`, `MarketsStocksTab.tsx`, `MarketsFundsTab.tsx`, `MarketsIndicesTab.tsx`, `MarketsSectorsTab.tsx` |
| C4 | `web/src/app/admin/page.tsx` (`1116` lines, `28` `useState`) | Auth gate + scraping, index upload, stocks, Shariah, fund sync panels | `AdminAuthGate.tsx`, `AdminScrapingPanel.tsx`, `AdminIndexUploadPanel.tsx`, `AdminStocksPanel.tsx`, `AdminShariahPanel.tsx`, `AdminFundsSyncPanel.tsx` |
| C5 | `web/src/app/assistant/page.tsx` (`524` lines, `22` `useState`) | State/persistence hook + tour/dashboard orchestration | `web/src/components/assistant/hooks/useAssistantState.ts` + clean view sections |
| C6 | `web/src/components/tools/PortfolioOptimizer.tsx`, `web/src/app/tools/page.tsx` | Asset selector, optimization results, fair-value tool, watchlist tool | `OptimizerAssetSelector.tsx`, `OptimizerResultsPanel.tsx`, `FairValueToolSection.tsx`, `WatchlistToolSection.tsx` |
| C7 | `web/src/components/learn/TechnicalVisuals.tsx`, `web/src/components/AnimatedIcons.tsx` | 8 distinct SVG diagrams; 15+ distinct animated SVG icons | Per-diagram files in `web/src/components/learn/visuals/`; cohesive icon modules in `web/src/components/icons/` (with barrel re-exports) |

### Batch D — Eliminate `FundSyncService` Partial Class

| # | File(s) | Responsibilities / Sub-Parts | Planned New Files |
| :-: | :--- | :--- | :--- |
| D1 | `FundSyncService.cs` (`TryAcquireRunAsync`) | Run-lease acquisition & stale-lease expiry | `IFundSyncRunLease.cs`, `FundSyncRunLease.cs` (+ `FundSyncRunLeaseTests.cs`) |
| D2 | `FundSyncService.Prices.cs` (`GetLatestRunAsync`, `GetRunHistoryAsync`, logo/historical/compare-chart pass-throughs) | Run history query + pass-throughs to `FundLogoBackfillService`, `FundHistoricalImportService`, `FundCompareChartService` | `FundSyncRunHistoryService.cs`; wire internal services directly to `IFundLogoBackfillService`, `IFundHistoricalImportService`, `IFundCompareChartService` |
| D3 | `FundSyncService.cs` + `FundSyncService.Prices.cs` | Catalog sync (`RunSyncAsync`, `CheckNewFundsAsync`) vs Price sync (`RunPriceSyncAsync`, `BackfillPriceHistoryAsync`, `FetchMissingPricesForFundAsync`) | `FundCatalogSyncService.cs`, `FundPriceSyncService.cs`; eliminate `partial` & `FundSyncService.Prices.cs` |
