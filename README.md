# Meezan (ميزان)

Meezan is an investment intelligence, multi-standard Shariah screening, and personal financial planning platform built for the Egyptian Stock Exchange (EGX) and Egyptian mutual funds market.

---

## Key Features

- **Shariah Screening Across Multiple Standards**: Comprehensive evaluation across 5 quantitative standards (EGX33, DFM, AAOIFI, S&P Shariah, and KLSI) and consensus aggregation across 7 independent Islamic scholarly boards.
- **Fair Value & Valuation Models**: Quantitative fair value computation combining the Benjamin Graham Number, sector-median $P/E$, and $P/B$ multiples with statistical outlier detection.
- **Support & Resistance Levels**: Automated technical ladder analysis deriving daily key support and resistance pivot points.
- **Mutual Funds Directory & Analytics**: Performance scoring across return consistency, risk metrics, Sharpe ratio, max drawdown, and hierarchical fund classification.
- **Guided Financial Assistant (`/assistant`)**: Step-by-step budgeting (50/30/20), emergency fund, debt, cash vs. installment/murabaha, rent vs. buy, inflation protection, and portfolio allocation.
- **Administrative Automation**: Scheduled scraping engines (TradingView + Mubasher), SNDUK mutual funds synchronizer, and live market snapshot overrides.

---

## Technology Stack

- **Frontend**: [Next.js 16.5](https://nextjs.org/) (App Router, React 19, Tailwind CSS 4, TypeScript, Vitest) — Root: `web/`
- **Backend**: [.NET 10 WebApi](https://dotnet.microsoft.com/) (Clean Architecture, CQRS with MediatR, EF Core 10) — Root: `backend/`
- **Database**: Microsoft SQL Server
- **Architecture**: Modular Monolith with Clean Architecture and CQRS separation.

---

## Getting Started

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Node.js 20+ & npm](https://nodejs.org/)

### Running the Frontend
```powershell
cd web
npm install
npm run dev
```
The application will launch at `http://localhost:3000/`.

### Running the Backend
```powershell
cd backend/src/Meezan.WebApi
dotnet run
```
The API documentation and Swagger UI will be available at `https://localhost:5001/swagger`.

---

## Running Automated Tests

### Frontend Tests & Build
```powershell
cd web
npx vitest run
npm run build
```

### Backend Build & Tests
```powershell
dotnet build backend/src/Meezan.WebApi/Meezan.WebApi.csproj -c Release
dotnet test backend/Meezan.slnx
```

---

## Documentation Index

| Document | Purpose |
| :--- | :--- |
| [AGENTS.md](AGENTS.md) | Authoritative operating manual, safety invariants, build/test & deploy workflows |
| [docs/SKILLS.md](docs/SKILLS.md) | Ordered agent skills playbook (`Phase 0 → 6`) & task-type decision matrix |
| [docs/PRODUCT.md](docs/PRODUCT.md) | `/assistant` product identity & behavior rules |
| [docs/DESIGN.md](docs/DESIGN.md) | Visual identity, palette, and typography tokens |
| [docs/backend/ARCHITECTURE_STANDARD.md](docs/backend/ARCHITECTURE_STANDARD.md) | Locked architecture standard (Backend Clean Arch + CQRS + Guardrails + Frontend contracts) |
| [docs/backend/README.md](docs/backend/README.md) | Backend solution layout, rules, and verification commands |
| [docs/frontend/README.md](docs/frontend/README.md) | Frontend (`web/`) Next.js 16.5 layout, API contracts, and verification commands |
