# SOLID & Architecture Refactoring Report

- **Branch:** `refactor/solid-pass`
- **Base Commit:** `b968170` (`main`)
- **Date:** 2026-12-16

---

## 1. Architecture & SOLID Findings (Ordered by Impact)

1. **ISP Violation — Fat `IFundSyncService` Interface (`11` unrelated methods)**
   - **Files:** `backend/src/Meezan.Application/Common/Interfaces/Repositories/Funds/IFundSyncService.cs`, `backend/src/Meezan.WebApi/Controllers/Admin/AdminFundsHistoricalController.cs`, `AdminFundsSyncController.cs`, `FundSyncBackgroundService.cs`, and 6 MediatR handlers under `Meezan.Application/Features/Funds/Sync/`.
   - **Impact:** Background jobs, query handlers, and narrow controllers all depended on a single 11-method interface covering catalog sync, price sync, run history, logo backfill, historical Excel import, and compare charts.

2. **SRP & Testability Violation — Process-Wide Static Mutable State in `FundSyncService`**
   - **Files:** `backend/src/Meezan.Infrastructure/Funds/Sync/FundSyncService.cs`, `FundSyncService.Prices.cs`.
   - **Impact:** `SingleFundLocks` (`ConcurrentDictionary<int, SemaphoreSlim>`) and `SingleFundLastRunUtc` (`ConcurrentDictionary<int, DateTime>`) were `static` fields on `FundSyncService`, requiring a public `ResetSingleFundCooldownsForTesting()` static escape hatch in production code and leaking state across test runs.

3. **SRP Violation — God Class `FundSyncService` (`1553` lines across two partials)**
   - **Files:** `backend/src/Meezan.Infrastructure/Funds/Sync/FundSyncService.cs` (732 lines), `FundSyncService.Prices.cs` (821 lines).
   - **Impact:** Mixed run-lease locking, SNDUK API orchestration, price history gap-filling, logo downloading, auto-category seeding/derivation, and dead no-op `RefreshAutoCategoriesAsync`.

4. **SRP Violation — `UploadIndexFileCommandHandler` (`477` lines, 8 constructor dependencies)**
   - **File:** `backend/src/Meezan.Application/Features/Indices/Commands/UploadIndexFile/UploadIndexFileCommandHandler.cs`.
   - **Impact:** Inline weight-sum validation, in-memory normalized Arabic-name stock indexing/session deduplication, sector pre-creation, and constituent persistence lived in one `Handle` method.

5. **Cross-Cutting Time Coupling — Direct `DateTime.UtcNow` / `DateTime.Now` (`293` occurrences, `0` `TimeProvider`)**
   - **Impact:** Deterministic time-based unit testing requires either passing explicit timestamps or migrating call sites to `TimeProvider`.

---

## 2. What Changed (Step-by-Step)

All changes were committed atomically on `refactor/solid-pass`, with tests written **before** each extraction and verified against the baseline after every step:

