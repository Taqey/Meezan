"""AI Financial Statements Extraction Pipeline for EGX (Gemini 2.5 Flash).

Features:
  1. Smart Page Router (PyMuPDF / fitz) — extracts only the 6-12 key statement & note pages
     out of 60-90 page EGX PDFs, with automatic scanned-PDF detection and JPEG fallback.
  2. Strict Structured JSON Extraction via Gemini 2.5 Flash REST API (temperature=0).
  3. 5-Layer Zero-Hallucination Validation + automatic Pass 2 Self-Correction.
  4. Runtime-only API key loading from file (NEVER logged, printed, or committed).
"""

from __future__ import annotations

import argparse
import base64
import json
import re
import sys
import time
import unicodedata
from dataclasses import dataclass
from pathlib import Path
from typing import Any

import requests

import pymupdf

from metrics import compute_metrics
from providers import (
    CustomHttpProvider,
    ExtractionProvider,
    ExtractionRequest,
    GeminiProvider,
    OpenAICompatibleProvider,
)
from schema import ExtractedStatement, build_gemini_response_schema
from validator import build_correction_prompt, validate_statement

DEFAULT_API_KEY_PATH = Path(r"D:\borsa\Meezan\financial-statements\api key.txt")
DEFAULT_MODEL = "gemini-3.5-flash-lite"
FALLBACK_MODELS = ("gemini-3.5-flash", "gemini-2.5-flash-lite", "gemini-flash-latest")
GEMINI_API_BASE = "https://generativelanguage.googleapis.com/v1beta/models"

SCANNED_CHAR_THRESHOLD = 80  # avg non-whitespace chars/page across first 12 pages
MAX_PDF_PAYLOAD_BYTES = 7 * 1024 * 1024  # 7 MB cap before switching to compressed JPEG pages
MAX_SELECTED_PAGES = 14

_PROSE_PENALTY_MARKERS = (
    "independent auditor",
    "auditors' report",
    "auditors report",
    "table of contents",
    "تقرير مراقب الحسابات",
    "تقرير الفحص المحدود",
    "فهرس المحتويات",
)

# Bilingual Arabic + English keyword groups for Smart Page Router
_CATEGORY_KEYWORDS: dict[str, tuple[str, ...]] = {
    "balance_sheet": (
        "المركز المالي",
        "الميزانيه العموميه",
        "اجمالي الاصول",
        "مجموع الاصول",
        "حقوق الملكيه",
        "اجمالي الالتزامات",
        "statement of financial position",
        "consolidated balance sheet",
        "separate balance sheet",
        "balance sheet",
        "total assets",
        "total liabilities",
        "total equity",
        "shareholders equity",
    ),
    "income_statement": (
        "قائمه الدخل",
        "الارباح او الخسائر",
        "صافي الربح",
        "مجمل الربح",
        "صافي الدخل من العائد",
        "ايرادات النشاط",
        "نصيب السهم",
        "statement of profit or loss",
        "income statement",
        "statement of income",
        "net profit",
        "net income",
        "gross profit",
        "revenue",
        "net interest income",
        "earnings per share",
    ),
    "cash_flow": (
        "التدفقات النقديه",
        "الانشطه التشغيليه",
        "الانشطه الاستثماريه",
        "الانشطه التمويليه",
        "صافي التدفقات النقديه",
        "statement of cash flows",
        "cash flows from operating",
        "operating activities",
        "investing activities",
        "financing activities",
    ),
    "debt_notes": (
        "القروض والتسهيلات",
        "تسهيلات ائتمانيه",
        "سحب علي المكشوف",
        "قروض طويله الاجل",
        "قروض قصيره الاجل",
        "التزامات عقود الايجار",
        "قروض مسانده",
        "loans and borrowings",
        "credit facilities",
        "bank overdraft",
        "lease liabilities",
        "subordinated loans",
        "other loans",
        "borrowings",
    ),
    "finance_and_capital_notes": (
        "الايرادات التمويليه",
        "فوائد دائنه",
        "ايرادات فوائد",
        "تكاليف التمويل",
        "راس المال المصدر",
        "القيمه الاسميه",
        "عدد الاسهم",
        "finance income",
        "interest income",
        "issued and paid",
        "share capital",
        "number of shares",
        "nominal value",
    ),
}

