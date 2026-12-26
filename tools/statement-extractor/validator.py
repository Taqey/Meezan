"""5-Layer Zero-Hallucination Validation for extracted EGX financial statements.

Layers:
  1. Metadata & Core Completeness Gate
  2. Balance Sheet Accounting Identity Gate (|Assets - (Liabilities + Equity)| / Assets < 1%)
  3. Sign & Scale Sanity Guard
  4. Prior-Period Continuity / 1000x Drift Guard (when prior statement supplied)
  5. Evidence & Confidence Gate
"""

from __future__ import annotations

from dataclasses import dataclass, field
from datetime import date
from typing import Sequence

from schema import (
    ExtractedStatement,
    VALID_CURRENCIES,
    VALID_MONTHS,
    VALID_SCALES,
    VALID_STATEMENT_TYPES,
    ValidationStatus,
)

BALANCE_SHEET_TOLERANCE = 0.01  # 1% tolerance for rounding
LOW_CONFIDENCE_THRESHOLD = 0.50
PRIOR_SCALE_DRIFT_RATIO = 50.0  # >50x or <0.02x YoY total assets signals 1000x scale bug


@dataclass
class ValidationResult:
    status: ValidationStatus
    errors: list[str] = field(default_factory=list)
    warnings: list[str] = field(default_factory=list)
    balance_sheet_diff_pct: float | None = None

    @property
    def needs_correction(self) -> bool:
        return self.status != "Verified"


