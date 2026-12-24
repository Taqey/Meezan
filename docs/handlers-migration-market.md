# Old market handlers and what replaced them

Features: Stocks, Indices, Sectors, Shariah, Market, NoSqlMarket, JobSettings, Scraping (old code: `backend/src/Meezan.Application/Features`). New code: `Meezan.Application/V1/Admin`, routes under `/api/v1/admin`, role Admin. "App contract" means a public route of `docs/contract.md`.

54 old handlers became 31 new ones. The old code is still there and nothing in V1 calls its handlers, repositories or `ApplicationDbContext`.

## Stocks

| Old handler | Now | Notes |
| :-- | :-- | :-- |
| `CreateStock` | `Stocks/CreateStock` · `POST stocks/{ticker}` | |
| `UpdateStockMetadata`, `AssignSector`, `RemoveFromSector` | `Stocks/UpdateStock` · `PUT stocks/{ticker}` | One form: names, display names, sector, currency, logo. The ticker cannot change: it is the key of the price history |
| `UpdateStockMarketData` | `Stocks/UpdateNumbers` · `PATCH stocks/{ticker}/numbers` | Ratios, fair value and levels are computed, never typed |
| `UpdateStockDataStatus`, `ConfirmStockRemovals`, `ReactivateStocks` | `Stocks/SetActive` · `PUT stocks/active` | The stored data status is gone: the list computes it (`ok`, `inactive`, `noPrice`, `stale`) |
| `ImportGrowthAndPeg` | `Stocks/ImportGrowth` · `PUT stocks/growth` | PEG is computed from the growth |
| `SyncGrowthAndPeg` | Removed | Its client disguises itself to pass the site's bot protection. Use the import |
| `AddStockToIndex` | `Indices/SetMember` · `PUT indices/{code}/members/{ticker}` | Also changes the weight |
| `RemoveStockFromIndex` | `Indices/RemoveMember` · `DELETE indices/{code}/members/{ticker}` | |
| `GetAdminStocksLookup`, `SearchStocks`, `GetStockDataStatuses`, `GetStockRemovalCandidates` | `Stocks/GetStocks` · `GET stocks?q&state&sectorId` | Four lists of the same rows. At most 50 a page |
| `GetSectorPickers` | `Stocks/GetSectors` · `GET sectors` | |
| `GetIndexPickers` | `Indices/GetIndices` · `GET indices` | |
| `GetStock` | `Stocks/GetStock` · `GET stocks/{ticker}` for the admin form | The public page is `/market/stocks/{ticker}` |
| `GetStocks`, `GetStockSupportResistance` | Removed | App contract: `/market/stocks`, `/market/stocks/{ticker}` |
| `StockSectorAssignedDomainEventHandler` | Removed | The outbox evicts the cache in the same save |

## Indices

| Old handler | Now | Notes |
| :-- | :-- | :-- |
| `UploadIndexFile` | `Indices/ImportMembers` · `POST indices/{code}/members/file` | Same parser. A row without a usable ticker is reported, no longer stored under an invented one. Fills only empty sectors |
| `GetIndexConstituents` | `Indices/GetMembers` · `GET indices/{code}/members` | Public view: `/market/map?of=index:{code}` and `/market/stocks?index=` |
| `GetIndices` | `Indices/GetIndices` · `GET indices` | Public view: `/market/indices` |

## Sectors

| Old handler | Now | Notes |
| :-- | :-- | :-- |
| `GetSectors` | Removed | App contract: `/market/sectors` |
| `RecalculateSectorDailyToday`, `RecomputeSectorDailyRange`, `UpdateSectorDailyConfig`, `GetSectorDailyStatus` | Removed | A sector's change is the average of its stocks by market value, computed when it is read, so there is nothing stored to recalculate or to go stale |

## Shariah