_ARABIC_DIACRITICS_RE = re.compile(r"[\u064B-\u065F\u0670\u0640]")


@dataclass
class RoutedPdf:
    selected_pages: list[int]  # 1-indexed original PDF page numbers
    total_pages: int
    is_scanned_pdf: bool
    mime_type: str  # "application/pdf" or "image/jpeg"
    parts: list[dict[str, Any]]  # Gemini inlineData parts
    page_reasons: dict[int, list[str]]


def normalize_text(text: str) -> str:
    """Normalize Arabic/English text for robust keyword matching."""
    text = unicodedata.normalize("NFKC", text)
    text = _ARABIC_DIACRITICS_RE.sub("", text)
    text = (
        text.replace("أ", "ا")
        .replace("إ", "ا")
        .replace("آ", "ا")
        .replace("ى", "ي")
        .replace("ة", "ه")
    )
    return text.lower()


def route_pdf_pages(
    pdf_path: Path,
    *,
    max_pages: int = MAX_SELECTED_PAGES,
) -> RoutedPdf:
    """Smart Page Router: identify and extract only the key financial statement pages."""
    doc = pymupdf.open(pdf_path)
    try:
        total_pages = len(doc)
        sample_count = min(12, total_pages)
        sample_chars = [
            len("".join(doc[i].get_text("text").split())) for i in range(sample_count)
        ]
        avg_chars = sum(sample_chars) / max(1, sample_count)
        is_scanned = avg_chars < SCANNED_CHAR_THRESHOLD

        page_reasons: dict[int, list[str]] = {}

        if is_scanned:
            selected = list(range(1, min(max_pages, total_pages) + 1))
            for p in selected:
                page_reasons[p] = ["scanned_front_pages"]
            parts = _render_pages_as_jpegs(doc, selected)
            return RoutedPdf(
                selected_pages=selected,
                total_pages=total_pages,
                is_scanned_pdf=True,
                mime_type="image/jpeg",
                parts=parts,
                page_reasons=page_reasons,
            )

        # Score every page across bilingual financial statement categories
        category_scores: dict[str, list[tuple[int, int]]] = {
            cat: [] for cat in _CATEGORY_KEYWORDS
        }
        numeric_line_counts: dict[int, int] = {}

        for idx in range(total_pages):
            raw_text = doc[idx].get_text("text")
            lines = [ln.strip() for ln in raw_text.splitlines() if ln.strip()]
            num_lines = sum(1 for ln in lines if any(c.isdigit() for c in ln))
            page_num = idx + 1
            numeric_line_counts[page_num] = num_lines

            norm = normalize_text(raw_text)
            rev = norm[::-1]  # handles visual-order reversed Arabic PDFs
            is_prose_page = (
                any(m in norm or m in rev for m in _PROSE_PENALTY_MARKERS)
                and num_lines < 30
            )

            for cat, keywords in _CATEGORY_KEYWORDS.items():
                score = 0
                for kw in keywords:
                    if kw in norm or kw in rev:
                        score += 2
                if score > 0:
                    if is_prose_page:
                        score -= 6
                    if cat in {"balance_sheet", "income_statement", "cash_flow"}:
                        if page_num <= 16:
                            score += 3
                        if num_lines >= 25:
                            score += 4
                        elif num_lines < 12:
                            score -= 4
                    else:
                        if num_lines >= 15:
                            score += 2
                    if score > 0:
                        category_scores[cat].append((score, page_num))

        selected_set: set[int] = set()

        def add_page(p: int, reason: str) -> None:
            if 1 <= p <= total_pages:
                selected_set.add(p)
                page_reasons.setdefault(p, [])
                if reason not in page_reasons[p]:
                    page_reasons[p].append(reason)

        # Always include cover page (page 1)
        add_page(1, "cover")

        # Hybrid PDF guard: EGX filings often scan the signed Balance Sheet & Income Statement
        # on pages 2-12 as images while the notes on pages 13+ have a text layer.
        for idx in range(1, min(12, total_pages)):
            page_txt = doc[idx].get_text("text").strip()
            if len(page_txt) < SCANNED_CHAR_THRESHOLD and len(doc[idx].get_images()) > 0:
                add_page(idx + 1, "hybrid_scanned_front_page")

        # 1. Pick top-scoring primary statement pages first
        primary_quotas = (
            ("balance_sheet", 2),
            ("income_statement", 2),
            ("cash_flow", 2),
        )
        primary_pages: list[int] = []
        for cat, quota in primary_quotas:
            ranked = sorted(category_scores[cat], key=lambda x: (-x[0], x[1]))
            added = 0
            for _score, p in ranked:
                if len(selected_set) >= max_pages:
                    break
                if p not in selected_set:
                    add_page(p, cat)
                    primary_pages.append(p)
                    added += 1
                    if added >= quota:
                        break
                else:
                    add_page(p, cat)
                    if p not in primary_pages:
                        primary_pages.append(p)

        # 2. Include high-numeric-density front statement tables (pages 2..16 with >=25 numeric lines)
        #    so multi-page or image-header Balance Sheet / Cash Flow / Equity pages are never missed
        front_table_pages = sorted(
            (p for p in range(2, min(17, total_pages + 1)) if numeric_line_counts.get(p, 0) >= 25),
            key=lambda p: p,
        )
        for p in front_table_pages:
            if len(selected_set) >= max_pages - 4:  # reserve 4 slots for debt/finance notes
                break
            if p not in selected_set:
                add_page(p, "front_statement_table")

        # 3. Pick top-scoring Debt & Finance Income / Share Capital notes
        for cat, quota in (("debt_notes", 2), ("finance_and_capital_notes", 2)):
            ranked = sorted(category_scores[cat], key=lambda x: (-x[0], x[1]))
            added = 0
            for _score, p in ranked:
                if len(selected_set) >= max_pages:
                    break
                if p not in selected_set:
                    add_page(p, cat)
                    added += 1
                    if added >= quota:
                        break
                else:
                    add_page(p, cat)

        selected = sorted(selected_set)[:max_pages]

        # Build compact subset PDF in memory
        subset = pymupdf.open()
        try:
            for p in selected:
                subset.insert_pdf(doc, from_page=p - 1, to_page=p - 1)
            pdf_bytes = subset.tobytes(garbage=4, deflate=True)
        finally:
            subset.close()

        if len(pdf_bytes) <= MAX_PDF_PAYLOAD_BYTES:
            parts = [
                {
                    "inlineData": {
                        "mimeType": "application/pdf",
                        "data": base64.b64encode(pdf_bytes).decode("ascii"),
                    }
                }
            ]
            mime_type = "application/pdf"
        else:
            parts = _render_pages_as_jpegs(doc, selected)
            mime_type = "image/jpeg"

        return RoutedPdf(
            selected_pages=selected,
            total_pages=total_pages,
            is_scanned_pdf=False,
            mime_type=mime_type,
            parts=parts,
            page_reasons=page_reasons,
        )
    finally:
        doc.close()


