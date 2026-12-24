# The old backend code that was removed

Removed on 24 December 2026, after every ability had a replacement. What replaced each handler, route by route: [market](handlers-migration-market.md), [funds, account, academy and settings](handlers-migration-account-funds.md).

## Counts

| | Before | After |
| :-- | --: | --: |
| Old handlers (`Application/Features`) | 171 | 0 |
| New handlers (`Application/V1`), 56 of them for the admin | 153 | 153 |
| C# files in `backend/src` | 2,526 | 1,437 |

The 171: 116 in funds, auth, profile, learning, settings and search; 54 in market, stocks, indices, sectors, Shariah, jobs and scraping; and `RecommendFunds`, replaced by `GET /assistant/plan` and `/assistant/funds/{bucket}`.

## What went

| Commit | Area | Replaced by |
| :-- | :-- | :-- |
| `cc307c82` | Old controllers, contracts, middleware, JWT and `X-Admin-Key` sign-in, start-up code | `Controllers/V1`, `HostingV1`. Every environment now runs the new API |
| `85e8ef8d` | Repositories, `UnitOfWork`, Dapper and read queries, identity services, background jobs, caches, two Mongo stores, fund sync and classification, unused scrapers | `Persistence/Sql`, `ReadServicesV1`, `IdentityV1`, `AdminV1`, `CachingV1`, `NoSqlV1`, `Outbox` |
| `80488101` | `Features`, old interfaces, models, exceptions, `Result<T>`, old Shariah services | `Application/V1` |
| `f7ca3c83` | Old fund, sector and valuation services and value objects | `Domain/*/Rules` |

## What stays from the old code

- **The old schema**, for its migration files and for the tests of `Meezan.Migrate`: `ApplicationDbContext`, `DesignTimeDbContextFactory`, `ApplicationUser`, `Domain/Entities`, `Domain/Enums`, `Domain/Events`, `Domain/Primitives`, `Persistence/Configurations`, `Persistence/Migrations`. The running API never opens it. It can go once the live move is done.
- **Clients and parsers of the sources**: SNDUK, TradingView, Mubasher, Starta prices, the Shariah feed, the Excel index files.
- Shared pieces: `ApiResponse`, `ValidationBehavior`, `ArabicTextNormalizer`, `ShariahBoardDetector`.

## Rules that did not come over

These were not carried over. The first two change what a user may see, so the owner should know them.

| Old rule | Now |
| :-- | :-- |
| A member of EGX 33 without other data counted as Shariah compliant | Unknown until a source or a standard says so, by the rule of 23 December: one trusted source or one of the six standards |
| A sector's change used weights with a cap of 35% for one share | Weighted by market value without a cap |
| Failing every standard meant not compliant | Unknown, unless a source or the activity says no |
| "Cheap", "fair" or "expensive" with a tolerance around fair value | The gap in percent only |
| Keywords that sort funds could be edited for each category, and turned off | The same keywords, fixed in `FundClassifier` |
| An index file whose weights do not add to 100 gave a warning | The index list shows the sum |
| A wait of 30 seconds before asking again for one fund | At most 3 funds a request, a pause between questions, and one run of a job at a time |
| Logos were downloaded from the source | Approved files in the repository |
| `X-Admin-Key`, and a header that skipped the request limit for load tests | Removed: an admin signs in, and nothing skips the limit. `tools/load-test` will meet it |
| Sign-in with Google, Facebook or X; a code by SMS or email as the second step | Not in the app contract. Needs a decision by the owner |

## Old tests

Before the removal `Meezan.Infrastructure.Tests` had 541 tests and **55 already failed**: 22 did not find a field, or got an object where they expected a list; 8 needed a connection string that this checkout does not have; the other 25 were not traced. Whether they failed before the new API existed was not checked. After it, 47 tests are left and all pass. They cover what stays: `SndukFundClientTests`, `ExcelHeaderDetectorTests`, `ExcelParserWeightTests`, and `MarketSourceParserTests` with three parser tests taken from `StartaAndMubasherScraperTests` and `BackgroundServicesScheduleTests`.

`→` names a class in `backend/tests/Meezan.V1.Tests`. **Ported** means written for this removal, because no V1 test had the rule.

