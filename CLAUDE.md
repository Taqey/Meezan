# CLAUDE.md — Meezan Assistant Entry Point

**Meezan (ميزان)** is an Egyptian Stock Exchange (EGX) intelligence, multi-standard Shariah screening, valuation, mutual funds, and personal financial assistant platform (`web/` Next.js 16.5 + React 19, `backend/` .NET 10 Clean Architecture + CQRS + SQL Server).

## Authoritative Manuals (Single Source of Truth)

- **Operating Rules, Commands & Deploy:** [`AGENTS.md`](AGENTS.md)
- **Ordered Skills Playbook (`Phase 0 → 6`):** [`SKILLS.md`](SKILLS.md)
- **Always-Loaded Rules:** [`.agents/rules/graphify.md`](.agents/rules/graphify.md), [`.agents/rules/skills-workflow.md`](.agents/rules/skills-workflow.md), [`.agents/rules/responsive-ux-skeletons.md`](.agents/rules/responsive-ux-skeletons.md)

## Top Safety Invariants

1. **Protect Shared DB & Public APIs:** Never run destructive migrations, alter schema columns, or break public route paths/JSON field casings without explicit authorization.
2. **Protect Secrets:** Never print passwords, WebDeploy credentials, or tokens in chat or committed files.
3. **Follow Mandatory Order:** Query `graphify` first (`Phase 0`), apply [`SKILLS.md`](SKILLS.md), verify with tests/build before claiming done, and run `graphify update .` after code changes.
