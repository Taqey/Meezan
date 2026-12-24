# Old fund, account, academy and settings handlers and what replaced them

Features: Funds (77), Auth (22), Profile (6), Learning (6), Settings (4), Search (1): 116 old handlers (old code: `backend/src/Meezan.Application/Features`). They became 27 new admin and academy handlers, listed below, and the app contract covers the rest. Admin routes are under `/api/v1/admin`, role Admin. "App contract" means a public or personal route of `docs/contract.md`.

## Funds: list and details

| Old handler | Now | Notes |
| :-- | :-- | :-- |
| `GetAdminFunds`, `GetClassificationReview`, `GetNodeFunds`, `GetCategoryFunds`, `GetTypeFunds` | `Funds/GetAdminFunds` · `GET funds?q&category&manager&shariah&active&needsReview` | Five lists of the same rows. At most 50 a page |
| `GetAdminFundById`, `GetFundCategories`, `GetFundCategoryOverrides`, `GetFundCategoryStatus` | `Funds/GetAdminFund` · `GET funds/{code}` | A fund has one category; `isManualCategory` says who chose it |
| `UpdateAdminFundDetails` | `Funds/UpdateFund` · `PUT funds/{code}` | Display names, Shariah, visible, risk, fee, minimum, index, logo, description. No import changes these |
| `GetFundStats` | `Funds/GetFundSummary` · `GET funds/summary` | Adds how many need a look |
| `GetFundAssetManagers` | `Funds/GetFundManagers` · `GET managers` | |
| New: `Funds/UpdateManager` · `PUT managers/{code}` | | Names and logo of a company |
| `GetFunds`, `GetFundById`, `GetFundBySlug` | Removed | App contract: `/market/funds`, `/market/funds/{code}`, `/about` |
| `GetFundCompareChart` | Removed | Ask `/market/funds/{code}/chart` once for each fund |

## Funds: one tree instead of three systems

Categories, types and classification nodes said the same thing three times. `market.FundCategories` is the only tree, and a fund sits on one node.

| Old handler | Now | Notes |
| :-- | :-- | :-- |
| `GetAllCategories`, `GetCategoryById`, `GetAdminClassificationTree`, `GetClassificationDeletePreview`, `GetAdminFundTypes`, `GetFundTypeById` | `Funds/GetAdminFundCategories` · `GET fund-categories` | With the funds on each node, and how many were placed by hand |
| `CreateFundCategory`, `CreateClassificationNode`, `CreateFundType` | `Funds/CreateFundCategory` · `POST fund-categories` | |
| `UpdateFundCategory`, `UpdateClassificationNode`, `MoveClassificationNode`, `UpdateFundType`, `MoveFundType`, `ReorderFundTypes` | `Funds/UpdateFundCategory` · `PUT fund-categories/{slug}` | Name, order and parent in one form. The slug cannot change |
| `DeleteFundCategory`, `MergeFundCategories`, `DeleteClassificationNode`, `MergeClassificationNodes`, `DeleteFundType`, `MergeFundTypes` | `Funds/DeleteFundCategory` · `DELETE fund-categories/{slug}?moveTo=` | Moving what it holds and deleting it is the merge |
| `IncludeFundInCategory`, `AssignClassificationFund`, `BulkAddClassificationFunds`, `SetFundType`, `BulkAddFundsToType` | `Funds/AssignFunds` · `PUT fund-categories/{slug}/funds` | 1 to 200 funds |
| `ExcludeFundFromCategory`, `ResetFundCategoryOverride`, `ResetCategoryOverrides`, `BulkRemoveClassificationFunds`, `ResetClassificationFundAssignment`, `ResetFundOverrides`, `ClearFundType` | `Funds/ReleaseFunds` · `POST fund-categories/release` | The fund keeps its category, marked as automatic. Nothing recomputes it: details are no longer pulled |
| `ReclassifyUnclassified` | Removed | A category is guessed once, when a fund is added. `GET funds?needsReview` lists what needs a hand |
| `GetCategoryChanges`, `GetClassificationChanges`, `GetFundTypeChanges` | `Audit/GetAudit` · `GET audit?entity=FundCategory` | One log for every admin change, with before and after |
| `RestoreFundCategory`, `RestoreClassificationNode`, `RestoreFundType` | Removed | A deleted category is gone; the audit log has its names and funds to make it again |
| `SeedMigrateClassification`, `GetClassificationBackup` | Removed | One-time move of the old systems; `Meezan.Seed` and `Meezan.Migrate` do it |
| `GetFundClassificationTree`, `GetFundTypes` | Removed | App contract: `/market/funds/categories` |

## Funds: imports and cache

