"""Strict structured extraction schema for EGX financial statements.

The LLM extracts RAW numbers ONLY (never computed ratios). All downstream
validation, YTD de-cumulation, TTM, growth, valuation, and Shariah ratios
are computed deterministically in `validator.py` and `metrics.py`.
"""

from __future__ import annotations

from dataclasses import asdict, dataclass, field
from typing import Any, Literal

Currency = Literal["EGP", "USD"]
StatementType = Literal["Consolidated", "Standalone"]
ValidationStatus = Literal["Verified", "NeedsReview"]

VALID_CURRENCIES = {"EGP", "USD"}
VALID_SCALES = {1, 1000, 1000000}
VALID_MONTHS = {3, 6, 9, 12}
VALID_STATEMENT_TYPES = {"Consolidated", "Standalone"}

CORE_INCOME_FIELDS = ("revenue", "netIncomeTotal", "netIncomeParent")
CORE_BALANCE_FIELDS = ("totalAssets", "totalLiabilities", "totalEquity")


@dataclass
class FieldEvidence:
    pageNumber: int | None = None
    rawLabel: str | None = None
    confidence: float = 0.0


@dataclass
class StatementMetadata:
    currency: str | None = None
    scale: int | None = None
    periodEndDate: str | None = None  # YYYY-MM-DD
    monthsCovered: int | None = None  # 3, 6, 9, 12
    statementType: str | None = None  # Consolidated | Standalone
    isBankOrFinancialInstitution: bool = False


@dataclass
class IncomeStatement:
    revenue: float | None = None
    grossProfit: float | None = None
    operatingProfit: float | None = None
    netIncomeParent: float | None = None
    netIncomeTotal: float | None = None
    epsBasic: float | None = None  # Always per-share in base currency (NOT scaled)


@dataclass
class BalanceSheet:
    totalAssets: float | None = None
    totalLiabilities: float | None = None
    equityParent: float | None = None
    totalEquity: float | None = None
    cashAndEquivalents: float | None = None
    sharesOutstanding: float | None = None  # Exact share count (NOT scaled)
    nominalValue: float | None = None  # Always per-share in base currency (NOT scaled)


@dataclass
class CashFlowStatement:
    operatingCashFlow: float | None = None
    capex: float | None = None
    dividendsPaid: float | None = None


@dataclass
class ShariahFields:
    interestBearingDebt: float | None = None
    shortTermLoans: float | None = None
    longTermLoans: float | None = None
    creditFacilities: float | None = None
    leaseLiabilities: float | None = None
    bondsAndSukuk: float | None = None
    interestAndNonCompliantIncome: float | None = None


