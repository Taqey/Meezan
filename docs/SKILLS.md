# SKILLS.md — Meezan Ordered Skills Playbook

Use this playbook as the authoritative execution order for all skills in **Meezan**.
Always read the target `SKILL.md` before acting, and follow the phases in strict order without skipping mandatory gates (`Phase 0`, `Phase 4` for UI, `Phase 5`, `Phase 6`).

---

## 1. Mandatory Execution Order (Phases 0 → 6)

### Phase 0 — Graphify Discovery *(Always First)*
Before reading or grepping raw source files to understand architecture, symbols, callers, or relationships:
1. Run `graphify query "<question>"` (or `explain "<concept>"`, `path "<A>" "<B>"`, `section "<heading>"`).
2. Read `graphify-out/GRAPH_REPORT.md` only for broad architectural surveys when targeted queries are insufficient.
3. Open only the exact file lines needed for editing.

### Phase 1 — Entry & Planning
1. **`using-superpowers`** — Entry point; identifies which skills apply to the request.
2. **`brainstorming`** — Required before any new feature, component, or behavior change; align on design and get plan approval before coding.
3. **`writing-plans`** — Convert the approved design into an ordered, verifiable step list.

### Phase 2 — Architecture & Diagrams *(When Designing Modules, APIs, or Schemas)*
1. **`codebase-design`** — Deep modules, clean interfaces, and testability seams.
2. **`archify`** *(when visualizing systems, flows, schemas, or one-page explainers)* — Build code-backed interactive architecture, sequence, data-flow, or ERD diagrams.

### Phase 3 — Implementation *(Select by Task Branch)*
- **Core Logic / Financial Engines / Matchers:**
  - `test-driven-development` — Write failing tests first (red → green → refactor).
- **UI / Pages / Components (Strict Order):**
  1. `impeccable` — Layout, UX copy, loading skeletons, accessibility, polish.
  2. `design-taste-frontend` (`taste-skill`) or `frontend-design` — Anti-slop visual system, responsive grid, zero horizontal overflow.
  - Also obey [`../.agents/rules/responsive-ux-skeletons.md`](../.agents/rules/responsive-ux-skeletons.md).
- **Bugs / Performance Lag / Unexpected Behavior:**
  - `systematic-debugging` — Reproduce and isolate root cause before writing any fix.
