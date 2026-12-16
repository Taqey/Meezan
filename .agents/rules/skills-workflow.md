## Mandatory skill workflow (user rule — always apply, in this order)

> Full decision matrix and skill path index: [`docs/SKILLS.md`](../../docs/SKILLS.md).

For every task, read the `SKILL.md` of each applicable skill before acting, in this order:

0. **Graphify-first discovery:** Whenever you need to understand code, architecture, symbols, callers, or relationships, query `graphify` (`graphify query "<question>"`, `graphify explain "<concept>"`, `graphify path "<A>" "<B>"`, `graphify section "<heading>"`) FIRST instead of reading or grepping raw files; only open the exact file lines needed for editing.
1. `using-superpowers` — entry point; decides which skills apply.
2. `brainstorming` — before any new feature/behavior change (get approval of the plan).
3. `writing-plans` — turn the approved idea into ordered steps.
4. UI work only: `impeccable` (design/loading states/polish), then `design-taste-frontend` / `frontend-design` for visual decisions.
5. `test-driven-development` — tests first for logic (e.g. paging/matching helpers).
   - Backend (.NET/C#): `solid` → `csharp-expert` (routes to `csharp-refactoring`, `dotnet-webapi`, `optimizing-ef-core-queries`, `analyzing-dotnet-performance`, etc.); tests via `test-authoring` → `dotnet-test-runner` → `test-review`.
6. Bugs / lag / unexpected behavior: `systematic-debugging` (root cause before any fix).
7. UI work only, after it is built and running — **site evaluation (flaws + AI-slop check)**, before claiming done:
   - `impeccable` → `critique` (Nielsen heuristic scores 0-4, design-specificity verdict = is it generic / templated / AI-slop, every defect as a P0-P3 finding with its fix) and `audit` (accessibility, performance, responsive).
   - `design-taste-frontend` → run its checker and finish gate in a real browser (copy-lint slop words, layout overflow/collide/tap-size at 1440 / 768 / 390 / 320 — strict zero horizontal scroll `scrollWidth <= innerWidth` on both page and table/card containers, and zero CLS when toggling filters).
   - Report the flaws found to the user (scores + findings + what is AI-slop) and fix the P0/P1 ones, or list them as open; never skip this for UI changes, and never hide a FAIL.
8. `verification-before-completion` — run tests + build before claiming done.
9. `requesting-code-review` / `code-review` — after a meaningful change set.
10. **graphify**: after ANY code change, run `graphify update .` (see graphify.md).

Never skip step 0, step 7 (for UI), step 8, or step 10. See [`docs/SKILLS.md`](../../docs/SKILLS.md) for task-type chains.