def _render_pages_as_jpegs(
    doc: pymupdf.Document, pages_1indexed: list[int], dpi: int = 135
) -> list[dict[str, Any]]:
    """Render selected pages as compressed JPEG images for Gemini Vision."""
    parts: list[dict[str, Any]] = []
    matrix = pymupdf.Matrix(dpi / 72.0, dpi / 72.0)
    for p in pages_1indexed:
        pix = doc[p - 1].get_pixmap(matrix=matrix, alpha=False)
        img_bytes = pix.tobytes("jpeg", jpg_quality=80)
        parts.append(
            {
                "inlineData": {
                    "mimeType": "image/jpeg",
                    "data": base64.b64encode(img_bytes).decode("ascii"),
                }
            }
        )
    return parts


def load_api_key(key_path: Path) -> str:
    """Read Gemini API key at runtime ONLY; never echo or log it."""
    if not key_path.exists():
        raise FileNotFoundError(
            f"Gemini API key file not found at configured path: {key_path.name}"
        )
    key = key_path.read_text(encoding="utf-8-sig").strip()
    if not key:
        raise ValueError("Gemini API key file is empty.")
    return key


def build_extraction_prompt(
    ticker: str,
    routed: RoutedPdf,
    hint_statement_type: str | None = None,
) -> str:
    """Build strict zero-hallucination extraction instructions."""
    hint_line = (
        f"Expected statement type from filing filename: {hint_statement_type} (verify against PDF header).\n"
        if hint_statement_type
        else ""
    )
    return (
        f"You are an institutional Egyptian Exchange (EGX) financial statement data extractor.\n"
        f"Ticker: {ticker}\n"
        f"{hint_line}"
        f"The attached pages correspond to original PDF pages (1-indexed): {routed.selected_pages} "
        f"(out of {routed.total_pages} total pages).\n\n"
        "STRICT RULES (ZERO HALLUCINATION):\n"
        "1. Extract RAW numbers ONLY from the CURRENT reporting period column (NOT the comparative prior period).\n"
        "2. Do NOT compute ratios or guess missing numbers. If a value is not present on the attached pages, return null.\n"
        "3. SCALE CONSISTENCY: Read the table unit header carefully:\n"
        "   - 'EGP' / 'Egyptian Pounds' / 'بالجنيه المصري' -> scale = 1\n"
        "   - 'EGP in thousands' / '000' / 'بالألف جنيه' / 'القيمة بالألف' -> scale = 1000\n"
        "   - 'in millions' / 'بالمليون' -> scale = 1000000\n"
        "   Report ALL monetary amounts in that SINGLE scale (do NOT mix thousands and exact EGP).\n"
        "4. EXCEPTIONS TO SCALE (NEVER SCALED):\n"
        "   - `epsBasic`: exact per-share amount in base currency (e.g., 4.25).\n"
        "   - `nominalValue`: exact par value per share in base currency (e.g., 1.0, 2.0, 5.0, 10.0).\n"
        "   - `sharesOutstanding`: exact count of issued shares (e.g., 2063562286). If reported in thousands, multiply by 1000.\n"
        "5. BALANCE SHEET IDENTITY: `totalAssets` MUST equal `totalLiabilities + totalEquity`.\n"
        "   - If the statement shows 'Total Liabilities and Shareholders Equity', `totalLiabilities` must be ONLY Total Liabilities (excluding equity), and `totalEquity` must be Total Equity (including non-controlling/minority interest).\n"
        "   - `equityParent` = Equity attributable to owners of the parent (for Standalone, `equityParent = totalEquity`).\n"
        "6. INCOME STATEMENT:\n"
        "   - For non-financial companies: `revenue` = Revenues / Sales / Operating Revenues.\n"
        "   - For banks (e.g. COMI): set `isBankOrFinancialInstitution = true`, and set `revenue` = Total Operating Income "
        "(or Net Interest Income + Net Fee & Commission Income + Other Operating Income if shown as a subtotal; if not subtotaled, use Net Interest Income + Net Fee & Commission Income and state this in evidence.rawLabel).\n"
        "   - `netIncomeParent` = Net Profit attributable to owners of the parent (for Standalone, equals `netIncomeTotal`).\n"
        "   - `netIncomeTotal` = Total Net Profit for the period/year.\n"
        "7. CASH FLOW:\n"
        "   - `operatingCashFlow` = Net cash flows from (used in) operating activities.\n"
        "   - `capex` = Payments for purchase/additions of property, plant, equipment (and projects under construction if main capex line).\n"
        "   - `dividendsPaid` = Dividends paid to shareholders during the period.\n"
        "8. SHARIAH FIELDS (EXTRACT GRANULAR RAW LINES — DO NOT SKIP):\n"
        "   - Extract each separate interest-bearing debt line on the Balance Sheet (Current + Non-Current Liabilities):\n"
        "     * `shortTermLoans`: current portion of long-term loans + short-term loans (الجزء المتداول من القروض / قروض قصيرة الأجل)\n"
        "     * `longTermLoans`: non-current / long-term loans (قروض طويلة الأجل)\n"
        "     * `creditFacilities`: bank overdrafts / credit facilities (تسهيلات ائتمانية / سحب على المكشوف)\n"
        "     * `leaseLiabilities`: current + non-current lease liabilities (التزامات عقود تأجير تمويلي)\n"
        "     * `bondsAndSukuk`: sukuk / securitization bonds / corporate bonds (صكوك / سندات)\n"
        "     * `interestBearingDebt`: total of all interest-bearing borrowings above (or leave null if you populated the granular lines above — our code will sum them deterministically!). Return 0 ONLY if the company explicitly has zero borrowings.\n"
        "   - `interestAndNonCompliantIncome` = Interest income / credit interest / finance income from bank deposits & treasury bills (do NOT use net finance cost).\n"
        "9. EVIDENCE: For every non-null extracted field, add an entry to `evidence` with the original PDF `pageNumber`, exact `rawLabel` from the table, and `confidence` (0.0 to 1.0).\n"
    )


