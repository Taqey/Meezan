# AGENTS.md — Meezan Operating Manual

Authoritative operating rules, verification commands, and delivery workflows for agents working on **Meezan** (EGX intelligence, Shariah screening, valuation, and mutual funds platform).

---

## 1. Architecture & Directory Map

```text
Meezan/
├── web/                       # Next.js 16.5 (App Router, React 19, Tailwind CSS 4, Vitest)
│   ├── src/app/               # Routes (/, /markets, /assistant, /tools, /learn, /admin, /login, /register)
│   ├── src/components/        # Shared UI components
│   ├── src/lib/               # API facade + contracts (lib/api/contracts.ts), finance engine, Shariah data, matchers + Vitest specs
│   ├── src/hooks/             # Feature hooks (markets/, assistant/, admin/, tools/)
│   ├── public/                # Static fallback JSON (public/data/) & stock/fund logos (public/logos/)
│   └── AGENTS.md              # Auto-managed Next.js rules — preserve verbatim
├── backend/
│   ├── Meezan.slnx            # .NET 10 solution
│   └── src/
│       ├── Meezan.Domain/         # Pure entities, value objects, enums (zero external deps)
│       ├── Meezan.Application/    # Pure CQRS/MediatR handlers (ApiResponse/ApiResponse<T>), DTOs, interfaces
│       ├── Meezan.Infrastructure/ # EF Core 10, Dapper ReadServices, SQL Server configs, repositories, scrapers
│       └── Meezan.WebApi/         # Thin controllers (IMediator + ILogger), OutputCache, rate limiting, hosting
├── docs/                      # Minimal permanent docs (ARCHITECTURE_STANDARD.md, PRODUCT.md, DESIGN.md, SKILLS.md)
└── .agents/rules/             # Always-loaded rule files (graphify, skills-workflow, responsive-ux)
```

---

## 2. Critical Safety & Product Invariants

1. **Database & API Compatibility:**
   - Local and production configs target a live SQL Server database. Never run destructive migrations, alter existing schema tables/columns, or change public REST route paths and JSON field casings without explicit user authorization.
2. **Secrets & Credentials:**
   - Never echo passwords, WebDeploy credentials, connection strings, or API tokens in chat output or committed files.
3. **`/assistant` Recommendation Boundary:**
   - For `hands_off` users (no experience/time), recommend top real funds per category via `FundRecommenderService` with direct links.
   - For `self_directed` users (experienced/has time), display category percentages, amounts, and market exploration links only — never recommend individual stocks.
4. **Live Market Data Priority & Cache Invalidation:**
   - Live backend API responses (`/api/stocks`, `/api/market-snapshots`, `/api/indices`) always take priority over static fallback JSON (`/data/tv-live-quotes.json`).
   - Scraping runs must evict backend `OutputCache` and clear client GET cache (`clearApiGetCache()`) so fresh quotes appear immediately.
5. **Preserve Generated Files:**
   - Keep `web/AGENTS.md` (`next dev` managed blocks) untouched.
6. **Locked Architecture Rules (Backend + Frontend — Do Not Deviate):**
   - **Backend (`docs/backend/ARCHITECTURE_STANDARD.md`):**
     - Strictly **1 type per `.cs` file**; namespaces match folders.
     - Use **`IMediator` only** (never `ISender`). Controllers inject **only `IMediator` + `ILogger<T>`** and use `ICurrentUser` inside handlers (no `ClaimTypes` in controllers).
     - All **`115/115`** MediatR handlers are **`Handle`-only** (constructor + `Handle`) and return **`ApiResponse`** / **`ApiResponse<T>`** (never legacy `Result<T>`, `object`, or `IReadOnlyList<object>`).
     - All controller actions return explicit **`Task<ActionResult<ApiHttpResponse<T>>>`** or **`Task<ActionResult<ApiHttpMessageResponse>>`** with XML docs, `[ProducesResponseType]`, `ApiErrorResponse`, and `TraceId`; list endpoints return `PaginationDto<T>`.
     - All Dapper SQL aliases must match positional record parameter names verbatim.
   - **Frontend (`web/src/lib/api/contracts.ts`):**
     - Route all API calls through `apiFetch` in `web/src/lib/api.ts`; unwrap via `unwrapApiResponse`, `unwrapPagination`, `unwrapPaginationItems`; surface errors as `ApiError(message, status, traceId)` (and use `formatApiError(err, fallback, true)` in admin hooks).