| Old handler | Now | Notes |
| :-- | :-- | :-- |
| `RunFundPriceSync` | `Sync/RefreshFundPrices`, job `fund-prices` · `POST funds/refresh/prices` | Stores the days we miss from the source's dated history, never its undated current price; returns and rank follow from the stored prices. Writes nothing when less than half of our funds arrive. A price 10 times away from the last one is reported, not stored |
| `RunFundSync` | Removed | Only prices are pulled (owner, 24 December). See `removed-code.md` |
| `CheckNewFunds` | `Sync/CheckNewFunds`, job `new-funds`; `Sync/AddFunds` · `POST funds/found/add` `{ codes, evenIfSame }`; `Sync/DecideFoundFund` · `PUT funds/found/{code}` `{ sameAs }` | The check only reports, each fund once: read it in `GET sync-runs?source=new-funds`. Adding is by code, up to 3 at once, and one that is probably ours needs `evenIfSame`. Closing without `sameAs` means not wanted |
| `BackfillFundPriceHistory`, `FetchFundMissingPrices`, `CommitFundHistoricalData`, `PreviewFundHistoricalData` | `Sync/FillFundHistory` · `POST funds/refresh/history` | By hand only, up to 3 funds at once. Adds missing days and reports how many differ. `overwrite` replaces them. Wrong units and lone spikes are cleaned first |
| `BackfillFundLogos` | Removed | Logos are approved files in the repository; the fund form sets the path |
| `GetFundSyncSettings`, `UpdateFundSyncSettings`, `GetFundSyncStatus` | `Jobs/GetJobs`, `Jobs/UpdateJob` | Same jobs page as the market jobs |
| `GetFundSyncHistory`, `GetFundSyncRunDetails`, `GetLatestFundSyncRun` | `Sync/GetSyncRuns` · `GET sync-runs` | |
| `ClearFundCache` | `Funds/EvictFundCache` · `DELETE funds/cache` | Only for a change made outside this API |
| `RebuildFundCache`, `GetFundCacheStatus` | Removed | The cache fills itself on the next read |

Fund jobs are off until turned on, like the others. Funds are matched by code; SNDUK's own number comes with its list.

## Auth

| Old handler | Now | Notes |
| :-- | :-- | :-- |
| `Register`, `VerifyEmail`, `SendEmailVerification`, `Login`, `VerifyTwoFactorLogin`, `RefreshToken`, `Logout`, `ForgotPassword`, `VerifyPasswordResetOtp`, `ResetPassword`, `ChangePassword`, `SetupTwoFactor`, `EnableTwoFactor`, `DisableTwoFactor` | App contract: `/auth/*` | |
| `GetCurrentUser`, `GetTwoFactorStatus` | App contract: `GET /me` | |
| `UpdateProfile` | App contract: `PUT /me` | The email cannot change, by decision of 24 December |
| `SendTwoFactorLoginOtp` | Removed | A recovery code signs in without the authenticator; an emailed code would weaken the second step |
| `StartOAuth`, `HandleOAuthCallback`, `ExchangeOAuthCode`, `GetOAuthProviders` | **Not carried over** | `CLAUDE.md` §4.9 asks for social login and the app contract has none. Moved users keep their outside sign-ins in the database and can set a password through `/auth/forgot`. Needs a decision by the owner |

## Profile, Search

| Old handler | Now | Notes |
| :-- | :-- | :-- |
| `GetUserProfile`, `SaveUserProfile` | App contract: `/money/setup`, `/money/income-sources`, `/assistant/assessment` | Fields in place of one free JSON |
| `CreateHolding` | App contract: `POST /assistant/purchases` | |
| `GetUserHoldings`, `UpdateHolding`, `DeleteHolding` | App contract: `/money/savings` | |
| `GlobalSearch` | App contract: `GET /market/search` | |

## Learning

| Old handler | Now | Notes |
| :-- | :-- | :-- |
| `GetLessons` | `Academy/GetLessons` · public `GET /api/v1/academy/lessons` | Without the text of the lessons |
| `GetLessonBySlug` | `Academy/GetLesson` · public `GET /api/v1/academy/lessons/{slug}` | |
| `GetAdminLessons` | `Academy/GetAdminLessons`, `GetAdminLesson` · `GET lessons`, `GET lessons/{slug}` | |
| `CreateLesson`, `UpdateLesson` | `Academy/SaveLesson` · `PUT lessons/{slug}` | A new slug is a new lesson |
| `DeleteLesson` | `Academy/DeleteLesson` · `DELETE lessons/{slug}` | |

## Settings

| Old handler | Now | Notes |
| :-- | :-- | :-- |
| `GetAllSettings` | `Reference/GetReference` · `GET reference` | Rates and gold prices, with source and date |
| `UpsertSetting` | `Reference/UpdateAssumption`, `UpdateGold` · `PUT reference/assumptions/{key}`, `PUT reference/gold/{karat}` | Typed and checked. Only rates that the calculations read |
| `DeleteSetting` | Removed | Deleting a rate would break the plans |
| `GetPublicSettings` | App contract: `/assumptions` | |

## Old code that V1 still uses

`Infrastructure/Funds/Clients/SndukFundClient` with `JsonElementExtensions`, and `Application/Common/Models/Funds/Snduk*` with their two JSON converters.
