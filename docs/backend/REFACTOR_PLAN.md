# Meezan Full-Project Architecture Refactor Plan

Master migration plan bringing the entire **Meezan** repository into full compliance with [`ARCHITECTURE_STANDARD.md`](./ARCHITECTURE_STANDARD.md).

**Rules for every phase:**
- Behavior-preserving first: never alter SQL Server schema, tables, columns, or break live endpoints unexpectedly.
- When migrating an HTTP envelope to `ApiHttpResponse<T>` / `ApiErrorResponse`, update the matching `web/` caller in the same PR/step (or support both shapes until Phase 5 completes).
- Verify after every sub-phase: Release build (`0 Error(s)`), `Meezan.ArchitectureTests` green, relevant unit tests green, `graphify update .`.

---

## Phase 0 — Reference Slice & Standard *(Completed)*

- [x] Shared Application models: `ApiResponse`, `ApiResponse<T>`, `PaginationDto<T>`.
- [x] Shared WebApi contracts: `ApiHttpResponse<T>`, `ApiErrorResponse`.
- [x] Reference vertical slice: **`Features/Assistant/` (`RecommendFunds`)**:
  - `RecommendFundsQuery` → `ApiResponse<PaginationDto<FundRecommendationDto>>`
  - `RecommendFundsQueryHandler` (`Handle`-only, delegates to `IFundRecommendationsReadService`)
  - `IFundRecommendationsReadService` in `Application/Common/Interfaces/ReadServices/Assistant/`
  - `FundRecommendationsReadService`, `FundBucketPicker`, `FundHistoryCacheLoader` in `Infrastructure/Persistence/ReadServices/Assistant/`
  - Pure stateless helpers (`FundReturnCalculator`, `FundPercentileRanker`, `FundBucketCandidateFilter`, `FundCandidateScorer`, `FundRecommendationMapper`) in `Application`
  - Grouped models (`Models/Buckets/`, `Models/Candidates/`, `Models/Shariah/`), `Dtos/`, `Enums/`
  - `AssistantServiceCollectionExtensions` in `Infrastructure/Extensions/`
  - `AssistantRecommendController` using `IMediator`, `ILogger`, explicit `ActionResult<ApiHttpResponse<PaginationDto<FundRecommendationDto>>>`
  - Frontend caller `web/src/hooks/assistant/useAssistantRecommendations.ts` updated to unwrap `res?.data?.items ?? res?.recommendations`
  - 23/23 Assistant unit tests + 7/7 Architecture tests passing.
- [x] Standard documented in [`ARCHITECTURE_STANDARD.md`](./ARCHITECTURE_STANDARD.md).

---

## Phase 1 — Critical Clean Architecture Boundary Fixes

Goal: Eliminate every layer violation before touching style or splitting smaller files.

### 1A. Domain/Infrastructure Duplicates & Application Disk I/O *(Completed)*
| Target | Violation | Fix |
| :--- | :--- | :--- |
| ~~`Meezan.Domain/Services/FundAutoClassification.cs` & `Meezan.Infrastructure/Funds/Classification/FundAutoClassification.cs`~~ | Duplicated logic across Domain and Infrastructure | **Done:** Deleted Infrastructure duplicate; callers now use `Meezan.Domain.Services` |
| ~~`Meezan.Domain/Services/FundTypeCatalog.cs` & `Meezan.Infrastructure/Funds/Classification/FundTypeCatalog.cs`~~ | Duplicated catalog across Domain and Infrastructure | **Done:** Deleted Infrastructure duplicate; callers now use `Meezan.Domain.Services` |
| ~~`Meezan.Application/Features/Shariah/Commands/ImportFaisalOsoulOpinions/ImportFaisalOsoulOpinionsCommandHandler.cs`~~ | Direct `File.ReadAllTextAsync`, `File.Exists`, `File.Copy` inside Application | **Done:** Extracted `IShariahReportFileStore` in `Application/Common/Interfaces/Storage/` and `ShariahReportFileStore` in `Infrastructure/Integrations/Shariah/Storage/` |