@dataclass
class ExtractedStatement:
    ticker: str
    sourceFile: str
    metadata: StatementMetadata = field(default_factory=StatementMetadata)
    incomeStatement: IncomeStatement = field(default_factory=IncomeStatement)
    balanceSheet: BalanceSheet = field(default_factory=BalanceSheet)
    cashFlow: CashFlowStatement = field(default_factory=CashFlowStatement)
    shariah: ShariahFields = field(default_factory=ShariahFields)
    evidence: dict[str, FieldEvidence] = field(default_factory=dict)
    model: str = "gemini-2.5-flash"
    selectedPages: list[int] = field(default_factory=list)
    isScannedPdf: bool = False
    passUsed: int = 1
    status: ValidationStatus = "NeedsReview"
    balanceSheetDiffPct: float | None = None
    validationErrors: list[str] = field(default_factory=list)
    validationWarnings: list[str] = field(default_factory=list)

    def to_dict(self) -> dict[str, Any]:
        return asdict(self)

    @classmethod
    def from_raw_llm_payload(
        cls,
        payload: dict[str, Any],
        *,
        ticker: str,
        source_file: str,
        model: str = "gemini-2.5-flash",
        selected_pages: list[int] | None = None,
        is_scanned_pdf: bool = False,
        pass_used: int = 1,
    ) -> ExtractedStatement:
        meta_raw = payload.get("metadata") or {}
        inc_raw = payload.get("incomeStatement") or {}
        bs_raw = payload.get("balanceSheet") or {}
        cf_raw = payload.get("cashFlow") or {}
        sh_raw = payload.get("shariah") or {}
        ev_raw = payload.get("evidence") or {}

        evidence: dict[str, FieldEvidence] = {}
        if isinstance(ev_raw, dict):
            for key, val in ev_raw.items():
                if isinstance(val, dict):
                    evidence[key] = FieldEvidence(
                        pageNumber=_to_int(val.get("pageNumber")),
                        rawLabel=_to_str(val.get("rawLabel")),
                        confidence=_to_float(val.get("confidence")) or 0.0,
                    )
        elif isinstance(ev_raw, list):
            for item in ev_raw:
                if isinstance(item, dict) and item.get("field"):
                    evidence[str(item["field"])] = FieldEvidence(
                        pageNumber=_to_int(item.get("pageNumber")),
                        rawLabel=_to_str(item.get("rawLabel")),
                        confidence=_to_float(item.get("confidence")) or 0.0,
                    )

        return cls(
            ticker=ticker,
            sourceFile=source_file,
            metadata=StatementMetadata(
                currency=_normalize_currency(meta_raw.get("currency")),
                scale=_to_int(meta_raw.get("scale")),
                periodEndDate=_to_str(meta_raw.get("periodEndDate")),
                monthsCovered=_to_int(meta_raw.get("monthsCovered")),
                statementType=_normalize_statement_type(meta_raw.get("statementType")),
                isBankOrFinancialInstitution=bool(
                    meta_raw.get("isBankOrFinancialInstitution", False)
                ),
            ),
            incomeStatement=IncomeStatement(
                revenue=_to_float(inc_raw.get("revenue")),
                grossProfit=_to_float(inc_raw.get("grossProfit")),
                operatingProfit=_to_float(inc_raw.get("operatingProfit")),
                netIncomeParent=_to_float(inc_raw.get("netIncomeParent")),
                netIncomeTotal=_to_float(inc_raw.get("netIncomeTotal")),
                epsBasic=_to_float(inc_raw.get("epsBasic")),
            ),
            balanceSheet=BalanceSheet(
                totalAssets=_to_float(bs_raw.get("totalAssets")),
                totalLiabilities=_to_float(bs_raw.get("totalLiabilities")),
                equityParent=_to_float(bs_raw.get("equityParent")),
                totalEquity=_to_float(bs_raw.get("totalEquity")),
                cashAndEquivalents=_to_float(bs_raw.get("cashAndEquivalents")),
                sharesOutstanding=_to_float(bs_raw.get("sharesOutstanding")),
                nominalValue=_to_float(bs_raw.get("nominalValue")),
            ),
            cashFlow=CashFlowStatement(
                operatingCashFlow=_to_float(cf_raw.get("operatingCashFlow")),
                capex=_to_float(cf_raw.get("capex")),
                dividendsPaid=_to_float(cf_raw.get("dividendsPaid")),
            ),
            shariah=_build_shariah_fields(sh_raw),
            evidence=evidence,
            model=model,
            selectedPages=list(selected_pages or []),
            isScannedPdf=is_scanned_pdf,
            passUsed=pass_used,
        )


def _build_shariah_fields(sh_raw: dict[str, Any]) -> ShariahFields:
    """Populate raw debt lines and deterministically sum them if total debt is omitted."""
    st_loans = _to_float(sh_raw.get("shortTermLoans"))
    lt_loans = _to_float(sh_raw.get("longTermLoans"))
    facilities = _to_float(sh_raw.get("creditFacilities"))
    leases = _to_float(sh_raw.get("leaseLiabilities"))
    bonds = _to_float(sh_raw.get("bondsAndSukuk"))
    explicit_debt = _to_float(sh_raw.get("interestBearingDebt"))

    parts = [v for v in (st_loans, lt_loans, facilities, leases, bonds) if v is not None]
    if parts:
        computed_sum = round(sum(parts), 4)
        total_debt = computed_sum if (explicit_debt is None or explicit_debt == 0) else max(explicit_debt, computed_sum)
    else:
        total_debt = explicit_debt

    return ShariahFields(
        interestBearingDebt=total_debt,
        shortTermLoans=st_loans,
        longTermLoans=lt_loans,
        creditFacilities=facilities,
        leaseLiabilities=leases,
        bondsAndSukuk=bonds,
        interestAndNonCompliantIncome=_to_float(
            sh_raw.get("interestAndNonCompliantIncome")
        ),
    )