| Old handler | Now | Notes |
| :-- | :-- | :-- |
| `GetAdminShariahOpinions`, `GetShariahOverrides` | `Shariah/GetShariah` · `GET shariah/stocks/{ticker}` | |
| `SaveShariahOverrides` | `Shariah/SaveVerdict` · `PUT shariah/stocks/{ticker}/verdict` | The feed leaves a verdict set by hand alone |
| `ResetShariahOverride` | `Shariah/ReleaseVerdict` · `DELETE shariah/stocks/{ticker}/verdict` | Releases the whole verdict, not one field |
| `UpsertAdminShariahOpinion` | `Shariah/SaveOpinion` · `PUT shariah/stocks/{ticker}/opinions/{source}` | |
| `ImportFaisalOsoulOpinions` | `Shariah/ImportOpinions` · `PUT shariah/sources/{source}/opinions` | The lists come in the request, not from a file on the server |
| `RecomputeVerdicts` | `Shariah/RecomputeVerdicts` · `POST shariah/recompute` | |
| `RefreshShariahData` | `Sync/RefreshShariah`, job `shariah` | Unknown tickers are reported, no longer added as stocks |
| `UploadSourceReportFile` | `Shariah/SaveReport` · `PUT shariah/reports/{source}` | PDF only, checked by content |
| `GetSourcePdfsStatus` | `Shariah/GetReports` · `GET shariah/reports` | |
| `GetSourcePdf` | `Shariah/OpenReport` · `GET shariah/reports/{source}` | Admin only: the app contract has no public report file |
| `SeedShariahMap` | Removed | One-time seed of a bundled file; `Meezan.Seed` fills the data |

Every write that changes a verdict stamps the `shariahChanged` alerts on that stock.

## Market, NoSqlMarket

| Old handler | Now | Notes |
| :-- | :-- | :-- |
| `RefreshMarketSnapshots` | `Sync/RefreshIndices`, job `indices` | Indices only; sector changes are computed |
| `GetMarketSnapshots` | Removed | App contract: `/market/indices` |
| `GetPublicOverview` | Removed | Only the old home page used it; its parts are in the app contract |
| `GetNoSqlHealth` | `Jobs/GetHealth` · `GET health` | SQL Server, MongoDB, Redis and the waiting outbox |
| `GetNoSqlFundHistory`, `GetNoSqlSimilarFundsGraph` | Removed | App contract: `/market/funds/{code}/chart`, `/about` |
| `GetNoSqlStockSnapshot` | Removed | A second copy of the stock page |

## JobSettings, Scraping

| Old handler | Now | Notes |
| :-- | :-- | :-- |
| `GetJobSettings` | `Jobs/GetJobs` · `GET jobs` | |
| `UpdateJobSetting` | `Jobs/UpdateJob` · `PUT jobs/{name}` | Also the schedule, as cron on Cairo time |
| `RunCombinedScrape`, live | `Sync/RefreshQuotes`, job `quotes` | |
| `RunCombinedScrape`, slow | `Sync/RefreshAccounts`, job `accounts` | |
| `RefreshSelectedStocks` | `Sync/RefreshQuotes` with tickers · `POST stocks/refresh` | |
| `GetScrapeStatus` | `Jobs/GetJobs` (running now) and `Sync/GetSyncRuns` · `GET sync-runs` | |
| New: `Jobs/RunJob` · `POST jobs/{name}/run` | | Starts one run in the background |

Jobs are off until turned on in `app.JobSettings`. In Local they cannot start, and no request to a source leaves the machine. The setting that chose the price source is gone: TradingView, then Starta if it is down, then the Mubasher page of the few still missing.

## Old code that V1 still uses

Keep these when the rest is deleted:

- `Infrastructure/Integrations/Scraping/Clients`: `MubasherScraperClient`, `MubasherMarketHtmlParser`, `MubasherBulkSupportResistanceParser`, `MubasherSupportResistanceParser`, `TradingViewScraperClient` (static parser only), `TradingViewScannerParser`, `TradingViewWebSocketIndexClient`, `StartaCompaniesHtmlParser` and their records.
- `Infrastructure/Integrations/Excel`, `Infrastructure/Integrations/Shariah/Clients/ShariahSourceClient`.
- `Application/Common`: `IExcelParserService`, `IStockScraperClient`, `IShariahSourceClient`, `ScrapedMarketData`, `ScrapedSupportResistance`, `MarketSnapshotQuote`, `ParsedConstituentDto`, `ExternalStockMergedDto`, `ExternalSourceOpinionDto`, `ArabicTextNormalizer`, `ShariahBoardDetector`, and `ShariahVerdictService.SanitizeOpinionStatus` (called by `ShariahSourceClient`).