### 1B. WebApi EF Core Leak & Direct `IOutputCacheStore` *(Completed)*
| Target | Violation | Fix |
| :--- | :--- | :--- |
| ~~`Meezan.WebApi/Middleware/ExceptionHandlingMiddleware.cs`~~ | References `Microsoft.EntityFrameworkCore.DbUpdateException` directly in WebApi | **Done:** Extracted `IPersistenceExceptionDetector` in `Application` and `EfPersistenceExceptionDetector` in `Infrastructure` |
| ~~`Meezan.WebApi/Controllers/Public/MarketSnapshotsController.cs`~~ | Injects `IOutputCacheStore` directly | **Done:** Switched to `IMediator` + `IInvalidatesMarketCache` handled by `CacheInvalidationBehavior` |
| ~~`Meezan.WebApi/Controllers/Public/ScrapingController.cs`~~ | Injects `IOutputCacheStore` directly | **Done:** Switched to `IMediator` + `IInvalidatesMarketCache` handled by `CacheInvalidationBehavior` |

### 1C. Controllers Directly Accessing Repositories, `IUnitOfWork`, Cache, or NoSQL *(Completed)*
Convert each endpoint into a `Command` / `Query` + `Handle`-only `Handler` + `Infrastructure ReadService` (where reading):
- [x] `AdminSettingsController.cs` → `Features/Settings/` (pure `IMediator`)
- [x] `LearningController.cs` → `Features/Learning/` (pure `IMediator`)
- [x] `MeController.cs` → `Features/Profile/` (pure `IMediator`)
- [x] `NoSqlMarketController.cs` → `Features/NoSqlMarket/` + `INoSqlMarketReadService` / `NoSqlMarketReadService` in `Infrastructure` (pure `IMediator`)

### 1D. Identity Controllers Bypassing Application Layer *(Completed)*
Remove `using Meezan.Infrastructure.Identity` and `UserManager<ApplicationUser>` / `RoleManager<IdentityRole>` from WebApi controllers by introducing `IIdentityAuthService` / `IOAuthAppService` / `IPasswordResetAppService` / `ITwoFactorAppService` in `Application/Common/Interfaces/Security/` + MediatR commands/queries:
- [x] `AuthController.cs` → `Features/Auth/` + `IIdentityAuthService` / `IdentityAuthService` (pure `IMediator`)
- [x] `OAuthController.cs` → `Features/Auth/` + `IOAuthAppService` / `OAuthAppService` (pure `IMediator`)
- [x] `PasswordResetController.cs` → `Features/Auth/` + `IPasswordResetAppService` / `PasswordResetAppService` (pure `IMediator`)
- [x] `TwoFactorController.cs` → `Features/Auth/` + `ITwoFactorAppService` / `TwoFactorAppService` (pure `IMediator`)

### 1E. Admin Controllers Bypassing MediatR *(Completed)*
Route all actions through `IMediator` commands/queries (with `Infrastructure ReadServices` for reads) and remove direct service injection:
- [x] `AdminFundsHistoricalController.cs` → `Features/Funds/Sync/` (`PreviewHistoricalData`, `CommitHistoricalData`, `GetFundCompareChart`, pure `IMediator`)
- [x] `AdminMarketDataController.cs` → `Features/Market/Admin/` (`GetAdminStocksLookup`, `GetAllStockDataStatuses`, `UpdateStockDataStatus`, `UpdateStockMarketData`, pure `IMediator`; removed from `unmigrated-controllers.txt`)
- [x] `AdminSectorDailyController.cs` → `Features/Sectors/Daily/` (5 DTOs + `GetSectorDailyStatus`, `RecalculateSectorDailyToday`, `RecomputeSectorDailyRange`, `UpdateSectorDailyConfig`, pure `IMediator` + `ILogger`)
- [x] `AdminShariahOpinionsController.cs` → `Features/Shariah/` (`GetAdminShariahOpinions`, `UpsertAdminShariahOpinion`, pure `IMediator`)
- [x] `AdminShariahOverridesController.cs` → `Features/Shariah/` (`GetShariahOverrides`, `SaveShariahOverrides`, `ResetShariahOverride`, pure `IMediator`)
- [x] `AdminStocksManagementController.cs` → `Features/Stocks/` (`UpdateStockMetadata`, `ImportGrowthAndPeg`, `SyncGrowthAndPeg`, pure `IMediator`)