def call_gemini_json(
    *,
    api_key: str,
    model: str,
    prompt: str,
    media_parts: list[dict[str, Any]],
    max_retries: int = 4,
    base_backoff_s: float = 5.0,
) -> tuple[dict[str, Any], str]:
    """Call Gemini generateContent REST API with strict JSON responseSchema.

    Returns `(parsed_json, actual_model_used)`. Automatically falls back if the
    requested model returns HTTP 404 (e.g., deprecated for new free-tier keys).
    """
    candidate_models = [model] + [m for m in FALLBACK_MODELS if m != model]
    headers = {
        "Content-Type": "application/json",
        "x-goog-api-key": api_key,
    }
    body = {
        "contents": [
            {
                "role": "user",
                "parts": [*media_parts, {"text": prompt}],
            }
        ],
        "generationConfig": {
            "temperature": 0.0,
            "responseMimeType": "application/json",
            "responseSchema": build_gemini_response_schema(),
        },
    }

    last_error: Exception | None = None
    for active_model in candidate_models:
        url = f"{GEMINI_API_BASE}/{active_model}:generateContent"
        for attempt in range(1, max_retries + 1):
            try:
                resp = requests.post(url, headers=headers, json=body, timeout=75)
                if resp.status_code == 404:
                    print(
                        f"  [fallback] Model '{active_model}' unavailable (HTTP 404); trying next fallback...",
                        file=sys.stderr,
                    )
                    last_error = RuntimeError(f"HTTP 404 for {active_model}")
                    break
                if resp.status_code in {429, 500, 502, 503, 504}:
                    wait_s = base_backoff_s * (2 ** (attempt - 1))
                    print(
                        f"  [retry {attempt}/{max_retries}] HTTP {resp.status_code} on {active_model}, waiting {wait_s:.1f}s...",
                        file=sys.stderr,
                    )
                    time.sleep(wait_s)
                    continue
                if resp.status_code >= 400:
                    raise RuntimeError(
                        f"Gemini API HTTP {resp.status_code}: {resp.text[:400]}"
                    )

                data = resp.json()
                candidates = data.get("candidates") or []
                if not candidates:
                    raise RuntimeError(
                        f"Gemini returned no candidates: {str(data)[:300]}"
                    )
                parts = (candidates[0].get("content") or {}).get("parts") or []
                text = "".join(
                    p.get("text", "") for p in parts if isinstance(p, dict)
                ).strip()
                if not text:
                    raise RuntimeError("Gemini returned empty response text.")
                return json.loads(text), active_model
            except (requests.RequestException, json.JSONDecodeError) as exc:
                last_error = exc
                if attempt < max_retries:
                    wait_s = base_backoff_s * (2 ** (attempt - 1))
                    print(
                        f"  [retry {attempt}/{max_retries}] {type(exc).__name__}, waiting {wait_s:.1f}s...",
                        file=sys.stderr,
                    )
                    time.sleep(wait_s)
                else:
                    raise

    raise RuntimeError(f"Gemini call failed across models {candidate_models}: {last_error}")


