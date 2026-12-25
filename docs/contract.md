# Build contract

Working file for the mobile app build (2026-12-24). It fixes what the parallel parts share. **Only the integrator changes it.** The product rules are in `CLAUDE.md`, the plan in `plan.md`, the reference UI in `docs/reference/app-prototype/index.html`. Types: `packages/core/src/contracts/{common,account,money,assistant,market}`.

## 1. API

Base `/api/v1`. JSON camelCase, **null and undefined properties are omitted**. Success `{ message, traceId, data }`, message-only writes `{ message, traceId }`, errors `{ message, traceId, code? }` with 400, 401, 403, 404, 409, 422, 429. `message` is Arabic or English by `Accept-Language` (`ar` default, `en`), and so is every `name`. Numbers are numbers, percentages are percent points (12.5 means 12.5%). Lists are `PageDto<T>`, `pageSize` at most 50.

Public: everything under `/market`, `/legal`, `/assumptions`. Everything else needs a bearer token.

| Method and path | Body or query → data |
| :-- | :-- |
| POST `/auth/register` | RegisterBody → message (a 6-digit code is emailed) |
| POST `/auth/verify-email` | VerifyCodeBody → SessionDto |
| POST `/auth/resend-code` | `{ email }` → message |
| POST `/auth/login` | LoginBody → LoginResultDto |
| POST `/auth/google` | GoogleLoginBody → LoginResultDto |
| POST `/auth/2fa/login` | TwoFactorLoginBody (a recovery code also works) → SessionDto |
| POST `/auth/refresh`, `/auth/logout` | `{ refreshToken }` → SessionDto, message |
| POST `/auth/forgot`, `/auth/reset/verify`, `/auth/reset` | `{ email }`; VerifyCodeBody → `{ resetToken }`; `{ email, resetToken, password }` → SessionDto |
| POST `/auth/password` | `{ current, next }` → message |
| POST `/auth/2fa/setup`, `/auth/2fa/enable`, `/auth/2fa/disable` | → TwoFactorSetupDto; `{ code }` → `{ recoveryCodes: string[] }`; `{ password, code }` → message |
| GET, PUT `/me` | AccountDto; UpdateAccountBody (PersonalDetailsDto plus `acceptedTermsVersion` and `acceptedPrivacyVersion`, required only while `needsDetails` is true) → message |
| DELETE `/me` | `{ password }` → message |
| GET `/me/export?parts=expenses,commitments,savings,profile` | text/csv, UTF-8 with BOM |
| GET, PUT `/settings` | UserSettingsDto |
| GET `/home` | HomeDto |
| GET, PUT `/money/setup` | MoneySetupDto; MoneySetupBody → MoneySetupDto |
| GET, PUT `/money/income-sources` | IncomeSourceDto[] |
| POST `/money/payments`; DELETE `/money/payments/{id}` | PaymentBody → MoneyWriteResultDto; undo of the latest payment only |
| GET `/money/categories` | CategoryDto[] |
| GET `/money/expenses?from&to&categoryId&page&pageSize` | PageDto<ExpenseDto> |
| POST `/money/expenses`; PUT, DELETE `/money/expenses/{id}` | ExpenseBody → MoneyWriteResultDto. Same clientId again returns the first result |
| POST `/money/expenses/bulk` | BulkExpensesBody (at most 200) → MoneyWriteResultDto |
| GET `/money/expenses/usual` | UsualExpenseDto[] (at most 5, the user's own most recorded items with the average paid in 90 days; empty at first) |
| GET `/money/stats?unit` | StatsDto |
| GET `/money/stats/breakdown?unit&key&parentId` | BreakdownSliceDto[] |
| GET `/money/month`; POST `/money/month/close` | MonthSummaryDto; moves what is left to savings → MoneyWriteResultDto |
| GET, POST `/money/commitments`; PUT, DELETE `/money/commitments/{id}` | CommitmentsDto; CommitmentBody → `{ id }` |
| POST, DELETE `/money/commitments/{id}/payment` | mark this month paid (PayCommitmentBody, optional: `amount` for a credit card only), undo → MoneyWriteResultDto |
| POST, DELETE `/money/commitments/{id}/set-aside` | mark this month's share as set aside, undo → MoneyWriteResultDto; 409 when there is no share |
| POST `/money/commitments/{id}/payout` | gam'eya payout goes to savings → MoneyWriteResultDto |
| GET, POST `/money/savings`; PUT, DELETE `/money/savings/{id}` | SavingsDto[]; SavingsBody → `{ id }` |
| POST `/money/emergency/transfer`; DELETE `/money/movements/{id}` | TransferBody: hand to fund → MoneyWriteResultDto (id = movement); undo of any movement |
| PUT `/money/emergency`; POST `/money/emergency/move` | TransferBody: what is already in the fund → message; EmergencyMoveBody: between savings and the fund → MoneyWriteResultDto (id = movement) |
| POST `/money/cover` | CoverBody: money that is not income, from the emergency fund, savings, an earlier reserve or borrowed → MoneyWriteResultDto (id = movement). 422 when the source holds less |
| GET `/assistant`, `/assistant/emergency`, `/assistant/gap`, `/assistant/health` | AssistantDto, EmergencyDto, GapDto, HealthDto |
| GET, PUT `/assistant/assessment` | AssessmentDto; `{ answers }` partial |
| GET, PUT `/assistant/plan` | InvestmentPlanDto (404 until answered); PlanAmountsBody |
| GET `/assistant/funds/{bucket}` | FundPickDto[] (6) |
| POST `/assistant/purchases` | PurchaseBody → `{ id }` |
| GET, POST `/assistant/decisions`; DELETE `/assistant/decisions/{id}` | SavedDecisionDto[]; SaveDecisionBody |
| GET `/assumptions` | AssumptionsDto. `rates` holds the constants the tools name in their result, each with its value and date; one the admin has not set is left out, and the tool then asks for it: `inflation`, `safeReturn` (after tax), `fixedIncome`, `certificate`, `bill91` `bill182` `bill273` `bill364` (before tax), `usd` `eur` `sar` `aed` `kwd` (pounds for one unit, the price banks buy at), `schoolFees` |
| GET `/market/stocks` | StockQuery → PageDto<StockRowDto> |
| GET `/market/stocks/facets` | same filters → StockFacetsDto |
| GET `/market/stocks/{ticker}`, `/chart?range`, `/shariah`, `/sector-medians` | StockDetailDto, ChartDto, ShariahReportDto, SectorMediansDto |
| GET `/market/indices`, `/market/sectors` | IndexRowDto[], SectorRowDto[] |
| GET `/market/indices/{code}/chart?range` | ChartDto |
| GET `/market/map?of=indices or sectors or index:{code} or sector:{id}` | MapTileDto[] |
| GET `/market/funds/categories` | FundCategoryDto[] |
| GET `/market/funds` | FundQuery → PageDto<FundRowDto> |
| GET `/market/funds/{code}`, `/chart?range`, `/about` | FundDetailDto, ChartDto, FundAboutDto |
| GET `/market/gold`, `/market/gold/chart?range` | GoldDto (404 until a price is known); ChartDto of the sell price of 21 |
| GET `/market/search?q` | SearchDto, 5 of each |
| POST `/market/purification` | PurificationBody → PurificationDto |
| GET, PUT `/portfolio/picks` | `{ tickers: string[] }` |
| POST `/portfolio/rank` | RankBody → RankDto, the user's own picks in the order of the calculation |
| POST `/portfolio/optimize` | OptimizeBody → OptimizeDto |
| GET, POST `/favourites`; DELETE `/favourites/{kind}/{code}` | FavouriteDto[]; `{ kind, code }` |
| GET `/favourites/dividends` | FavouriteDividendDto[]: coming dividends of the saved stocks, nearest first. The app decides when to tell; the switch lives on the phone |
| GET, POST `/alerts`; PUT, DELETE `/alerts/{id}` | AlertDto[]; `{ kind, code, rule, threshold }`; `{ isOn }` |
| GET `/notices` | NoticeDto[] |
| POST `/support`; POST `/devices` | SupportMessageBody; `{ token, platform }` |
| GET `/legal/{kind}` | LegalDocumentDto |

Admin endpoints live under `/api/v1/admin/...`, role Admin.

## 2. Money rules

Shared cases: `packages/core/src/money/cases.json`, run by both Vitest and xUnit. All amounts are EGP rounded to the piaster; shown rounded to the pound.

- **Period.** Starts at the latest `salary`, `job` or `ownerDraw` payment and goes on until the next one; no payday is asked for or guessed (owner, 2026-12-24). With only daily income it is the calendar month. Before the first payment it starts on the setup day. `expectedEnd` is one month after the start.
- **income** = payments of this period that stayed with the user, plus what was carried over. **Nothing else: 8,000 recorded shows 8,000**, whatever the kind of income.
- **reserve of a commitment per month** = `ceil((amount − reservedSoFar) ÷ months until due)`, at least 1 month; monthly ones reserve the amount when due next month or sooner; gam'eya its instalment while running. A paid commitment keeps its reserve for the month and no more.
- **inHand** = income + taken from savings or borrowed − all expenses − commitments paid this period − moved to savings. It may be negative.
- **reserved** = this month's reserves not yet paid. Shown under inHand, never subtracted from it.
- **Division of the money in hand** (owner, 2026-12-24; HomeDto `division`, omitted before there is any money): `reserved` + `emergency.amount` + `left` = inHand, always. It is a division, not a deduction. Spending takes from `left`, then from the emergency part (fact `spent`), and money that is not income is never asked for the fund, then `left` turns negative. `toCover` is what spending took from the commitments or beyond the money in hand; money for commitments that has not arrived yet is not an overspend. Rule: `divideMoney`. `isFundFull`: the target is reached. `isOverHalf`: the reserve is above half of the income.
- **Tasks of the month** (`division.tasks`, rule `monthTasks`): one per commitment due this month, in the order to do them: overdue, then credit cards and debts above 23%, then by due date. Done ones stay until the next month starts and keep their place.
  - `pay`: due before the month ends, or monthly. POST and DELETE `/payment`. `amount` is what leaves the hand; `total` is the whole payment when earlier months already hold a part.
  - `setAside`: this month's share of something due later. POST and DELETE `/set-aside`. **The money stays in hand and in `reserved`**: the mark only says that the person put it apart, so nothing else changes. Shares count from month to month even without the mark, as before.
  - Overdue: the due day passed, or, when the day is not known, its month.
- **essentials need** = essentials spent + monthly reserve. Estimates never enter this month's numbers.
- **extrasLimit** = max(0, min(30% × income, 80% × income − essentials need)).
- **savingsTarget** = 20% × income. **savingsExpected** = max(0, income − essentials need − extras spent).
- **Warnings** are returned by the write that crosses the line, never block it: `extrasOverLimit` when extras spent passes the limit or passes it further; `essentialsOver80` when essentials need passes 80% of income. The app shows the extras limit only after it is passed. Notices are `dueSoon` and `extrasOverLimit` (`amount` is how much over).
- **Usual month:** `surplus = usual income − essentials − monthly reserve − usual extras limit`. Negative before extras means a monthly shortfall.
- **Emergency:** months = salary 3, daily 4, freelance or business 9 (salary beside others counts as salary); with dependants at least 6; plus 3 if no second income; at most 12. target = (essentials + monthly reserve) × months, and never less than one month of the usual income, for someone who spends little or nothing on essentials (0 is a real answer). One month of need = target ÷ months. saved = the emergency fund's own balance, never savings.
- **Emergency transfer** (`emergencyTransfer`, the only source of the amount on home, in the assistant and on the emergency page) = a percentage of what arrived this month and stayed, without what was carried over, rounded to 50.
  - 20% below one month of need, 15% below a third of the target, 10% below two thirds, then 5%, 0 when full. Without a salary, 5 points more until three months are covered. Coverage is measured as the month began.
  - A monthly reserve above 36% of the income halves it, above 43% quarters it, and above 50% stops it (`overHalfReserve`) (the larger of the usual income and what is there this month).
  - Never more than half of what is left after the reserve and the usual essentials. While essentials are a guess, half of what arrived stands in for them. Irregular income that arrived in part and leaves nothing gives `waitsForMore`.
  - A debt above 23%, once a month is covered, takes half: `payHighDebt` carries that half in `amount`.
  - Due = planned − already moved this month, so later income adds only its own part. After money was taken from the fund (`taken`), nothing is due in the same month. `facts` say why.
  - The investing plan keeps the share `min(1, percentage ÷ 20)` of the usual surplus for the fund.
- **Emergency fund** (owner, 2026-12-24): its own balance (`money.EmergencyAccounts`), outside savings, their total and the investing plan. Health, stress test, next step and the plan's coverage read it.
- **Money that is not income** (`/money/cover`): raises inHand only. Income, limits, the emergency percentage and statistics stay, and no month starts. `borrow` creates the commitment in `debt` (default: once, next month); it asks for nothing in the month it was borrowed unless it is due before that month ends.
- **Next step,** first that applies: setup, closeGap (usual shortfall), coverOverspend (`toCover` above 0), slowExtras (over the limit), dueSoon (within 2 days), payHighDebt (rate > 23%, a surplus, and either a month is covered or nothing is due to the fund), fillEmergency (the amount in `division.emergency`), saveAnything (surplus 0), startInvesting, onTrack.
- **Editing old data:** an expense dated in an earlier period changes that period only.
- **Investment plan:** `CLAUDE.md` §4.1 to §4.3; reference implementation is `alloc()` in the prototype.
- **Fair value:** PEG value = price ÷ PEG when PEG and growth are positive, otherwise Graham `√(22.5 × EPS × BVPS)`. No ratio when P/E is under 1 or the share is quoted in dollars.
- **Shariah:** compliant if any trusted source or any of the six standards says so and the core activity is not itself prohibited; nonCompliant if a source or the activity says so; otherwise unknown. `decidedBy` names who said compliant.

### Clarifications

- `everyMonths: 0` means the commitment is paid once; it is allowed everywhere, storage included.
- The 3 extra emergency months need dependants as well as no second income.
- Suggested transfers never pass what is missing in the fund or what is in hand after the commitments, even after rounding.
- Health score (proposal, owner to approve): emergency 30 = saved ÷ target; debt 25 full up to 36% of income and 0 at 50%; surplus 25 full at 20% of income; plan 20 falls as extras pass their limit.
- `POST /auth/reset` returns no `data` when the account has 2FA: the password is changed and the user signs in normally.
- A payment that starts a period without `leftover` carries nothing over, so the app always asks and sends it.
- `monthTrend`: spending totals of up to 6 periods, oldest first, the running one last.
- `noCommitments` with either value closes the commitments question in setup.
- `SavingsBody.place` codes: bank, home, wallet, withinYear, later, unknown, bars, jewellery, goldFund, moneyMarket, equityFund, stocks. 
- **No invented money.** Everybody starts at 0 until they record a payment. A month in which nothing arrived has no leftover question.
- With income 0 there are no limits and no limit warnings (`extrasLimit`, `savingsTarget` and `savingsExpected` are 0), and the next step is `recordIncome`, before `coverOverspend`.
- Covering from the reserve can use only what earlier months set aside; this month's part is still in hand. More gives 422.
- Weekly statistics leave out rent; weeks start on Saturday. 14 days, 8 weeks, 12 months, 5 years.
- **Portfolio models** (shared cases `optimizePortfolio` and `rankStocks`; both sides must give the same split):
  - Weekly returns over the last three years, share and EGX 30 read on the same days. Daily returns bias the beta of thinly traded shares. Without two years of EGX 30 the answer is 422 `MarketHistoryMissing`; no other index stands in.
  - Beta, alpha and own variance by regression; figures × 52. The safe rate is `riskFree.net` (an admin value, never asked), turned into a weekly rate × 52: 20% a year is 18.26%.
  - Expected return = trusted part of alpha + beta × return of EGX 30 + cash dividends of the last year ÷ price (at most 15%). The trusted part is `τ² ÷ (τ² + error²)`, where τ² is the spread of alphas over all measured shares less what chance explains.
  - Single index: ranked by excess return ÷ beta, cut-off C*, `Z = β ÷ own variance × (value − C*)`. Constant correlation: ranked by excess return ÷ volatility, average correlation of the picks. Elton, Gruber and Padberg, no short sales.
  - Then the cap (never under an equal split; what is above it goes to the others, then to the next in the order), whole shares, and the rest stays cash.
  - Refused, with a reason: `noHistory`, `shortHistory` (under two years), `thinTrading` (a new price in fewer than 60% of sessions, or 30 days of silence), `brokenHistory` (down over 25% or up over 40% between two sessions), `foreignCurrency`.
  - The app says who is higher in the calculation, never which to buy.
- A fund list may be empty for a Shariah-only user (capital_preservation has none today); the app says so.
- Google sign-in has no endpoint yet; the button says it is coming.
- `ruleCode`: shortHorizon, smallAmount, age50, age60, 100MinusAge, vanguard40, fifty, 110MinusAge, vanguard60, 120MinusAge, vanguard80, buffett90.
- `capacityReasons`: needSoon, horizon, income, onlyIncome, age, emergency.

- **Users moved from the old site** have no name, birth year or gender and accepted no terms. Every SessionDto and `GET /me` then carries `needsDetails: true` (omitted otherwise) and AccountDto has no `details`. `PUT /me` with the current terms and privacy versions opens everything at once, with no new sign-in; missing or old versions answer 400 `termsRequired`. Until then every personal endpoint answers 409 `detailsRequired`, never a session error, and a new personal endpoint is closed by default. Open: `/auth/*`, `/me`, public `/market`, `/legal`, `/assumptions`, `/admin/*`.

- **Fund returns** come from our own cleaned prices only, by the chart's rule: `returnYtd` (this year, the only return sent, the default number and sort everywhere). When our prices begin inside the year, `returnYtd` counts from the first one and `chartRanges` has no `thisYear`; the app says so. `priceOn` is the day of the price; the app shows it and never presents an old change as today's. `chartRanges` lists only ranges that hold at least two prices, so an offered range always opens.
- **Dividends** (StockDetailDto `dividends`, newest first, at most six): `exDay` is the first day the share trades **without** the cash, so whoever held it at the end of the session before gets it; checked against closes, which fall by the amount on that very day. `paidOn` is the day of payment as stated. No `dividends` means nothing is known, never that the company does not pay. Amounts above half of the price and shares priced in dollars are not sent.
- **Chart events** (ChartDto `events`, stocks only): `dividend` with `amount`, `split` with `ratio` (0.5 is one free share for each held). Splits are worked out from prices, never an announcement; `isApproximate` means the day may be a few days off.
- **One source per stock history:** a series never mixes two price levels. When the source corrects old prices by one ratio the whole history is replaced and the event is kept.
- **Fund limits** (`/about`): `limits` are what the prospectus allows of each kind (`min` 0 and `max` 100 mean "no such limit"), `isDefensive` marks cash and debt. Empty means nobody checked them yet: the app draws no line and never guesses one from the text. `fundMix` in `packages/core` works out the usual and the rough-market spread. `documents[0]` without a `name` is the prospectus. `similar` are at most five funds of exactly the same kind (category, index, Shariah, currency), best this year first; it may be empty.
- **Fund tree:** passive funds are divided by index: `equity-passive` has one child per index (`equity-passive-egx30`, `-egx33`, `-egx70`, `-egx100`, `-egx35`), funds sit on the children, and FundDetailDto `category` is then the index name ("EGX 33"). The app never asks Shariah or conventional under `equity-passive`.
- **Indices:** `changePct` is omitted when an index falls behind the others or is over 10 days old.
- **Funds:** `changePct` is omitted when the price before the last one is over 10 days older. A fund that was just added may have no `price`, `priceOn`, `returnYtd` or `chartRanges`; it is last in every sort and is not recommended.

- **Gold** (owner, 2026-12-24): one price is stored, 21 karat, as the shop sells (`gold21`) and as it buys (`goldBuy21`), without workmanship. Every other karat is `price21 × karat ÷ 21`, the gold pound is 8 grams of 21 (`goldPrices` in core, `GoldPrices` in C#).
  - The job `gold` reads one public page at 10, 13, 16, 19 and 22 Cairo time. It stores the price only when all of these hold: the page has the shape we know and a time; sell is above buy and they are less than 3% apart; the page's own karats and pound agree with 21 within 0.5%; the price is 2% below to 8% above the world price written on the same page; it is not more than 10% away from a price of the last three days. Otherwise nothing changes, the last good price keeps its time, and `sync-runs?source=gold` says why.
  - The day of a price is the day the source gives, never the day we read it. The last price of a day stays as its close in `price_series` (`gold:21`). The days before our first reading are the published daily prices of another site, taken once; `pastUntil` and `pastSource` say so. Nothing is ever filled from the world price.
  - `changePct` is against the last price before `on`; `changeFrom` is its day. Omitted when that day is over 10 days older, or is one of the days of the other site: the two are a few pounds apart, which is not a change of the price.
  - **Savings by weight:** `grams` (up to 3 decimals) with `karat`, only for `kind: gold` and never with `place: goldFund`. `amount` is then `grams × goldBuy21 × karat ÷ 21` at the price of now, in every total. Without a buy price, saving by weight gives 422 and what is already stored keeps its last value. Taking money out takes grams in the same share; undo gives the same grams back. Money cannot be moved **into** gold by weight (422).
  - `isForWearing` is only for `place: jewellery`. **Zakat** leaves it out, and values gold by weight at the announced price, `gold21`, not at what the shop pays (`zakatableSavings` in core).

- **Error codes (400):** `wrongPassword` on `/auth/password`, `/auth/2fa/disable`, `DELETE /me`; `wrongCode` on `/auth/2fa/enable`, `/auth/2fa/disable`, `/auth/2fa/login`, `/auth/verify-email`, `/auth/reset/verify` and `/auth/reset`. `/auth/2fa/disable` checks the password first. `/auth/login` never says which part was wrong. An unknown email gets `wrongCode`. Too many tries is 429 without a code.
- **Academy (website only, public):** `GET /academy/lessons` is a page of `{ slug, track, trackOrder, sortOrder, title, trackTitle?, summary? }`; `GET /academy/lessons/{slug}` is `{ slug, track, title, body, quiz: [{ text, options, correctOption }], trackTitle?, summary?, visualKey?, actionRoute?, actionLabel? }`.

- **Setup asks for the income only** (owner, 2026-12-24): `pending` is `income` or empty. A salaried user's first `salary` payment answers it: every salary that starts a month becomes the usual income, which feeds the plan only. Essentials are asked right after it (owner, 2026-12-24, the reverse of the morning's rule), can be put off and are therefore not in `pending`. `essentials` is what the user said (`essentialsTold`), without instalments; otherwise the average of what was recorded in the 90 days before the running month, once there are 28 days and essentials on 8 of them; otherwise a guess, half of the income with instalments included (`essentialsEstimated`, EmergencyDto `isEstimate`). When the records are more than 15% away from what was said, `essentialsSpent` carries the recorded average once: the person sends `essentials` or `keepEssentials`. Nothing changes by itself. Accounts moved from the old site start from the number they gave there. Essentials serve the plan, the emergency target and the ceiling of the emergency part; they never lower the money in hand.
- **Daily statistics:** `unit=day` is the last 14 days without rent, and at least 7 days from the first expense on.
- **A company with its own Shariah board** (ADIB, SAUD, FAIT, FAITA, ATLC, AMIA, or a board note at the source) is compliant. Its report has `hasBoard: true` and no standards, sources or ratios, and StockDetailDto has `hasBoard: true`.
- **Google:** the app sends the id token; the server checks it with Google's keys. A new account comes back with `needsDetails`. A Gmail or Workspace address joins the account made with the same email; any other address is asked for its password. An account made this way has no password until `/auth/forgot` sets one.

## 3. Storage

New SQL schema in a new `MeezanDbContext` (`Infrastructure/Persistence/Sql`), local database `MeezanDev`; Mongo database `meezan_dev`. Table list and rules: `plan.md` §4.3 and §4.4. Entities live in `Meezan.Domain/Entities/<Group>`, one type per file, namespace = folder. The old database's classes are in `Infrastructure/OldSchema`, for its migrations and the move tool only.

- Keys: `int` for market tables, `bigint` for user rows, natural key where it is stable and small. User rows carry `UserId nvarchar(450)` with cascade delete.
- SQL schemas: `identity`, `market`, `money`, `assistant`, `app`.
- `Funds.Code` and `Stocks.Ticker` are unique. Routes use them, not ids.
- Display names come from `backend/data/seed/display-names.json`. A missing display name falls back to the official name in SQL.
- Index EGX30TR is not imported.
- Mongo `price_series` document: `{ _id, kind, code, year, days: [ { d, v } ] }`, `d` = day of year, `v` = price, unique `(kind, code, year)`.

**Interfaces agreed between storage and logic** (`Meezan.Application/Common/Interfaces`):

```csharp
// Persistence: one unit of work, repositories hang off it. No SaveChanges on repositories.
public interface IUnitOfWork
{
    IStockRepository Stocks { get; }  IFundRepository Funds { get; }  IIndexRepository Indices { get; }  ISectorRepository Sectors { get; }
    IShariahRepository Shariah { get; }  IMoneyRepository Money { get; }  ICommitmentRepository Commitments { get; }  ISavingsRepository Savings { get; }
    IAssistantRepository Assistant { get; }  IAccountRepository Accounts { get; }  IUserSettingsRepository Settings { get; }  IFavouriteRepository Favourites { get; }
    IAlertRepository Alerts { get; }  ILessonRepository Lessons { get; }  ISystemRepository System { get; }
    void Enqueue(OutboxEvent message);
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    Task ExecuteInTransactionAsync(Func<CancellationToken, Task> work, CancellationToken cancellationToken = default);
}

// Reads: Dapper only.
public interface ISqlConnectionFactory { ValueTask<DbConnection> OpenAsync(CancellationToken cancellationToken = default); }

// Cache: the only entry point. L1 memory + optional L2 Redis.
public interface IAppCache
{
    ValueTask<T> GetOrCreateAsync<T>(string key, CachePolicy policy, IReadOnlyCollection<string> tags, Func<CancellationToken, Task<T>> factory, CancellationToken cancellationToken = default);
    ValueTask RemoveByTagAsync(string tag, CancellationToken cancellationToken = default);
}
// CachePolicy: Market, Detail, History, Reference, User (User never leaves process memory).
// Tags (static class CacheTags): Stocks, Stock(ticker), Funds, Fund(code), Indices, Sectors, Shariah, Assumptions, User(id).
```

Price history is read through `IPriceSeriesReadService.ReadAsync(kind, code, from, to)`.

## 4. Backend rules

`CLAUDE.md` §7, plus: queries use a ReadService that writes its own SQL with named columns and never a `DbContext` or repository; commands take `IUnitOfWork`, `ICurrentUser`, `TimeProvider` and pure services only; handlers hold a constructor and `Handle`; pure money and assistant maths live in `Meezan.Domain/Services` with no I/O. Validation messages in both languages through resource files. Never log bodies, tokens, codes or amounts.

Local settings: `appsettings.Local.json` (git-ignored) with environment name `Local`. Startup stops with an error in `Local` unless every SQL, Mongo and Redis host is this machine. In `Local` emails are written to `backend/.local/mail/` instead of being sent, and all hosted jobs are off. Local API: `http://localhost:5080`.

## 5. Mobile rules

`plan.md` §3 and `CLAUDE.md` §5.1. Expo SDK 58, Expo Go compatible, no custom native modules. Requests only through `src/lib/apiClient.ts`. With `EXPO_PUBLIC_API=mock` the same client answers from `src/lib/mock/` in the shapes above, so screens never know the difference. Default API base for a real device is `EXPO_PUBLIC_API_URL`.

## 6. Where the code is

The folders are described in `CLAUDE.md` §7. Change this contract first, then `packages/core/src/contracts`, then both sides.
