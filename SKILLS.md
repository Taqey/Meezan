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
3. **`grilling`** / **`grill-me`** *(when design decisions are ambiguous)* — Stress-test assumptions via focused questions.
4. **`writing-plans`** — Convert the approved design into an ordered, verifiable step list.

### Phase 2 — Architecture & Research *(When Designing Modules, APIs, or Schemas)*
1. **`codebase-design`** — Deep modules, clean interfaces, and testability seams.
2. **`domain-modeling`** — Sharpen domain terminology, `GLOSSARY.md`, or ADRs.
3. **`research`** — Investigate external docs or primary sources into a concise repo note when needed.

### Phase 3 — Implementation *(Select by Task Branch)*
- **Core Logic / Financial Engines / Matchers:**
  - `test-driven-development` (or `tdd`) — Write failing tests first (red → green → refactor).
- **UI / Pages / Components (Strict Order):**
  1. `impeccable` — Layout, UX copy, loading skeletons, accessibility, polish.
  2. `design-taste-frontend` (`taste-skill`) or `frontend-design` — Anti-slop visual system, responsive grid, zero horizontal overflow.
  3. `motionsites-web-builder` *(when building cinematic hero/landing sections)*.
  - Also obey [`.agents/rules/responsive-ux-skeletons.md`](.agents/rules/responsive-ux-skeletons.md).
- **Bugs / Performance Lag / Unexpected Behavior:**
  - `systematic-debugging` (or `diagnosing-bugs`) — Reproduce and isolate root cause before writing any fix.
- **Parallel Independent Tasks:**
  - `dispatching-parallel-agents` or `subagent-driven-development`.
- **Creating or Editing Agent Docs / Skills:**
  - `writing-for-agents` (for `AGENTS.md`, `CLAUDE.md`, `SKILLS.md`, rules) or `writing-skills` (for `SKILL.md` files).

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
2. **`finishing-a-development-branch`** / **`pr`** — Commit cleanly, merge to `main`, push `origin/main` and `frontend/next-web` when delivering.

---

## 2. Quick Decision Matrix (By Task Type)

| Task Type | Ordered Skill Chain |
| :--- | :--- |
| **New Feature (Full-Stack)** | `graphify` → `using-superpowers` → `brainstorming` → `writing-plans` → `test-driven-development` → (`impeccable` + `design-taste-frontend` if UI) → `verification-before-completion` → `code-review` → `graphify update .` |
| **UI / Page / Component Change** | `graphify` → `using-superpowers` → (`brainstorming` if new) → `impeccable` → `design-taste-frontend` → `impeccable` (`critique` + `audit`) → `design-taste-frontend` (browser gate `1440/768/390/320`) → `verification-before-completion` → `graphify update .` |
| **Bugfix / Lag / Failing Scrape** | `graphify` → `using-superpowers` → `systematic-debugging` → (`test-driven-development` regression test) → `verification-before-completion` → `graphify update .` |
| **Architecture / Refactor** | `graphify` → `using-superpowers` → `codebase-design` → `writing-plans` → `verification-before-completion` → `code-review` → `graphify update .` |
| **Agent Docs / Rules / Skills** | `using-superpowers` → `writing-for-agents` (or `writing-skills`) → `verification-before-completion` → `graphify update .` |

---

## 3. Workspace Skill Path Index

| Skill | Location |
| :--- | :--- |
| `graphify` | `C:\Users\Taqey\.gemini\config\skills\graphify\SKILL.md` |
| `impeccable` | `.agent/skills/impeccable/SKILL.md` |
| `design-taste-frontend` | `.agents/skills/taste-skill/SKILL.md` |
| `using-superpowers` | `.agents/skills/using-superpowers/SKILL.md` |
| `brainstorming` | `.agents/skills/brainstorming/SKILL.md` |
| `grilling` / `grill-me` | `.agents/skills/grilling/SKILL.md`, `.agents/skills/grill-me/SKILL.md` |
| `writing-plans` | `.agents/skills/writing-plans/SKILL.md` |
| `codebase-design` | `.agents/skills/codebase-design/SKILL.md` |
| `domain-modeling` | `.agents/skills/domain-modeling/SKILL.md` |
| `research` | `.agents/skills/research/SKILL.md` |
| `test-driven-development` / `tdd` | `.agents/skills/test-driven-development/SKILL.md`, `.agents/skills/tdd/SKILL.md` |
| `systematic-debugging` / `diagnosing-bugs` | `.agents/skills/systematic-debugging/SKILL.md`, `.agents/skills/diagnosing-bugs/SKILL.md` |
| `frontend-design` | `.agents/skills/frontend-design/SKILL.md` |
| `motionsites-web-builder` | `.agents/skills/motionsites-web-builder/SKILL.md` |
| `dispatching-parallel-agents` | `.agents/skills/dispatching-parallel-agents/SKILL.md` |
| `writing-for-agents` / `writing-skills` | `.agents/skills/writing-for-agents/SKILL.md`, `.agents/skills/writing-skills/SKILL.md` |
| `verification-before-completion` | `.agents/skills/verification-before-completion/SKILL.md` |
| `requesting-code-review` / `code-review` | `.agents/skills/requesting-code-review/SKILL.md`, `.agents/skills/code-review/SKILL.md` |
| `finishing-a-development-branch` / `pr` | `.agents/skills/finishing-a-development-branch/SKILL.md`, `.agents/skills/pr/SKILL.md` |