def validate_statement(
    stmt: ExtractedStatement,
    *,
    prior_statement: ExtractedStatement | None = None,
) -> ValidationResult:
    """Run all 5 deterministic validation layers on an extracted statement."""
    errors: list[str] = []
    warnings: list[str] = []
    bs_diff_pct: float | None = None

    meta = stmt.metadata
    inc = stmt.incomeStatement
    bs = stmt.balanceSheet

    # ------------------------------------------------------------------
    # Layer 1: Metadata & Core Field Completeness Gate
    # ------------------------------------------------------------------
    if meta.currency not in VALID_CURRENCIES:
        errors.append(
            f"Invalid currency '{meta.currency}'; expected one of {sorted(VALID_CURRENCIES)}."
        )

    if meta.scale not in VALID_SCALES:
        errors.append(
            f"Invalid scale '{meta.scale}'; expected one of {sorted(VALID_SCALES)}."
        )

    if not _is_valid_iso_date(meta.periodEndDate):
        errors.append(
            f"Invalid periodEndDate '{meta.periodEndDate}'; expected YYYY-MM-DD."
        )

    if meta.monthsCovered not in VALID_MONTHS:
        errors.append(
            f"Invalid monthsCovered '{meta.monthsCovered}'; expected one of {sorted(VALID_MONTHS)}."
        )

    if meta.statementType not in VALID_STATEMENT_TYPES:
        errors.append(
            f"Invalid statementType '{meta.statementType}'; expected one of {sorted(VALID_STATEMENT_TYPES)}."
        )

    for label, val in (
        ("balanceSheet.totalAssets", bs.totalAssets),
        ("balanceSheet.totalLiabilities", bs.totalLiabilities),
        ("balanceSheet.totalEquity", bs.totalEquity),
        ("incomeStatement.revenue", inc.revenue),
    ):
        if val is None:
            errors.append(f"Missing required core field: {label}.")

    if inc.netIncomeTotal is None and inc.netIncomeParent is None:
        errors.append(
            "Missing required core field: both incomeStatement.netIncomeTotal and netIncomeParent are null."
        )

    # ------------------------------------------------------------------
    # Layer 2: Balance Sheet Gate
    # |totalAssets - (totalLiabilities + totalEquity)| / totalAssets < 0.01
    # ------------------------------------------------------------------
    if (
        bs.totalAssets is not None
        and bs.totalAssets > 0
        and bs.totalLiabilities is not None
        and bs.totalEquity is not None
    ):
        rhs = bs.totalLiabilities + bs.totalEquity
        diff_ratio = abs(bs.totalAssets - rhs) / bs.totalAssets
        bs_diff_pct = round(diff_ratio * 100.0, 4)
        if diff_ratio >= BALANCE_SHEET_TOLERANCE:
            errors.append(
                f"Balance Sheet Gate failed: totalAssets={bs.totalAssets:,.2f}, "
                f"totalLiabilities ({bs.totalLiabilities:,.2f}) + totalEquity ({bs.totalEquity:,.2f}) "
                f"= {rhs:,.2f} (diff={bs_diff_pct:.2f}% >= 1.00%)."
            )

    # ------------------------------------------------------------------
    # Layer 3: Sign & Scale Sanity Guard
    # ------------------------------------------------------------------
    if bs.totalAssets is not None and bs.totalAssets <= 0:
        errors.append(
            f"Sign guard failed: balanceSheet.totalAssets must be > 0 (got {bs.totalAssets})."
        )

    if bs.totalLiabilities is not None and bs.totalLiabilities < 0:
        errors.append(
            f"Sign guard failed: balanceSheet.totalLiabilities cannot be negative (got {bs.totalLiabilities})."
        )

    if bs.sharesOutstanding is not None:
        if bs.sharesOutstanding <= 0:
            errors.append(
                f"Sign guard failed: balanceSheet.sharesOutstanding must be > 0 (got {bs.sharesOutstanding})."
            )
        elif bs.sharesOutstanding < 10_000:
            errors.append(
                f"Scale guard failed: balanceSheet.sharesOutstanding={bs.sharesOutstanding} is implausibly small "
                f"for an EGX listed company (likely divided by scale instead of exact share count)."
            )

    if bs.nominalValue is not None and bs.nominalValue <= 0:
        warnings.append(
            f"Nominal value should be > 0 (got {bs.nominalValue})."
        )

    if bs.cashAndEquivalents is not None and bs.cashAndEquivalents < 0:
        errors.append(
            f"Sign guard failed: balanceSheet.cashAndEquivalents cannot be negative (got {bs.cashAndEquivalents})."
        )

    if (
        stmt.shariah.interestBearingDebt is not None
        and stmt.shariah.interestBearingDebt < 0
    ):
        errors.append(
            f"Sign guard failed: shariah.interestBearingDebt cannot be negative "
            f"(got {stmt.shariah.interestBearingDebt})."
        )

    if (
        not meta.isBankOrFinancialInstitution
        and bs.totalLiabilities is not None
        and bs.totalLiabilities > 0
        and stmt.shariah.interestBearingDebt is None
    ):
        errors.append(
            "Missing shariah.interestBearingDebt: all debt lines (shortTermLoans, longTermLoans, "
            "creditFacilities, leaseLiabilities, bondsAndSukuk) are null despite positive totalLiabilities. "
            "Extract each raw debt line from the Balance Sheet / Liabilities section (or return 0 if the company explicitly has zero borrowings)."
        )

    if (
        stmt.shariah.interestAndNonCompliantIncome is not None
        and stmt.shariah.interestAndNonCompliantIncome < 0
    ):
        warnings.append(
            f"shariah.interestAndNonCompliantIncome is negative ({stmt.shariah.interestAndNonCompliantIncome}); "
            "verify it is not a net finance expense."
        )

    if (
        bs.equityParent is not None
        and bs.totalEquity is not None
        and bs.totalEquity > 0
        and bs.equityParent > bs.totalEquity * 1.02
    ):
        warnings.append(
            f"balanceSheet.equityParent ({bs.equityParent:,.2f}) exceeds totalEquity ({bs.totalEquity:,.2f}) by >2%."
        )

    if (
        inc.revenue is not None
        and bs.totalAssets is not None
        and bs.totalAssets > 0
        and inc.revenue > bs.totalAssets * 25
    ):
        warnings.append(
            f"Scale sanity warning: revenue ({inc.revenue:,.2f}) is >25x totalAssets ({bs.totalAssets:,.2f}); "
            "verify both statements use the same scale."
        )

    # ------------------------------------------------------------------
    # Layer 4: Prior-Period Continuity / 1000x Scale Drift Guard
    # ------------------------------------------------------------------
    if prior_statement is not None:
        if (
            prior_statement.metadata.currency
            and meta.currency
            and prior_statement.metadata.currency != meta.currency
        ):
            warnings.append(
                f"Currency changed vs prior period: {prior_statement.metadata.currency} -> {meta.currency}."
            )

        if (
            prior_statement.balanceSheet.totalAssets
            and prior_statement.metadata.scale
            and bs.totalAssets
            and meta.scale
            and prior_statement.metadata.currency == meta.currency
        ):
            curr_assets_abs = bs.totalAssets * meta.scale
            prior_assets_abs = (
                prior_statement.balanceSheet.totalAssets
                * prior_statement.metadata.scale
            )
            if prior_assets_abs > 0:
                ratio = curr_assets_abs / prior_assets_abs
                if ratio > PRIOR_SCALE_DRIFT_RATIO or ratio < (1.0 / PRIOR_SCALE_DRIFT_RATIO):
                    errors.append(
                        f"Prior-period scale drift guard failed: normalized totalAssets changed by {ratio:.2f}x "
                        f"({prior_assets_abs:,.0f} -> {curr_assets_abs:,.0f}); likely x1000 scale error."
                    )

    # ------------------------------------------------------------------
    # Layer 5: Evidence & Confidence Gate
    # ------------------------------------------------------------------
    core_evidence_keys = ("totalAssets", "totalLiabilities", "totalEquity", "revenue")
    missing_evidence = [k for k in core_evidence_keys if k not in stmt.evidence]
    if missing_evidence:
        warnings.append(
            f"Missing evidence metadata for core fields: {', '.join(missing_evidence)}."
        )

    low_conf = [
        f"{k} ({ev.confidence:.2f})"
        for k, ev in stmt.evidence.items()
        if ev.confidence < LOW_CONFIDENCE_THRESHOLD
    ]
    if low_conf:
        warnings.append(
            f"Low confidence (<{LOW_CONFIDENCE_THRESHOLD:.2f}) fields: {', '.join(low_conf)}."
        )

    status: ValidationStatus = "Verified" if not errors else "NeedsReview"
    stmt.status = status
    stmt.balanceSheetDiffPct = bs_diff_pct
    stmt.validationErrors = errors
    stmt.validationWarnings = warnings

    return ValidationResult(
        status=status,
        errors=errors,
        warnings=warnings,
        balance_sheet_diff_pct=bs_diff_pct,
    )