def build_provider(
    *,
    provider_name: str,
    model: str,
    api_key: str | None = None,
    base_url: str | None = None,
) -> ExtractionProvider:
    """Instantiate any plug-and-play extraction provider."""
    low = provider_name.lower()
    if low == "gemini":
        if not api_key:
            raise ValueError("Gemini provider requires an API key.")
        return GeminiProvider(api_key=api_key, model=model)
    if low == "openai":
        return OpenAICompatibleProvider(
            base_url=base_url or "http://localhost:11434/v1",
            model=model,
            api_key=api_key,
        )
    if low == "http":
        if not base_url:
            raise ValueError("--provider http requires --base-url (your custom model endpoint).")
        return CustomHttpProvider(
            endpoint_url=base_url,
            model_label=model,
            api_key=api_key,
        )
    raise ValueError(f"Unknown provider '{provider_name}'. Use gemini, openai, or http.")


def extract_statement(
    pdf_path: Path,
    *,
    ticker: str,
    api_key: str | None = None,
    model: str = DEFAULT_MODEL,
    provider: ExtractionProvider | None = None,
    prior_statement: ExtractedStatement | None = None,
    pacing_delay_s: float = 4.5,
    max_pages: int = MAX_SELECTED_PAGES,
) -> ExtractedStatement:
    """Run Smart Page Router -> Pass 1 -> 5-Layer Validator -> Pass 2 Self-Correction."""
    active_provider = provider or GeminiProvider(api_key=api_key or "", model=model)
    routed = route_pdf_pages(pdf_path, max_pages=max_pages)

    # Non-Gemini providers (Ollama, vLLM, OpenAI, Custom HTTP) consume JPEG page images
    media_parts = routed.parts
    if active_provider.name != "gemini" and routed.mime_type == "application/pdf":
        doc = pymupdf.open(str(pdf_path))
        try:
            media_parts = _render_pages_as_jpegs(doc, routed.selected_pages)
        finally:
            doc.close()

    hint_type: str | None = None
    low_name = pdf_path.name.lower()
    if "consolidated" in low_name:
        hint_type = "Consolidated"
    elif "standalone" in low_name:
        hint_type = "Standalone"

    schema = build_gemini_response_schema()
    prompt1 = build_extraction_prompt(ticker, routed, hint_statement_type=hint_type)
    payload1, used_model = active_provider.extract(
        ExtractionRequest(
            ticker=ticker,
            prompt=prompt1,
            json_schema=schema,
            media_parts=media_parts,
            selected_pages=routed.selected_pages,
            total_pages=routed.total_pages,
        )
    )
    stmt1 = ExtractedStatement.from_raw_llm_payload(
        payload1,
        ticker=ticker,
        source_file=str(pdf_path),
        model=used_model,
        selected_pages=routed.selected_pages,
        is_scanned_pdf=routed.is_scanned_pdf,
        pass_used=1,
    )
    val1 = validate_statement(stmt1, prior_statement=prior_statement)
    if not val1.needs_correction:
        return stmt1

    # Pass 2 Self-Correction
    time.sleep(pacing_delay_s)
    correction_prompt = f"{prompt1}\n\n{build_correction_prompt(val1, payload1)}"
    payload2, used_model2 = active_provider.extract(
        ExtractionRequest(
            ticker=ticker,
            prompt=correction_prompt,
            json_schema=schema,
            media_parts=media_parts,
            selected_pages=routed.selected_pages,
            total_pages=routed.total_pages,
        )
    )
    stmt2 = ExtractedStatement.from_raw_llm_payload(
        payload2,
        ticker=ticker,
        source_file=str(pdf_path),
        model=used_model2,
        selected_pages=routed.selected_pages,
        is_scanned_pdf=routed.is_scanned_pdf,
        pass_used=2,
    )
    val2 = validate_statement(stmt2, prior_statement=prior_statement)

    # Prefer Pass 2 if it became Verified, or reduced errors / BS diff
    if not val2.needs_correction:
        return stmt2
    if len(val2.errors) < len(val1.errors):
        return stmt2
    if (
        val2.balance_sheet_diff_pct is not None
        and (
            val1.balance_sheet_diff_pct is None
            or val2.balance_sheet_diff_pct < val1.balance_sheet_diff_pct
        )
    ):
        return stmt2

    # Keep Pass 2 anyway with passUsed=2 recorded so audit trail shows correction ran
    return stmt2