def _to_float(value: Any) -> float | None:
    if value is None or isinstance(value, bool):
        return None
    try:
        return float(value)
    except (TypeError, ValueError):
        return None


def _to_int(value: Any) -> int | None:
    if value is None or isinstance(value, bool):
        return None
    try:
        return int(round(float(value)))
    except (TypeError, ValueError):
        return None


def _to_str(value: Any) -> str | None:
    if value is None:
        return None
    text = str(value).strip()
    return text if text else None


def _normalize_currency(value: Any) -> str | None:
    text = _to_str(value)
    if not text:
        return None
    upper = text.upper()
    if upper in {"EGP", "LE", "L.E.", "EGYPTIAN POUND", "جنيه", "جنيه مصري"}:
        return "EGP"
    if upper in {"USD", "US$", "$", "US DOLLAR", "دولار"}:
        return "USD"
    return upper


def _normalize_statement_type(value: Any) -> str | None:
    text = _to_str(value)
    if not text:
        return None
    low = text.lower()
    if low in {"consolidated", "مجمعة", "مجمع"}:
        return "Consolidated"
    if low in {"standalone", "separate", "مستقلة", "مستقل", "منفردة"}:
        return "Standalone"
    return text


def build_gemini_response_schema() -> dict[str, Any]:
    """OpenAPI-compatible responseSchema for Gemini structured JSON output."""
    nullable_number = {"type": "NUMBER", "nullable": True}
    return {
        "type": "OBJECT",
        "required": [
            "metadata",
            "incomeStatement",
            "balanceSheet",
            "cashFlow",
            "shariah",
            "evidence",
        ],
        "properties": {
            "metadata": {
                "type": "OBJECT",
                "required": [
                    "currency",
                    "scale",
                    "periodEndDate",
                    "monthsCovered",
                    "statementType",
                    "isBankOrFinancialInstitution",
                ],
                "properties": {
                    "currency": {"type": "STRING", "enum": ["EGP", "USD"]},
                    "scale": {"type": "INTEGER"},
                    "periodEndDate": {"type": "STRING"},
                    "monthsCovered": {"type": "INTEGER"},
                    "statementType": {
                        "type": "STRING",
                        "enum": ["Consolidated", "Standalone"],
                    },
                    "isBankOrFinancialInstitution": {"type": "BOOLEAN"},
                },
            },
            "incomeStatement": {
                "type": "OBJECT",
                "properties": {
                    "revenue": nullable_number,
                    "grossProfit": nullable_number,
                    "operatingProfit": nullable_number,
                    "netIncomeParent": nullable_number,
                    "netIncomeTotal": nullable_number,
                    "epsBasic": nullable_number,
                },
            },
            "balanceSheet": {
                "type": "OBJECT",
                "properties": {
                    "totalAssets": nullable_number,
                    "totalLiabilities": nullable_number,
                    "equityParent": nullable_number,
                    "totalEquity": nullable_number,
                    "cashAndEquivalents": nullable_number,
                    "sharesOutstanding": nullable_number,
                    "nominalValue": nullable_number,
                },
            },
            "cashFlow": {
                "type": "OBJECT",
                "properties": {
                    "operatingCashFlow": nullable_number,
                    "capex": nullable_number,
                    "dividendsPaid": nullable_number,
                },
            },
            "shariah": {
                "type": "OBJECT",
                "properties": {
                    "interestBearingDebt": nullable_number,
                    "shortTermLoans": nullable_number,
                    "longTermLoans": nullable_number,
                    "creditFacilities": nullable_number,
                    "leaseLiabilities": nullable_number,
                    "bondsAndSukuk": nullable_number,
                    "interestAndNonCompliantIncome": nullable_number,
                },
            },
            "evidence": {
                "type": "ARRAY",
                "items": {
                    "type": "OBJECT",
                    "required": ["field", "pageNumber", "rawLabel", "confidence"],
                    "properties": {
                        "field": {"type": "STRING"},
                        "pageNumber": {"type": "INTEGER", "nullable": True},
                        "rawLabel": {"type": "STRING", "nullable": True},
                        "confidence": {"type": "NUMBER"},
                    },
                },
            },
        },
    }