**Phase 1 Exit Criteria:** Zero `using Meezan.Infrastructure.*` in WebApi controllers, zero `File.*` in Application, zero direct Repo/`UoW`/`Cache`/`NoSQL`/`IOutputCacheStore` in controllers, `unmigrated-controllers.txt` empty.

---

## Phase 2 — Single-Type File Compliance (All 21 Remaining Multi-Type Files) *(Completed)*

Split every file containing >1 type into one type per file matching filename & namespace:

- [x] 1. `Meezan.Infrastructure/NoSql/MongoMarketStore.cs` (4 types) → extracted `Documents/NavDoc.cs`, `StockDoc.cs`, `AuditDoc.cs`
- [x] 2. `Meezan.Domain/Services/FundClassificationEvaluator.cs` (3 types) → extracted `RuleShape.cs`, `AutoOutcome.cs`
- [x] 3. `Meezan.Infrastructure/Identity/OAuthProviderService.cs` (3 types) → extracted `OAuthStateEntry.cs`, `ExternalUserProfile.cs`
- [x] 4. `Meezan.Domain/Services/FundAutoClassification.cs` (3 types) → extracted `DefaultCategory.cs`, `AutoCategoryRule.cs`
- [x] 5. `Meezan.Domain/Services/FundTypeCatalog.cs` (2 types) → extracted `TypeSeed.cs`
- [x] 6. `Meezan.Infrastructure/Funds/Classification/FundClassificationService.cs` (2 types) → extracted `SeedNode.cs`
- [x] 7. `Meezan.Infrastructure/Integrations/Scraping/Clients/MubasherScraperClient.cs` (2 types) → extracted `BulkSupportResistanceRow.cs`
- [x] 8. `Meezan.Infrastructure/Persistence/Queries/Indices/IndexConstituentReadQuery.cs` (2 types) → extracted `FreshRow.cs`
- [x] 9. `Meezan.Infrastructure/Integrations/Scraping/Clients/StartaScraperClient.cs` (2 types) → extracted `StartaCompanyQuote.cs`
- [x] 10. `Meezan.Infrastructure/Funds/Clients/SndukFundClient.cs` (2 types) → extracted `JsonElementExtensions.cs`
- [x] 11. `Meezan.WebApi/Program.cs` (2 types) → extracted `ImageContentTypeProvider.cs` to `WebApi/Common/`
- [x] 12. `Meezan.Infrastructure/Integrations/Scraping/Clients/TradingViewScraperClient.cs` (2 types) → extracted `TvStockQuote.cs`
- [x] 13. `Meezan.Infrastructure/Admin/ShariahAdminService.cs` (2 types) → extracted `OpinionRow.cs`
- [x] 14. `Meezan.Infrastructure/Admin/MarketDataAdminService.cs` (2 types) → extracted `DataStatusRow.cs`
- [x] 15. `Meezan.Infrastructure/Integrations/Scraping/Processing/ScrapeProgressTracker.cs` (2 types) → extracted `JobRunState.cs`
- [x] 16. `Meezan.Infrastructure/Funds/Storage/FundLogoStorage.cs` (2 types) → extracted `FundLogoStorageOptions.cs`
- [x] 17. `Meezan.Application/Features/Scraping/Services/StockScrapeValuationResolver.cs` (2 types) → extracted `ValuationValues.cs`
- [x] 18. `Meezan.Infrastructure/Identity/OtpService.cs` (2 types) → extracted `OtpEntry.cs`
- [x] 19. `Meezan.Infrastructure/Persistence/Dapper/Queries/DapperSiteSettingsReadQuery.cs` (2 types) → extracted `KeyValRow.cs`
- [x] 20. `Meezan.Infrastructure/Funds/Classification/FundEffectiveTypeEngine.cs` (2 types) → extracted `EffectiveFundTypeResult.cs`
- [x] 21. `Meezan.Infrastructure/Persistence/Dapper/Queries/DapperUserProfileReadQuery.cs` (2 types) → extracted `ProfileRow.cs`