def _parse_args(argv: list[str]) -> argparse.Namespace:
    parser = argparse.ArgumentParser(
        description="Meezan AI Financial Statements Extraction Pipeline (Gemini 2.5 Flash)"
    )
    parser.add_argument("--pdf", type=Path, help="Path to a single EGX PDF file.")
    parser.add_argument("--ticker", type=str, help="EGX ticker symbol (e.g., TMGH).")
    parser.add_argument(
        "--batch",
        type=Path,
        help="Path to JSON manifest list of {ticker, pdf, price?} objects.",
    )
    parser.add_argument("--out", type=Path, help="Output JSON path.")
    parser.add_argument(
        "--api-key-file",
        type=Path,
        default=DEFAULT_API_KEY_PATH,
        help="Path to file containing Gemini API key (read at runtime only).",
    )
    parser.add_argument(
        "--provider",
        type=str,
        default="gemini",
        choices=["gemini", "openai", "http"],
        help="Model provider: gemini (Free Tier), openai (Ollama/vLLM/OpenRouter), or http (custom FastAPI/PyTorch).",
    )
    parser.add_argument(
        "--base-url",
        type=str,
        default=None,
        help="Endpoint URL for --provider openai (e.g. http://localhost:11434/v1) or --provider http.",
    )
    parser.add_argument("--model", type=str, default=DEFAULT_MODEL)
    parser.add_argument("--delay", type=float, default=4.5, help="Free-tier pacing delay (s).")
    parser.add_argument("--max-pages", type=int, default=MAX_SELECTED_PAGES)
    parser.add_argument("--price", type=float, default=None, help="Optional current stock price.")
    parser.add_argument(
        "--route-only",
        action="store_true",
        help="Dry-run Smart Page Router without calling Gemini.",
    )
    return parser.parse_args(argv)


