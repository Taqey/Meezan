# Meezan AI Financial Statements Extraction Pipeline

Production-grade, zero-hallucination **EGX Financial Statements Extractor** powered by **Gemini 2.5 Flash** (`gemini-2.5-flash`) with deterministic accounting validation and Meezan valuation/Shariah math.

## Architecture

| Module | Responsibility |
| :--- | :--- |
| `extract.py` | **Smart Page Router** (PyMuPDF/`fitz`) selecting only the 6–12 key pages (Cover, Balance Sheet, Income Statement, Cash Flow, Debt & Finance Income notes; automatic scanned-PDF JPEG rendering), Gemini REST structured JSON call, and **Pass 2 Self-Correction** loop. |
| `schema.py` | Strict raw-number extraction contract (`StatementMetadata`, `IncomeStatement`, `BalanceSheet`, `CashFlowStatement`, `ShariahFields`, per-field `FieldEvidence`) + OpenAPI `responseSchema`. |
| `validator.py` | **5-Layer Zero-Hallucination Validator**: (1) Metadata/core completeness, (2) Balance Sheet Gate (`\|Assets - (Liabilities + Equity)\| / Assets < 1%`), (3) Sign & scale sanity, (4) Prior-period `×1000` drift guard, (5) Evidence & confidence gate. |
| `metrics.py` | **Deterministic Growth, Valuation & Shariah Engine**: Egyptian YTD (3M/6M/9M/12M) de-cumulation for Calendar & June FYs, TTM, EPS/BVPS/P/E/P/B, YoY Revenue/EPS/Debt/FCF growth, EPS CAGR, PEG & Graham Fair Value (matching `Meezan.Domain.Services.Stocks.FairValue`), and all 6 Meezan Shariah standards (`ShariahStandards`). |
| `tests/test_validator_and_metrics.py` | Unit tests covering all 5 validation layers, June FY de-cumulation, TTM, growth, Fair Value parity, and Shariah verdicts. |

## Security Rules

- The Gemini API key is read **only at runtime** from `--api-key-file` (default `D:\borsa\Meezan\financial-statements\api key.txt`) and sent via the `x-goog-api-key` HTTP header.
- Never log, echo, or commit API keys or raw EGX PDFs to git.

## Usage

```powershell
# 1. Run unit tests
pytest tools/statement-extractor/tests/test_validator_and_metrics.py -v

# 2. Dry-run Smart Page Router (zero API calls)
python tools/statement-extractor/extract.py --pdf "D:\borsa\Meezan\financial-statements\egx30\TMGH\2025\FY_consolidated.pdf" --route-only

# 3. Extract a single PDF
python tools/statement-extractor/extract.py --pdf "D:\borsa\Meezan\financial-statements\egx30\TMGH\2025\FY_consolidated.pdf" --ticker TMGH --out result.json

# 4. Run a batch manifest (free-tier pacing default 4.5s)
python tools/statement-extractor/extract.py --batch manifest.json --out results.json --delay 4.5
```

## Backend Integration Contract

Each output object conforms to the JSON shape produced by `ExtractedStatement.to_dict()`:
- `status`: `"Verified"` (safe for automated ingestion) or `"NeedsReview"` (queued for Admin review with exact `validationErrors`).
- `passUsed`: `1` (clean first pass) or `2` (auto-corrected via Pass 2).
- `balanceSheetDiffPct`: deterministic accounting identity error `%`.
- `metadata.scale`: `1`, `1000`, or `1000000` — multiply monetary fields by `scale` before storing normalized base-currency values (except `epsBasic`, `nominalValue`, and `sharesOutstanding`, which are already unscaled).