*(Note: `FundAutoClassification.cs` and `FundTypeCatalog.cs` Infrastructure copies are deleted in Phase 1A, bringing the 23 multi-type files down to 21 to split here.)*

**Phase 2 Exit Criteria:** Automated check confirms 0 multi-type `.cs` files under `backend/src/` (excluding `obj/`, `bin/`, `Migrations/`).

---

## Phase 3 — Decompose God Handlers & Services (`Handle`-Only + SRP) *(Completed)*

Split all 22 large single-type files (>260 lines or mixing multiple responsibilities) into focused classes — pure helpers in `Application`/`Domain`, I/O services in `Infrastructure`, handlers `Handle`-only:

| File | Lines | Status & Extracted Helpers |
| :--- | :---: | :--- |
| ~~`RunCombinedScrapeCommandHandler.cs`~~ | 467 → 317 | **Done:** Extracted `StockRawScrapeExecutor`, `ScrapeSummaryBuilder`; handler is `Handle`-only |
| ~~`StockRepository.cs`~~ | 443 → 338 | **Done:** Extracted `SectorSummaryReadQuery` (in addition to `StockPagedReadQuery`) |
| ~~`RefreshShariahDataCommandHandler.cs`~~ | 433 → 262 | **Done:** Extracted `ShariahMetricsApplier`, `ShariahOpinionUpserter`, `ShariahStockVerdictUpdater`; handler is `Handle`-only |
| ~~`FundClassificationMigrationRunner.cs`~~ | 429 → 219 | **Done:** Extracted `FundLegacySlugClassifier`, `FundClassificationBackupWriter`, `FundClassificationTreeSeeder` |
| ~~`MubasherMarketSnapshotClient.cs`~~ | 419 → 169 | **Done:** Extracted `TradingViewWebSocketIndexClient`, `MubasherIndexHtmlParser` |
| ~~`UploadIndexFileCommandHandler.cs`~~ | 418 → 327 | **Done:** Extracted `IndexSectorResolver`, `IndexMembersShariahRecomputer`; handler is `Handle`-only |
| ~~`FundClassificationEvaluator.cs`~~ | 393 → 193 | **Done:** Extracted `FundTextNormalizer`, `FundAutoRuleEvaluator` |
| ~~`FundClassificationService.cs`~~ | 389 → 310 | **Done:** Extracted `FundClassificationSeedTree`, `FundReviewQueueBuilder` |
| ~~`ShariahVerdictService.cs`~~ | 393 → 73 | **Done (Batch 1):** Extracted `ShariahRatioEvaluator`, `ShariahOpinionAggregator`, `ShariahCriteriaSerializer` |
| ~~`FundPriceSyncService.cs`~~ | 391 → 257 | **Done:** Extracted `FundPricePayloadValidator`, `FundPricePointUpdater` |
| ~~`GetMarketDataQueryHandler.cs`~~ | 369 → 18 | **Done (Batch 1):** Moved read orchestration to `IMarketDataReadService` / `MarketDataReadService` (Infrastructure) + `StockShariahMetricsMapper` |
| ~~`FairValueCalculator.cs`~~ | 358 → 46 | **Done (Batch 1):** Extracted `GrahamFairValueModel`, `RelativeValuationModels`, `FairValueAggregator` |
| ~~`ImportFaisalOsoulOpinionsCommandHandler.cs`~~ | 314 → 142 | **Done:** Extracted `OpinionBlockImporter`, `ImportedStatusPersister`; handler is `Handle`-only |
| ~~`StartaFundClient.cs`~~ | 330 → 115 | **Done:** Extracted `StartaFundsResponseParser` |
| ~~`GetFundsQueryHandler.cs`~~ | 325 → 19 | **Done (Batch 1):** Moved read orchestration to `IFundsListReadService` / `FundsListReadService` (Infrastructure) + `FundSlugFilterMapper` & `FundListSorter` |
| ~~`OAuthProviderService.cs`~~ | 320 → 191 | **Done:** Extracted `OAuthProviderProfileClient`, `OAuthPkceHelper` |
| ~~`MubasherScraperClient.cs`~~ | 378 → 288 | **Done:** Extracted `MubasherBulkSupportResistanceParser` |
| ~~`StartaScraperClient.cs`~~ | 307 → 201 | **Done:** Extracted `StartaCompaniesHtmlParser` |
| ~~`ExcelParserService.cs`~~ | 288 → 46 | **Done:** Extracted `OpenXmlIndexParser`, `HtmlTableIndexParser` |
| ~~`FundSyncService.cs`~~ | 276 → 244 | **Done:** Extracted `FundSimilarSyncer` |
| ~~`SectorDailyService.cs`~~ | 267 → 154 | **Done:** Extracted `SectorDailyRowBuilder`, `SectorDailyPersistenceHelper` |
| ~~`TradingViewScraperClient.cs`~~ | 249 → 191 | **Done:** Extracted `TradingViewScannerParser` |