### Shariah verdict

| Old tests | Now |
| :-- | :-- |
| `ShariahVerdictServiceTests`: worked examples (Fwry, Miph), limits | **Ported** → `ShariahStandardsTests.Names_the_standards_that_pass` |
| Missing debt, revenue or both | **Ported** → `ShariahStandardsTests.A_missing_ratio_decides_nothing` |
| Activity prohibited | → `ShariahDecisionTests.A_prohibited_activity_overrides_everyone` |
| Doubtful opinions (also in `ShariahOverallVerdictTests`, `ShariahStandardsEvaluatorTests`) | **Ported** → `RefreshTests.A_doubtful_opinion_votes_for_neither_side` |
| Edited ratio wins and flips the verdict | → `AdminShariahTests.Ratios_set_by_hand_decide_by_the_standards_and_are_reported`, `A_state_set_by_hand_survives_opinions_and_recompute_until_released` |
| `ShariahOverallVerdictTests`: other sources, change of opinion | → `ShariahDecisionTests`, `AdminShariahTests.One_source_saying_compliant_decides_until_it_changes_its_mind` |
| `ShariahStandardsEvaluatorTests`: thresholds, missing values | **Ported** → `ShariahStandardsTests` |
| EGX 33 membership, "failing all standards" | Rule changed, see above. → `ShariahDecisionTests.Failing_the_standards_alone_is_unknown` |
| Stored details, `ShariahSnapshotTests` | → `MarketTests.The_shariah_report_names_who_decided_and_uses_the_newest_standards`, `AdminShariahTests` |

### Fair value

| Old tests | Now |
| :-- | :-- |
| `FairValuePremiumTests`: sign of the gap | → `FairValueTests.Peg_comes_first_and_graham_follows` (one below and one above) |
| No price or no value | → `FairValueTests.No_price_no_value`, `A_loss_or_negative_book_value_has_no_graham_value` |
| Tolerance around fair value | Not carried over |
| `JwtAndPegTests.PegCalculator_…` | → `FairValueTests.Graham_alone_when_peg_or_growth_is_not_positive` |

### Fund classification

| Old tests | Now |
| :-- | :-- |
| `FundClassificationRulesTests`, `FundAutoClassificationTests`: index and sector words, conflicts, name against description, kinds, silver, unknown kind | **Ported** → `FundClassifierTests` |
| A manual choice wins; `FundAutoCategorySynchronizerTests` | → `FundRefreshTests.The_automatic_category_respects_people_and_exact_choices` |
| `FundClassificationTreeTests`: slugs, moving under itself | → `FundAdminTests.A_category_lives_from_creation_to_merge` |
| Depth limit of six, restoring a deleted node, rules edited for a node | Not carried over |
| `AdminFundClassification…`, `AdminFundTypes…`, `AdminFundsMembership…`, `FundClassificationRouteTests`, `FundClassificationMigrationTests`, `FundEffectiveClassificationIntegrationTests`, `DynamicClassificationFilterTests` | → `FundAdminTests`, `MarketTests.Fund_groups_count_their_own_funds_and_everything_below` |

### Sign-in and security

| Old tests | Now |
| :-- | :-- |
| `AuthFlowTests`: register, rotation, reuse, sign-out | → `AuthTests.A_new_account_needs_the_emailed_code…`, `A_refresh_token_works_once_and_reuse_ends_the_whole_session`, `Signing_out_ends_the_refresh_token` |
| Holdings of another user | → `MoneyTests.Another_users_rows_do_not_exist_for_you`, `CommitmentTests.Another_users_commitment_is_not_found` |
| `AuthSecurityTests`: lockout, reset, two steps | → `AuthTests.Five_wrong_passwords_lock_the_account…`, `A_forgotten_password_is_replaced…`, `Two_step_verification_asks_for_a_code…`, `A_password_reset_never_skips_the_second_step` |
| `JwtAndPegTests`: refresh token stored as a hash | **Ported** → `AuthTests.Tokens_carry_no_email_and_the_database_keeps_only_a_hash` |
| Expiry and roles in the token | → `AuthTests.An_access_token_expires`, `RouteGuardTests.Admin_paths_need_the_admin_role` |
| Outside sign-in, `LoadTestRateLimitBypassTests` | The feature is gone |