- **Backend (.NET / C#) Work:**
  1. `solid` — SOLID, TDD, clean architecture, single-responsibility files (applies to all new/changed code, front and back).
  2. `csharp-expert` — router: picks the exact .NET specialist below.
  3. By sub-task:
     - Refactor / rename / move / extract → `csharp-refactoring` (+ `dotnet-breaking-changes` when the API is visible outside the assembly).
     - Endpoints / OpenAPI / error handling → `dotnet-webapi`.
     - EF Core write side or slow queries → `optimizing-ef-core-queries`.
     - Hot paths / allocations → `analyzing-dotnet-performance`, then `microbenchmarking` to measure.
     - Nullable warnings → `migrate-nullable-references`.
     - NuGet version drift → `convert-to-cpm`.
  4. Tests (xUnit): `test-authoring` (write) → `dotnet-test-runner` (non-obvious filters/coverage) → `test-review` (audit) → `test-evidence` (prove tests catch a change) → `dotnet-testability` (production seams, only with explicit opt-in).
- **Parallel Independent Tasks:**
  - `dispatching-parallel-agents` — Fan out independent tasks cleanly.
- **Creating or Editing Agent Docs:**
  - `writing-for-agents` — Authoring/pruning `AGENTS.md`, `docs/SKILLS.md`, and rules.

### Phase 4 — UI Evaluation & Anti-Slop Gate *(Mandatory for All UI Changes)*
Run after building and starting the UI, before claiming completion:
1. **`impeccable` → `critique` & `audit`**:
   - Score Nielsen heuristics (`0–4`), judge design specificity (generic/AI-slop check), and log every defect as `P0–P3` with its fix.
   - Audit accessibility, performance, and responsive behavior.
2. **`design-taste-frontend` Browser Gate**:
   - Verify in a real browser across `1440px`, `768px`, `390px`, and `320px`.
   - Confirm strict zero horizontal scroll (`scrollWidth <= innerWidth` on page and containers), zero CLS when toggling filters, and clean copy-lint.
   - Report all findings (scores + P0–P3 list) honestly; fix all `P0`/`P1` defects before finishing.

### Phase 5 — Verification & Code Review *(Mandatory Before Claiming Done)*
1. **`verification-before-completion`** — Run tests, production build, and live smoke checks after the final edit; state only directly observed results.
2. **`requesting-code-review`** / **`code-review`** — Review meaningful change sets against repo standards and spec.

### Phase 6 — Graph Sync & Delivery *(Mandatory After Any Code Change)*
1. **`graphify update .`** — Refresh `graphify-out/` (AST-only, zero API cost).
2. **`finishing-a-development-branch`** / **`archify-pr`** *(optional visual PR walkthroughs for material diffs)* — Commit cleanly, merge to `main`, push `origin/main` and `frontend/next-web` when delivering.

---

## 2. Quick Decision Matrix (By Task Type)

| Task Type | Ordered Skill Chain |
| :--- | :--- |
| **New Feature (Full-Stack)** | `graphify` → `using-superpowers` → `brainstorming` → `writing-plans` → `test-driven-development` → (`impeccable` + `design-taste-frontend` if UI) → `verification-before-completion` → `code-review` → `graphify update .` |
| **UI / Page / Component Change** | `graphify` → `using-superpowers` → (`brainstorming` if new) → `impeccable` → `design-taste-frontend` → `impeccable` (`critique` + `audit`) → `design-taste-frontend` (browser gate `1440/768/390/320`) → `verification-before-completion` → `graphify update .` |
| **Bugfix / Lag / Failing Scrape** | `graphify` → `using-superpowers` → `systematic-debugging` → (`test-driven-development` regression test) → `verification-before-completion` → `graphify update .` |
| **Architecture / Refactor** | `graphify` → `using-superpowers` → `codebase-design` → (`archify` if diagramming) → `writing-plans` → `verification-before-completion` → `code-review` → `graphify update .` |
| **Backend Feature / Refactor (.NET)** | `graphify` → `using-superpowers` → `brainstorming` → `writing-plans` → `solid` → `csharp-expert` → (specialist) → `test-authoring` → `dotnet-test-runner` → `verification-before-completion` → `code-review` → `graphify update .` |
| **Backend Performance / Slow Query** | `graphify` → `systematic-debugging` → `analyzing-dotnet-performance` / `optimizing-ef-core-queries` → `microbenchmarking` → `verification-before-completion` → `graphify update .` |
| **Diagrams / Visual Explainers** | `graphify` → `using-superpowers` → `archify` (or `archify-pr` for diffs/PRs) |
| **Agent Docs / Rules** | `using-superpowers` → `writing-for-agents` → `verification-before-completion` → `graphify update .` |

---

## 3. Workspace Skill Path Index

| Skill | Location |
| :--- | :--- |
| `graphify` | `C:\Users\Taqey\.gemini\config\skills\graphify\SKILL.md` |
| `impeccable` | `.agent/skills/impeccable/SKILL.md` |
| `design-taste-frontend` | `.agents/skills/taste-skill/SKILL.md` |
| `frontend-design` | `.agents/skills/frontend-design/SKILL.md` |
| `archify` / `archify-pr` | `.agents/skills/archify/SKILL.md`, `.agents/skills/archify-pr/SKILL.md` |
| `using-superpowers` | `.agents/skills/using-superpowers/SKILL.md` |
| `brainstorming` | `.agents/skills/brainstorming/SKILL.md` |
| `writing-plans` | `.agents/skills/writing-plans/SKILL.md` |
| `codebase-design` | `.agents/skills/codebase-design/SKILL.md` |
| `test-driven-development` | `.agents/skills/test-driven-development/SKILL.md` |
| `systematic-debugging` | `.agents/skills/systematic-debugging/SKILL.md` |
| `dispatching-parallel-agents` | `.agents/skills/dispatching-parallel-agents/SKILL.md` |
| `writing-for-agents` | `.agents/skills/writing-for-agents/SKILL.md` |
| `verification-before-completion` | `.agents/skills/verification-before-completion/SKILL.md` |
| `requesting-code-review` / `code-review` | `.agents/skills/requesting-code-review/SKILL.md`, `.agents/skills/code-review/SKILL.md` |
| `finishing-a-development-branch` | `.agents/skills/finishing-a-development-branch/SKILL.md` |
| `solid` | `.agents/skills/solid/SKILL.md` |
| `csharp-expert` / `csharp-refactoring` / `dotnet-breaking-changes` | `.agents/skills/csharp-expert/SKILL.md`, `.agents/skills/csharp-refactoring/SKILL.md`, `.agents/skills/dotnet-breaking-changes/SKILL.md` |
| `dotnet-webapi` / `optimizing-ef-core-queries` | `.agents/skills/dotnet-webapi/SKILL.md`, `.agents/skills/optimizing-ef-core-queries/SKILL.md` |
| `analyzing-dotnet-performance` / `microbenchmarking` | `.agents/skills/analyzing-dotnet-performance/SKILL.md`, `.agents/skills/microbenchmarking/SKILL.md` |
| `test-authoring` / `test-review` / `test-evidence` | `.agents/skills/test-authoring/SKILL.md`, `.agents/skills/test-review/SKILL.md`, `.agents/skills/test-evidence/SKILL.md` |
| `dotnet-test-runner` / `dotnet-testability` | `.agents/skills/dotnet-test-runner/SKILL.md`, `.agents/skills/dotnet-testability/SKILL.md` |
| `migrate-nullable-references` / `convert-to-cpm` | `.agents/skills/migrate-nullable-references/SKILL.md`, `.agents/skills/convert-to-cpm/SKILL.md` |