---

## 3. Fast Verification Commands

| Component | Command | Success Baseline |
| :--- | :--- | :--- |
| **Frontend Tests** | `cd web; npx vitest run` | `16` files, `98` passed, `0` failed |
| **Frontend TypeCheck** | `cd web; npx tsc --noEmit` | `0` errors |
| **Frontend Build** | `cd web; npm run build` | `0` errors (`17/17` static pages generated) |
| **Backend Build** | `dotnet build backend/src/Meezan.WebApi/Meezan.WebApi.csproj -c Release` | `0` errors |
| **Architecture Tests** | `dotnet test backend/tests/Meezan.ArchitectureTests/Meezan.ArchitectureTests.csproj` | `14/14` passed (`0` failed) |
| **Backend Unit Tests** | `dotnet test backend/tests/Meezan.Infrastructure.Tests/Meezan.Infrastructure.Tests.csproj --filter "FullyQualifiedName~ShariahVerdict|FullyQualifiedName~FairValue|FullyQualifiedName~Valuation|FullyQualifiedName~AuthFlowTests|FullyQualifiedName~AuthSecurityTests|FullyQualifiedName~FundAutoClassificationTests|FullyQualifiedName~FundClassificationRulesTests|FullyQualifiedName~FundAutoCategorySynchronizerTests|FullyQualifiedName~Features.Assistant"` | `102/102` passed (`0` failed) |

Run tests and builds after every code change; report only directly observed results after the final edit.

---

## 4. Git, Vercel Subtree & Backend Deploy Workflow

1. **Branches & Remotes:**
   - Develop and commit on `refactor/structure`, merge into `main`, and push `origin main`.
   - Frontend deploys via subtree remote `frontend` (`https://github.com/Taqey/Meezan-Frontend.git`, branch `next-web`):
     ```powershell
     git subtree push --prefix=web frontend next-web
     ```
   - PR URL for Vercel production: `https://github.com/Taqey/Meezan-Frontend/compare/main...next-web?expand=1`.
   - If the background `graphify` git hook leaves `.git\index.lock`, clear it before switching branches (`Remove-Item .git\index.lock -Force -ErrorAction SilentlyContinue`).
2. **Backend Deploy (MonsterASP.NET):**
   - Publish `Meezan.WebApi` in `Release` using WebDeploy profile `site93513-WebDeploy` with `/p:AllowUntrustedCertificate=true` and user-supplied credentials at deploy time.
3. **Knowledge Graph Sync:**
   - Run `graphify update .` after any code modification (AST-only, zero API cost).

---

## 5. Context Pointers (Read Before Acting)

| Document | When to Read |
| :--- | :--- |
| [`docs/SKILLS.md`](docs/SKILLS.md) | **Every task** — mandatory ordered skills playbook (`Phase 0 → 6`) & decision matrix |
| [`.agents/rules/skills-workflow.md`](.agents/rules/skills-workflow.md) | Quick always-loaded mandatory skill sequence |
| [`.agents/rules/responsive-ux-skeletons.md`](.agents/rules/responsive-ux-skeletons.md) | Any `web/` UI, table, filter, or loading state work |
| [`.agents/rules/graphify.md`](.agents/rules/graphify.md) | Codebase discovery (`graphify query/explain/path`) and post-edit `graphify update .` |
| [`docs/PRODUCT.md`](docs/PRODUCT.md) | `/assistant` product behavior and user flows |
| [`docs/DESIGN.md`](docs/DESIGN.md) | Brand colors, typography, light/dark tokens |
| [`docs/backend/README.md`](docs/backend/README.md) | Backend endpoints, CQRS handlers, and scraping subsystems |
| [`docs/backend/ARCHITECTURE_STANDARD.md`](docs/backend/ARCHITECTURE_STANDARD.md) | **Authoritative standard (locked)** — Clean Arch, pure CQRS/MediatR, `ApiResponse`, `PaginationDto`, ReadServices, `14/14` guardrails, frontend contracts, new-feature checklist |
| [`docs/frontend/README.md`](docs/frontend/README.md) | Next.js 16.5 frontend structure, API contract rules, and verification commands |

---

## 6. Communication Style

- Respond concisely in **Egyptian Arabic** (unless the user writes in English), citing exact file paths with clickable `file:///` links and verified command outputs only.
