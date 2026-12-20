# AGENTS.md — Meezan Operating Manual

Authoritative operating rules, verification commands, and delivery workflows for agents working on **Meezan** (EGX intelligence, Shariah screening, valuation, and mutual funds platform).

---

## 1. Architecture & Directory Map

```text
Meezan/
├── web/                       # Next.js 16.5 (App Router, React 19, Tailwind CSS 4, Vitest)
│   ├── src/app/               # Routes (/, /markets, /assistant, /tools, /learn, /admin, /login, /register)
│   ├── src/components/        # Shared UI components
│   ├── src/lib/               # API facade, finance engine, Shariah data, matchers + Vitest specs
│   ├── public/                # Static fallback JSON (public/data/) & stock/fund logos (public/logos/)
│   └── AGENTS.md              # Auto-managed Next.js rules — preserve verbatim
├── backend/
│   ├── Meezan.slnx            # .NET 10 solution
│   └── src/
│       ├── Meezan.Domain/         # Pure entities, value objects, enums (zero external deps)
│       ├── Meezan.Application/    # CQRS MediatR handlers, Result<T>, DTOs, interfaces
│       ├── Meezan.Infrastructure/ # EF Core 10, SQL Server configs, repositories, scrapers
│       └── Meezan.WebApi/         # Controllers, OutputCache, rate limiting, hosting
├── docs/                      # Subsystem architecture & domain docs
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
6. **Backend Code Rules:**
   - Single-type files for classes, records, enums, interfaces, and DTOs; MediatR handlers return `Result` / `Result<T>` instead of throwing for expected failures.

---

## 3. Fast Verification Commands

| Component | Command | Success Baseline |
| :--- | :--- | :--- |
| **Frontend Tests** | `cd web; npx vitest run` | `10` files, `75` passed, `0` failed |
| **Frontend Build** | `cd web; npm run build` | `0` errors (`14/14` routes built) |
| **Backend Build** | `dotnet build backend/src/Meezan.WebApi/Meezan.WebApi.csproj -c Release` | `0` errors |
| **Backend Tests** | `dotnet test backend/Meezan.slnx` | Unit tests pass (note: `WebApplicationFactory` snapshot tests have a pre-existing `IDbContextPool` DI validation issue in the test host) |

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
| [`docs/backend/ARCHITECTURE_STANDARD.md`](docs/backend/ARCHITECTURE_STANDARD.md) | **Authoritative backend standard** (Clean Arch, pure CQRS/MediatR, `ApiResponse`, `PaginationDto`, ReadServices, examples) |
| [`docs/backend/REFACTOR_PLAN.md`](docs/backend/REFACTOR_PLAN.md) | Master full-project refactor plan (Backend Phases 0–4 + Frontend Phase 5) |
| [`docs/frontend/README.md`](docs/frontend/README.md) | Frontend subsystem notes |

---

## 6. Communication Style

- Respond concisely in **Egyptian Arabic** (unless the user writes in English), citing exact file paths with clickable `file:///` links and verified command outputs only.
