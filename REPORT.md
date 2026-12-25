# Build report, 24 December 2026

**Summary:** the Meezan app (Expo) now runs on a new backend built from scratch, from sign-up through to markets and decisions. Everything is local, on the `feature/mobile-app` branch, in 97 named commits. **Nothing was pushed or deployed, and the live server was not touched.**

## How to open it

**On the computer (API plus the app in a browser):**

1. The API:
   ```powershell
   $env:ASPNETCORE_ENVIRONMENT='Local'; dotnet run --project backend/src/Meezan.WebApi --urls http://localhost:5080
   ```
2. The app, in a second window:
   ```powershell
   cd mobile; $env:EXPO_PUBLIC_API_URL='http://localhost:5080'; npx expo start --web
   ```
3. Confirmation codes are not emailed. They are written as files in `backend/.local/mail`.

**On your phone, the quickest way, with sample data and no server:** install Expo Go, put the phone on the same Wi-Fi, run this and scan the QR code.

```powershell
cd mobile; $env:EXPO_PUBLIC_API='mock'; npx expo start
```

## What was done

| Part | Result |
| :-- | :-- |
| Database | New SQL Server and MongoDB schemas, built and filled by one command: 260 stocks and 172 funds with the names you approved |
| Cache | Memory plus optional Redis. Personal data never leaves memory |
| Handlers | The 171 old ones are gone, replaced by 153 new ones. Reads use Dapper, writes use EF Core through `IUnitOfWork` |
| Prototype screens | All built: sign-in, home, expenses, assistant and investing, markets, decisions, profile. Arabic and English, light and dark |
| Extras from `CLAUDE.md` | Favourites and alerts, financial health, dividend purification, comparison, stress test, time machine, plan as PDF, and 14 more decision tools (25 open; «أشغّل العربية؟» waits for data) |
| Moving old users | The tool is ready, tested on made-up data only |

### Response sizes

| Request | Old | New |
| :-- | --: | --: |
| A page of stocks | 559 KB | 6.6 KB for 50 stocks |
| A page of funds | 163 KB | 5.1 KB for 50 funds |
| Fund details | 102 KB on average | 0.6 KB, plus 5 KB for the chart |

The old and new pages hold different numbers of rows, so the list comparison is approximate.

## Tests

| Suite | Passed | Failed |
| :-- | --: | --: |
| API | 748 | 0 |
| Storage and cache | 113 | 0 |
| Architecture rules | 12 | 0 |
| Source parsers | 47 | 0 |
| Shared rules (TypeScript) | 306 | 0 |
| App | 76 | 0 |

- **In a browser against the real local API:** sign-up, 6,000 income, 1,900 on coffee, 4,100 left with the warning. About 50 pages opened with no page errors and no sideways scroll.
- **On an Android emulator:** the same path, plus the stock list and a stock page.
- **Checked against my own calculation:** the true loan rate (25.9% for an advertised 14%), zakat and the savings goal. All matched.

## Decisions needed from you

1. **Fund prices are old.** The source itself stops between late October and early November, so the app shows the date of each price. 30 funds have no one-year return. A fresher source is needed.
2. **MediatR licence.** The library asks for a licence in production. Review its terms, or have it replaced.
3. **Financial health out of 100:** emergency fund 30, instalments 25, monthly surplus 25, keeping to the plan 20. Do you approve these weights?
4. **Google sign-in** is hidden because the API does not have it. It needs your Google account.
5. **Terms and privacy** are drafts and need a lawyer before launch.
6. **EGX 33 membership** alone no longer makes a stock Shariah compliant, following your rule of one trusted source or one standard. Do you agree?
7. **Two insurance shares (1% and 1%)** in the net salary tool come from copies of the law that are not on a government site. They need checking.

## Not done or not verified

- **Not tried on a real phone:** fingerprint, screen reader, sharing the PDF and CSV, and speed.
- **Test APKs were built** after this report was first written: the full path was run in a release build on an emulator. Publishing on Google Play still needs your account and signing key.
- **Phone push notifications** need a Firebase account. Notices inside the app work.
- **Updating prices from the sources** was tested on recorded answers, not on the live sources. Every job is off until you turn it on.
- **The new website, the admin screens and the AI statement reader** were not started, because their designs are not approved. The admin API is ready.
- **The first admin** cannot be created through the API. Admin roles only come from moving the old data.
- **The academy is empty:** the API is ready but there are no lessons.
- **Missing data:** price history covers 103 of 260 stocks and stops on 2 December. Faisal Bank's purification rate is missing. Five wrong logos are shown as letters. Six stocks have no name (ACFR, DCCC, EFAC, GEOS, POCO, SIEG).
- **Differences from the prototype:** typed letters do not slide in, the dark theme does not spread from its switch, and copying the two-step key opens the share sheet.

### Failures seen that did not repeat

- Expo Go crashed once on the app's first load in the emulator, with an error from the animation library. It then opened cleanly five times in a row.
- The browser tab crashed twice in the final run. Memory measured afterwards was steady, and the computer had about 1.3 GB of RAM free. The cause is not confirmed.

## Before deploying the backend

- **Deploying it will stop the old website**, which depends on the old API that was removed from the code. The old version is still in git history and on the server.
- Take a backup, then follow `docs/deploy.md` in order. The server refuses to start if a setting is missing, and names it.
- Redis is required if there is more than one server.
- The move tool only counts unless you tell it to write. Income and instalments are not moved, so users are asked for them again.

## Behaviour that changed

- **No invented money:** anyone without a salary starts at 0 until they record money they received.
- **One yearly return for each fund everywhere,** worked out from our own price history. Before, the list said 60% and the chart 46% for the same fund.
- **The order of recommended funds changed,** because it now follows the FairScore formula in `CLAUDE.md`.
- **The old earnings growth sync was removed,** because it disguised itself to get past the site's bot protection. An uploaded file replaces it.

## Key files

- `mobile/README.md`: running the app
- `docs/contract.md`: every API request and the money rules
- `docs/deploy.md`: deployment
- `docs/removed-code.md`: what was removed and what replaced it
- `docs/tools-sources.md`: tax and insurance sources
- `CLAUDE.md`: updated to the current state
