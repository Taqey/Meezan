# Frontend Documentation (Meezan Next.js 16.5 / React 19)

The Meezan frontend (`web/`) is built with **Next.js 16.5 (App Router)**, **React 19**, **Tailwind CSS 4**, **TypeScript**, and **Vitest**.

> **Authoritative Blueprint:** API envelope conventions and cross-layer rules are locked in [`../backend/ARCHITECTURE_STANDARD.md`](../backend/ARCHITECTURE_STANDARD.md). Preserve `web/AGENTS.md` verbatim.

---

## Directory Layout

```text
web/src/
├── app/                   # Next.js App Router pages (/, /markets, /assistant, /tools, /learn, /admin, /login, /register, /forgot-password, /settings/security, /auth/callback)
├── components/            # Shared UI, auth, shell, assistant, markets, tools, and admin components
├── context/               # AuthContext (session lifecycle + 2FA + OAuth callback)
├── hooks/                 # Feature hooks (markets/, assistant/, admin/, tools/)
└── lib/
    ├── api.ts             # Single HTTP facade (apiFetch, client GET cache, token refresh)
    ├── api/contracts.ts   # ApiHttpResponse<T>, ApiErrorResponse, PaginationDto<T>, ApiError, unwrap helpers
    ├── api/contracts.test.ts
    └── ...                # Finance engine, Shariah data, fund display/description, matchers + Vitest specs
```

---

## API Contract Standard

1. **Always use `apiFetch`** from `@/lib/api` for backend requests — never hardcode ad-hoc `fetch` calls.
2. **Automatic unwrapping:** `apiFetch` automatically unwraps `ApiHttpResponse<T>` (`{ message, traceId, data }`) into `T` while passing through legacy un-enveloped payloads.
3. **Pagination & lists:** Type endpoints returning lists/pages as `PaginatedOrList<T>` and unwrap with `unwrapPagination<T>` or `unwrapPaginationItems<T>`.
4. **Error handling & `TraceId`:** Failed calls throw `ApiError(message, status, traceId)`. In admin hooks, pass `includeTraceId = true` via `formatApiError(err, fallback, true)` so failed operations surface the server `TraceId`.
5. **Live data priority:** Live API responses always take priority over static fallback JSON under `web/public/data/`.

---

## Verification Commands

```powershell
cd web
npx vitest run      # Baseline: 16 files, 98 passed, 0 failed
npx tsc --noEmit    # Baseline: 0 errors
npm run build       # Baseline: 0 errors (17/17 static pages generated)
```