**Phase 3 Exit Criteria:** Every MediatR handler is `Handle`-only; every service has a single clear responsibility; unit tests cover extracted pure calculators/parsers.

---

## Phase 4 — Standardize Envelopes, `IMediator`, & NetArchTest Guardrails *(Completed)*

### Phase 4A — Completed
1. [x] Migrated all `ISender` references (30 controllers + 4 hosted background services) → `IMediator` (`0` occurrences remain in `backend/src/`).
2. [x] Added `IApiResponse` + `ApiResponseFactory` + `ErrorType` support on `ApiResponse` / `ApiResponse<T>`, updated `ValidationBehavior`, `TransactionBehavior`, `CacheInvalidationBehavior`, and added `ToErrorActionResult(this IApiResponse, string traceId)` in `ApiEnvelopeExtensions`.
3. [x] Migrated all 30/30 controllers to explicit `Task<ActionResult<ApiHttpResponse<T>>>` / `Task<ActionResult<ApiHttpMessageResponse>>` with XML docs, `[ProducesResponseType]`, `ILogger`, and `TraceId`.
4. [x] Extracted 6 deduplicated helper classes so 100% of MediatR handlers in `Meezan.Application` are `Handle`-only (`FundSlugGenerator`, `ClassificationSubtreeLevelUpdater`, `ScrapeStatusSnapshotMapper`, `ShariahStatusStringParser`, `StockIndexOverallRecomputer`, `StockTickerListNormalizer`).
5. [x] Reorganized feature folders & names (`Stocks/`, `Funds/`, `Indices/`, `Sectors/`, `Learning/`) and moved `ScrapingController` + `JobSettingsController` into `Controllers/Admin/`.
6. [x] Expanded `Meezan.ArchitectureTests` with `CleanArchitectureGuardrailTests` (`14/14` guardrails) enforcing:
   - `Application` has zero references to `Infrastructure`, `WebApi`, EF Core, Dapper, Redis, or MongoDB.
   - Controllers depend only on `IMediator` + `ILogger<T>`.
   - Zero `ISender` references in `WebApi` / `Infrastructure`.
   - No `object` or `IReadOnlyList<object>` handler return types.
   - Single-type-per-file check across `backend/src/**/*.cs` (excluding `obj/`, `bin/`, `Migrations/`).
   - MediatR handlers contain only constructor + `Handle(...)`.
   - Zero MediatR handlers return legacy `Result` / `Result<T>` (`All_MediatR_Requests_Should_Not_Return_Legacy_Result`).