| Step | Commit | Change & Pattern | Files | Tests Added |
| :--- | :--- | :--- | :--- | :--- |
| **0** | `61baef0` | Installed `solid` + `.NET` skills and registered them in `docs/SKILLS.md` & `.agents/rules/skills-workflow.md` | `.agents/skills/*`, `docs/SKILLS.md`, `.agents/rules/skills-workflow.md` | — |
| **1** | `88e0448` | **SRP:** Extracted pure `IndexWeightValidator` from `UploadIndexFileCommandHandler` | `backend/src/Meezan.Application/Features/Indices/Services/IndexWeightValidator.cs`, `UploadIndexFileCommandHandler.cs` | `IndexWeightValidatorTests.cs` (`7` passed) |
| **2** | `1082f87` | **ISP (Role Interface Pattern):** Split `IFundSyncService` into 6 focused role interfaces (`IFundCatalogSyncService`, `IFundPriceSyncService`, `IFundSyncRunHistory`, `IFundLogoBackfillService`, `IFundHistoricalImportService`, `IFundCompareChartService`), kept `IFundSyncService` as the composite interface for `FundSyncService`, updated all 10 consumers, and added a `NetArchTest` architecture rule preventing Application/Controllers from depending on `IFundSyncService` | `backend/src/Meezan.Application/Common/Interfaces/Repositories/Funds/IFund*.cs`, `FundServiceCollectionExtensions.cs`, `AdminFundsHistoricalController.cs`, `AdminFundsSyncController.cs`, `FundSyncBackgroundService.cs`, 6 MediatR handlers, `LayerDependencyTests.cs` | `LayerDependencyTests.Consumers_Should_DependOnFundSyncRoleInterfaces_NotTheAggregate` (`7/7` arch tests passed) |
| **3** | `aabc86f` | **SRP + DIP:** Extracted `ISingleFundRunGuard` / `SingleFundRunGuard` from static dictionaries in `FundSyncService`, removed `ResetSingleFundCooldownsForTesting()`, and registered as singleton | `backend/src/Meezan.Infrastructure/Funds/Sync/ISingleFundRunGuard.cs`, `SingleFundRunGuard.cs`, `FundSyncService.cs`, `FundSyncService.Prices.cs`, `FundServiceCollectionExtensions.cs`, `FundPriceHistoryBackfillTests.cs` | `SingleFundRunGuardTests.cs` (`6` passed) |
| **4** | `e8ce6e1` | **SRP:** Extracted `FundAutoCategorySynchronizer` (`EnsureDefaultCategoriesAsync`, `AutoDeriveCategoriesAsync`) from `FundSyncService` + removed dead no-op `RefreshAutoCategoriesAsync` | `backend/src/Meezan.Infrastructure/Funds/Sync/FundAutoCategorySynchronizer.cs`, `FundSyncService.cs`, `FundSyncService.Prices.cs` | `FundAutoCategorySynchronizerTests.cs` (`3` passed) |
| **5** | `b68dbf8` | **SRP:** Extracted `IndexStockLookup` from `UploadIndexFileCommandHandler` for case-insensitive ticker matching, normalized Arabic name fallback, and in-session deduplication | `backend/src/Meezan.Application/Features/Indices/Services/IndexStockLookup.cs`, `UploadIndexFileCommandHandler.cs` | `IndexStockLookupTests.cs` (`3` passed) |

---

## 3. What Was Skipped & Why

1. **`TimeProvider` Migration Across 293 `DateTime.UtcNow`/`DateTime.Now` Call Sites**
   - **Why skipped:** High-churn cross-cutting edit touching dozens of handlers, entities, and background services with minimal architectural return per commit; instead, new abstractions (`ISingleFundRunGuard`) accept explicit `DateTime nowUtc` parameters so unit tests remain deterministic without global static time.
2. **Splitting `FundSyncService.RunSyncAsync` / `RunPriceSyncAsync` Into Separate Orchestrator Classes**
   - **Why skipped:** The two methods share `RunLeaseMinutes` DB lock semantics (`TryAcquireRunAsync`), and `Meezan.Infrastructure.Tests`'s `FundSyncCharacterizationTests` currently fail at test-host startup due to the pre-existing `IDbContextPool` DI issue (see below), making deep internal restructuring of `RunSyncAsync` unsafe without live integration coverage.
3. **Fixing Pre-Existing `WebApplicationFactory` `IDbContextPool` Failure (`212` tests in `Meezan.Infrastructure.Tests`)**
   - **Why skipped:** Pre-existing test-harness DI validation failure (`Cannot consume scoped service 'DbContextOptions<ApplicationDbContext>' from singleton 'IDbContextPool<ApplicationDbContext>'`), outside the scope of this SOLID refactoring pass.

---

## 4. Final Verification Results

- **`dotnet build backend/src/Meezan.WebApi/Meezan.WebApi.csproj -c Release`:** Succeeded (`0 Error(s)`).
- **`dotnet test backend/tests/Meezan.ArchitectureTests`:** `Passed! - Failed: 0, Passed: 7, Skipped: 0, Total: 7`.
- **Full `Meezan.slnx` suite (`check.ps1` vs baseline):**
  - Baseline (`b968170` / `61baef0`): `278` passed, `212` failed (`212` unique `WebApplicationFactory` `IDbContextPool` failures).
  - Final (`b68dbf8`): `297` passed (`+19` new tests), `212` failed (`0` new failures vs baseline).
- **No push, no merge, no DB migrations, and no data deletions were performed.**