def main(argv: list[str] | None = None) -> int:
    args = _parse_args(argv or sys.argv[1:])

    if args.route_only:
        if not args.pdf:
            print("--route-only requires --pdf", file=sys.stderr)
            return 2
        routed = route_pdf_pages(args.pdf, max_pages=args.max_pages)
        print(
            json.dumps(
                {
                    "pdf": str(args.pdf),
                    "totalPages": routed.total_pages,
                    "isScannedPdf": routed.is_scanned_pdf,
                    "mimeType": routed.mime_type,
                    "selectedPages": routed.selected_pages,
                    "pageReasons": routed.page_reasons,
                },
                indent=2,
                ensure_ascii=False,
            )
        )
        return 0

    api_key = load_api_key(args.api_key_file) if args.provider == "gemini" else (
        load_api_key(args.api_key_file) if args.api_key_file.exists() else None
    )
    provider = build_provider(
        provider_name=args.provider,
        model=args.model,
        api_key=api_key,
        base_url=args.base_url,
    )

    if args.batch:
        manifest = json.loads(args.batch.read_text(encoding="utf-8-sig"))
        results: list[dict[str, Any]] = []
        for idx, item in enumerate(manifest):
            ticker = item["ticker"]
            pdf_path = Path(item["pdf"])
            print(f"[{idx + 1}/{len(manifest)}] Extracting {ticker} ({pdf_path.name})...", file=sys.stderr)
            stmt = extract_statement(
                pdf_path,
                ticker=ticker,
                provider=provider,
                model=args.model,
                pacing_delay_s=args.delay,
                max_pages=args.max_pages,
            )
            entry = stmt.to_dict()
            if item.get("price") is not None or stmt.metadata.monthsCovered == 12:
                try:
                    entry["derivedMetrics"] = compute_metrics(
                        [stmt], price=item.get("price")
                    ).to_dict()
                except ValueError:
                    entry["derivedMetrics"] = None
            results.append(entry)
            if idx + 1 < len(manifest):
                time.sleep(args.delay)

        output_json = json.dumps(results, indent=2, ensure_ascii=False)
        if args.out:
            args.out.parent.mkdir(parents=True, exist_ok=True)
            args.out.write_text(output_json, encoding="utf-8")
            print(f"Saved batch results to {args.out}", file=sys.stderr)
        else:
            print(output_json)
        return 0

    if not args.pdf or not args.ticker:
        print("Provide --pdf and --ticker (or --batch).", file=sys.stderr)
        return 2

    stmt = extract_statement(
        args.pdf,
        ticker=args.ticker,
        provider=provider,
        model=args.model,
        pacing_delay_s=args.delay,
        max_pages=args.max_pages,
    )
    result = stmt.to_dict()
    if args.price is not None or stmt.metadata.monthsCovered == 12:
        try:
            result["derivedMetrics"] = compute_metrics([stmt], price=args.price).to_dict()
        except ValueError:
            result["derivedMetrics"] = None

    output_json = json.dumps(result, indent=2, ensure_ascii=False)
    if args.out:
        args.out.parent.mkdir(parents=True, exist_ok=True)
        args.out.write_text(output_json, encoding="utf-8")
        print(f"Saved result to {args.out}", file=sys.stderr)
    else:
        print(output_json)
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