def build_correction_prompt(
    validation: ValidationResult,
    pass1_payload: dict,
) -> str:
    """Build a targeted Pass 2 self-correction prompt citing exact failed checks."""
    bullets = "\n".join(f"- {err}" for err in validation.errors)
    return (
        "PASS 2 SELF-CORRECTION REQUIRED.\n"
        "Your Pass 1 extraction failed the following deterministic accounting checks:\n"
        f"{bullets}\n\n"
        "Re-inspect the provided financial statement pages carefully and correct ONLY what is wrong:\n"
        "1. Verify you read the CURRENT period column (NOT the comparative prior period column).\n"
        "2. Verify totalAssets = totalLiabilities + totalEquity (for Egyptian banks, note that "
        "'Total Liabilities and Shareholders' Equity' equals Total Assets, so totalLiabilities is "
        "'Total Liabilities' excluding equity, and totalEquity is 'Total Shareholders' Equity' including minority interest).\n"
        "3. Verify the statement scale (1 = exact EGP/USD, 1000 = in thousands, 1000000 = in millions) "
        "and ensure ALL Income Statement, Balance Sheet, Cash Flow, and Shariah figures use that SAME scale "
        "(EXCEPT epsBasic, nominalValue, and sharesOutstanding which are NEVER scaled).\n"
        "4. Return the complete corrected JSON object strictly matching the schema.\n\n"
        f"Pass 1 JSON for reference:\n{pass1_payload}"
    )


def _is_valid_iso_date(value: str | None) -> bool:
    if not value or len(value) != 10:
        return False
    try:
        date.fromisoformat(value)
        return True
    except ValueError:
        return False