### Phase 4B — Completed (`115/115` migrated, `0` legacy `Result`/`Result<T>` handlers remaining)
1. [x] **Batch 1 (Non-Funds — `41` handlers + `IMarketDataReadService`):** Migrated `Sectors` (1), `JobSettings` (2), `Market` (2), `Indices` (3), `Scraping` (3), `Shariah` (12), and `Stocks` (18, incl. `RemovalCandidates`) + 12 controllers + 4 hosted background services + `GetPublicOverviewQueryHandler` to `ApiResponse` / `ApiResponse<T>`.
2. [x] **Batch 2 (`Funds` — `73` handlers + `IFundsListReadService` + `GlobalSearchQuery`):** Migrated `Caching` (3), `Details` (4), `Listing` (4), `Sync` (11), `Categories` (16), `Types` (15), `Classification` (20), and `Search/GlobalSearch` (1, replacing legacy `IQuery<T>`/`IQueryHandler<,>`) + `FundsListReadService` + `FundRecommendationsReadService` + `GetPublicOverviewQueryHandler` + 6 Funds controllers + `PublicSearchController` to `ApiResponse` / `ApiResponse<T>`.
3. [ ] *(Optional follow-up)* Group remaining flat `Models/` and `Dtos/` folders by domain concept (`Buckets/`, `Candidates/`, etc.) and add `Enums/` where raw strings are currently used.

**Phase 4 Exit Criteria:** `dotnet build -c Release` = `0 Error(s)`; all `Meezan.ArchitectureTests` pass with the new strict rules enabled; unit tests pass.

---

## Phase 5 — Frontend (`web/`) Alignment Phase *(Completed)*

1. [x] Added typed response & pagination unwrapper helpers in `web/src/lib/api/contracts.ts` (`ApiHttpResponse<T>`, `ApiHttpMessageResponse`, `ApiErrorResponse`, `PaginationDto<T>`, `PaginatedOrList<T>`, `ApiError`, `formatApiError`, `isApiHttpResponse`, `unwrapApiResponse`, `unwrapPagination`, `unwrapPaginationItems`) with backward compatibility for legacy payloads, re-exported from `web/src/lib/api.ts`, and tested in `web/src/lib/api/contracts.test.ts` (`7` tests).
2. [x] Updated `apiFetchUncached` and `refreshAccessToken` in `web/src/lib/api.ts` to unwrap `ApiHttpResponse<T>` automatically and throw `ApiError(msg, status, traceId)` on failure.
3. [x] Aligned all `14` caller modules across Assistant (`useAssistantRecommendations`, `useAssistantProfile`), Home (`app/page.tsx`), Markets (`useMarketsIndicesTab`, `useMarketsSectorsTab`, `useMarketsStocksTab`, `useMarketsFundsTab`), Auth (`OAuthButtons`), Learn (`app/learn/page.tsx`), and Admin (`useAdminLearn`, `useAdminSettings`, `useAdminStocks`, `useAdminOps`, `useAdminFunds`), surfacing `TraceId` on admin error notifications via `formatApiError(err, fallback, true)`.
4. Verification gates:
   - [x] `cd web; npx vitest run` → **`16` files passed, `98` tests passed, `0` failed**.
   - [x] `cd web; npx tsc --noEmit` → **`0` errors**.
   - [x] `cd web; npm run build` → **`0` errors** (`17/17` pages generated, `Compiled successfully in 5.5s`).
   - [ ] *(Optional manual/browser follow-up)* `impeccable` (`critique` + `audit`) + `design-taste-frontend` Browser Gate across `1440px`, `768px`, `390px`, `320px`.
   - [x] `graphify update .`.

---

## Suggested Execution Order & Checkpoints

| Step | Scope | Deliverable |
| :---: | :--- | :--- |
| **1** | Phase 1A + 1B | Remove Domain/Infra dupes, Application file I/O, WebApi EF & `IOutputCacheStore` leaks |
| **2** | Phase 1C | Migrate 4 direct Repo/UoW/Cache/NoSQL controllers |
| **3** | Phase 1D | Migrate 4 Identity controllers |
| **4** | Phase 1E | Migrate 6 Admin service-bypassing controllers |
| **5** | Phase 2 | Split all 21 remaining multi-type files |
| **6** | Phase 3 | Decompose large handlers/services (in batches of 3–5 files) |
| **7** | Phase 4 | Unify `IMediator` + `ApiResponse` + `PaginationDto` + `ActionResult<ApiHttpResponse<T>>` + NetArchTest guardrails |
| **8** | Phase 5 | Align `web/` frontend callers, types, tests, and browser gate |