### Everything else

| Old tests | Now |
| :-- | :-- |
| `FundReturnCalculatorTests` | → `FundNumbersTests`, `PriceChartTests` |
| `FundCandidateScorerTests`, `FundPercentileRankerTests`, `FundBucketCandidateFilterTests`, `FundRecommendationsReadServiceTests`, `RecommendFundsQueryHandlerTests` | → `FundNumbersTests.The_rank_uses_the_same_three_years_as_the_page`, `AssistantTests.The_plan_names_funds…`, `Alternatives_respect_the_shariah_answer`. The rank is now the formula of the product spec, not percentiles |
| `FundPriceSyncTests`, `FundSyncCharacterizationTests`, `FundPriceHistoryBackfillTests`, `FundCatalogUpsertHelperTests`, `FundRegressionTests` | → `FundRefreshTests`, `FundPriceTests` |
| `FundSyncRunLeaseTests`, `SingleFundRunGuardTests`, `JobScheduleAndSettingsTests`, `JobSettingsRouteSnapshotTests`, `BackgroundServicesScheduleTests`, `ScrapingSnapshotTests` | → `JobTests`, `JobTimingTests`, `RefreshTests` |
| `FundLogoStorageTests` | The feature is gone |
| `IndexStockLookupTests`, `IndicesSnapshotTests` | → `AdminIndicesTests` |
| `IndexWeightValidatorTests`, `SectorWeightCalculatorTests` | Not carried over |
| `SectorDailyServiceTests`, `SectorsSnapshotTests`, `SectorsPerformanceIntegrationTests` | **Ported** → `MarketTests.A_sectors_change_is_weighted_by_market_value`; the change is computed when it is read |
| `MarketSnapshotsSnapshotTests`, `MubasherMarketSnapshotParserTests` | → `RefreshTests.Index_values_come_from_the_scan_and_the_socket`; that Mubasher page is no longer read |
| `AdminStocksManagementSnapshotTests`, `RemovalCandidatesSnapshotTests`, `StocksSnapshotTests`, `AdminFundsSnapshotTests`, `FundsRouteSnapshotTests` | → `AdminStocksTests`, `FundAdminTests`, `MarketTests` |
| `FusionCacheMarketServiceTests`, `FundCacheIntegrationTests`, `TargetDesignVerificationTests`, `DddAndCachingUnitTests` | → `Meezan.Storage.Tests/Caching` and `Outbox` |
| `ArchitectureTests`, `DependencyInjectionComparisonTests`, `ResultPatternFoundationTests`, `FoundationBehaviorsTests` | → `Meezan.ArchitectureTests`, `HandlerGuardTests`, `SqlGuardTests`, `RouteGuardTests` |

Removed from `Meezan.ArchitectureTests`: two tests about types that no longer exist. A third, which refused the old `Result<T>`, now demands `ApiResponse` from every handler.

## Fund details, removed on 24 December 2026

Owner decision: the pull is on prices only, with a separate check for funds we do not have.

| Removed | Now |
| :-- | :-- |
| `RefreshFundDetails`, job `fund-details`, `POST /admin/funds/refresh/details` | Nothing refreshes names, fee, size, risk, category, descriptions, analysis or similar funds. The admin form changes what it owns |
| `FillFundHistory`, job `fund-history`, `POST /admin/funds/refresh/history` | Nothing. The public pages carry only the latest price |
| `FundApiClient`, its answer shapes and tests: the source's `/api/*`, which its robots.txt forbids | `FundPageClient` and `FundPageParser` read the public pages |
| `AddNewFunds`, which added every fund it did not know | `CheckNewFunds` reports, `AddFunds` adds by code |
| `GetAnalysisAsync`, `GetSimilarAsync`, `SourceFundAnalysis`, `FundScores` and their answer shapes in the client | Nothing. Stored analysis and similar funds stay in `fund_details` |
| The source's yearly returns written by the price job | Returns come from our own prices only |

Stored columns and documents were not touched. An old `JobSettings` row of a removed job is ignored.
