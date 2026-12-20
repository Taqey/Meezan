# Backend Documentation (Meezan .NET 10 WebApi)

The Meezan backend is a modular monolith built on **.NET 10**, **EF Core 10**, **Dapper**, and **SQL Server**, following strict **Clean Architecture** and **Pure CQRS with MediatR**.

> **Authoritative Blueprint:** Always follow [`ARCHITECTURE_STANDARD.md`](./ARCHITECTURE_STANDARD.md) for any new feature or edit. All architectural rules are automatically enforced by `Meezan.ArchitectureTests` (`14/14` passing).

---

## Solution Layout

```text
backend/
├── Meezan.slnx
├── src/
│   ├── Meezan.Domain/              # Pure entities, enums, domain services (zero external deps)
│   ├── Meezan.Application/         # Pure CQRS/MediatR (115/115 ApiResponse handlers), DTOs, ReadService/Repo interfaces
│   │   ├── Common/
│   │   │   ├── Behaviors/          # ValidationBehavior, TransactionBehavior, CacheInvalidationBehavior
│   │   │   ├── Interfaces/         # Repositories, ReadServices, Caching, Integrations, Security, Storage
│   │   │   └── Models/             # PaginationDto<T>, ApiResponse, ApiResponse<T>, IApiResponse
│   │   └── Features/               # Assistant, Auth, Funds, Indices, JobSettings, Learning, Market, Scraping, Search, Sectors, Shariah, Stocks
│   ├── Meezan.Infrastructure/      # EF Core 10, Dapper ReadServices, SQL Server configs, Identity, Scrapers, NoSql
│   │   ├── Identity/               # OAuth, 2FA, PasswordReset, Auth tokens
│   │   ├── Integrations/           # TradingView, Mubasher, Starta, Excel, Shariah PDF storage
│   │   └── Persistence/            # ApplicationDbContext, Repositories, ReadServices
│   └── Meezan.WebApi/              # 30 thin controllers (IMediator + ILogger only), ApiHttpResponse<T>, OutputCache, rate limiting
└── tests/
    ├── Meezan.ArchitectureTests/   # 14/14 NetArchTest & source-level guardrails
    └── Meezan.Infrastructure.Tests/# Unit & integration tests (102/102 core unit suite passing)
```

---

## Non-Negotiable Rules

1. **Dependencies point inward:** `Domain` has zero deps; `Application` never references EF Core, Dapper, Redis, MongoDB, `Infrastructure`, or `WebApi`.
2. **Pure CQRS with `IMediator`:** Zero `ISender` anywhere. Controllers inject only `IMediator` + `ILogger<T>` and never read `ClaimTypes` (use `ICurrentUser` in handlers).
3. **`Handle`-only handlers & `ApiResponse`:** All `115/115` handlers contain only constructor + `Handle(...)` and return `ApiResponse` / `ApiResponse<T>` (zero legacy `Result<T>` in MediatR handlers, zero `object` / `IReadOnlyList<object>`).
4. **Explicit HTTP envelopes:** Controllers return `Task<ActionResult<ApiHttpResponse<T>>>` or `Task<ActionResult<ApiHttpMessageResponse>>` with XML docs, `[ProducesResponseType]`, `ApiErrorResponse`, and `TraceId`. List responses use `PaginationDto<T>`.
5. **One type per file:** Every `.cs` file in `backend/src/` declares at most one type.
6. **Exact Dapper aliases:** SQL column aliases must match positional record parameter names verbatim (e.g., `AS ConstituentsCount` for `IndexSummaryProjection.ConstituentsCount`).

---

## Verification Commands

```powershell
dotnet build backend/src/Meezan.WebApi/Meezan.WebApi.csproj -c Release
dotnet test backend/tests/Meezan.ArchitectureTests/Meezan.ArchitectureTests.csproj
```
