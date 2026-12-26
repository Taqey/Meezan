"""Unit tests for 5-Layer Validator and Deterministic Growth/Valuation/Shariah Engine."""

from __future__ import annotations

import math
import sys
from pathlib import Path

import pytest

# Allow running pytest from repo root or tools/statement-extractor
sys.path.insert(0, str(Path(__file__).resolve().parents[1]))

from metrics import (
    calculate_fair_values,
    compute_metrics,
    decumulate_quarters,
    evaluate_shariah_standards,
    normalize_statement,
)
from schema import (
    BalanceSheet,
    CashFlowStatement,
    ExtractedStatement,
    FieldEvidence,
    IncomeStatement,
    ShariahFields,
    StatementMetadata,
)
from validator import build_correction_prompt, validate_statement


def _make_statement(
    *,
    ticker: str = "EFID",
    currency: str = "EGP",
    scale: int = 1000,
    period_end: str = "2025-12-31",
    months: int = 12,
    stmt_type: str = "Consolidated",
    revenue: float = 16_000_000,
    net_income_parent: float = 2_000_000,
    net_income_total: float = 2_050_000,
    total_assets: float = 12_000_000,
    total_liabilities: float = 7_000_000,
    equity_parent: float = 4_900_000,
    total_equity: float = 5_000_000,
    cash: float = 1_500_000,
    shares: float = 700_000_000,
    nominal: float = 0.20,
    ocf: float = 2_800_000,
    capex: float = -600_000,
    debt: float = 2_400_000,
    prohibited_income: float = 160_000,
) -> ExtractedStatement:
    return ExtractedStatement(
        ticker=ticker,
        sourceFile=f"{ticker}_{period_end}.pdf",
        metadata=StatementMetadata(
            currency=currency,
            scale=scale,
            periodEndDate=period_end,
            monthsCovered=months,
            statementType=stmt_type,
        ),
        incomeStatement=IncomeStatement(
            revenue=revenue,
            grossProfit=revenue * 0.35,
            operatingProfit=revenue * 0.18,
            netIncomeParent=net_income_parent,
            netIncomeTotal=net_income_total,
            epsBasic=(net_income_parent * scale) / shares,
        ),
        balanceSheet=BalanceSheet(
            totalAssets=total_assets,
            totalLiabilities=total_liabilities,
            equityParent=equity_parent,
            totalEquity=total_equity,
            cashAndEquivalents=cash,
            sharesOutstanding=shares,
            nominalValue=nominal,
        ),
        cashFlow=CashFlowStatement(
            operatingCashFlow=ocf,
            capex=capex,
            dividendsPaid=-400_000,
        ),
        shariah=ShariahFields(
            interestBearingDebt=debt,
            interestAndNonCompliantIncome=prohibited_income,
        ),
        evidence={
            "totalAssets": FieldEvidence(pageNumber=4, rawLabel="Total Assets", confidence=0.99),
            "totalLiabilities": FieldEvidence(pageNumber=4, rawLabel="Total Liabilities", confidence=0.99),
            "totalEquity": FieldEvidence(pageNumber=4, rawLabel="Total Equity", confidence=0.99),
            "revenue": FieldEvidence(pageNumber=5, rawLabel="Revenues", confidence=0.98),
        },
    )


# ----------------------------------------------------------------------
# Validator Tests
# ----------------------------------------------------------------------


def test_validator_passes_clean_statement():
    stmt = _make_statement()
    res = validate_statement(stmt)
    assert res.status == "Verified"
    assert res.errors == []
    assert res.balance_sheet_diff_pct == 0.0
    assert stmt.status == "Verified"


def test_validator_allows_rounding_within_1_percent():
    # diff = 50,000 / 12,000,000 = 0.4167% < 1%
    stmt = _make_statement(total_assets=12_000_000, total_liabilities=7_000_000, total_equity=4_950_000)
    res = validate_statement(stmt)
    assert res.status == "Verified"
    assert res.balance_sheet_diff_pct == pytest.approx(0.4167, abs=1e-3)


def test_validator_fails_balance_sheet_gate_over_1_percent():
    stmt = _make_statement(total_assets=12_000_000, total_liabilities=7_000_000, total_equity=4_000_000)
    res = validate_statement(stmt)
    assert res.status == "NeedsReview"
    assert res.needs_correction is True
    assert any("Balance Sheet Gate failed" in e for e in res.errors)
    prompt = build_correction_prompt(res, stmt.to_dict())
    assert "PASS 2 SELF-CORRECTION REQUIRED" in prompt
    assert "Balance Sheet Gate failed" in prompt


def test_validator_catches_1000x_scale_drift_against_prior():
    prior = _make_statement(period_end="2024-12-31", scale=1000, total_assets=10_000_000, total_liabilities=6_000_000, total_equity=4_000_000)
    curr_bad = _make_statement(period_end="2025-12-31", scale=1, total_assets=12_000_000, total_liabilities=7_000_000, total_equity=5_000_000)
    res = validate_statement(curr_bad, prior_statement=prior)
    assert res.status == "NeedsReview"
    assert any("Prior-period scale drift guard failed" in e for e in res.errors)


def test_validator_catches_invalid_signs_and_tiny_shares():
    stmt = _make_statement(shares=700, debt=-50)
    res = validate_statement(stmt)
    assert res.status == "NeedsReview"
    assert any("sharesOutstanding" in e for e in res.errors)
    assert any("interestBearingDebt" in e for e in res.errors)


# ----------------------------------------------------------------------
# YTD De-cumulation & June FY Tests
# ----------------------------------------------------------------------


def test_decumulate_egyptian_june_fiscal_year_abuk():
    # ABUK FY25: Q1=2024-09-30 (3M), H1=2024-12-31 (6M), 9M=2025-03-31 (9M), FY=2025-06-30 (12M)
    stmts = [
        _make_statement(ticker="ABUK", period_end="2024-09-30", months=3, revenue=5_000, net_income_parent=1_000, net_income_total=1_000, ocf=1_200, capex=-100),
        _make_statement(ticker="ABUK", period_end="2024-12-31", months=6, revenue=11_000, net_income_parent=2_300, net_income_total=2_300, ocf=2_500, capex=-250),
        _make_statement(ticker="ABUK", period_end="2025-03-31", months=9, revenue=17_500, net_income_parent=3_800, net_income_total=3_800, ocf=4_000, capex=-400),
        _make_statement(ticker="ABUK", period_end="2025-06-30", months=12, revenue=25_000, net_income_parent=5_500, net_income_total=5_500, ocf=5_800, capex=-600),
    ]
    periods = [normalize_statement(s) for s in stmts]
    assert len({p.fiscal_year_key for p in periods}) == 1
    assert periods[0].fiscal_year_key == "FY-2024-07"

    quarters = decumulate_quarters(periods)
    assert [q.quarter_number for q in quarters] == [1, 2, 3, 4]
    # All normalized by scale=1000
    assert [q.revenue for q in quarters] == [5_000_000, 6_000_000, 6_500_000, 7_500_000]
    assert [q.net_income_parent for q in quarters] == [1_000_000, 1_300_000, 1_500_000, 1_700_000]


# ----------------------------------------------------------------------
# Multi-Period Growth, TTM, PEG, Graham Fair Value, & Shariah Tests
# ----------------------------------------------------------------------


def test_metrics_ttm_growth_valuation_and_shariah():
    # FY24 (12M), Q1-25 (3M), FY25 (12M), Q1-26 (3M)
    fy24 = _make_statement(
        period_end="2024-12-31",
        months=12,
        scale=1000,
        revenue=10_000_000,
        net_income_parent=1_000_000,
        net_income_total=1_000_000,
        total_assets=10_000_000,
        total_liabilities=6_000_000,
        equity_parent=4_000_000,
        total_equity=4_000_000,
        cash=1_000_000,
        shares=1_000_000_000,
        ocf=1_500_000,
        capex=-300_000,
        debt=2_000_000,
        prohibited_income=100_000,
    )
    q1_25 = _make_statement(
        period_end="2025-03-31",
        months=3,
        scale=1000,
        revenue=3_000_000,
        net_income_parent=300_000,
        net_income_total=300_000,
        total_assets=10_500_000,
        total_liabilities=6_200_000,
        equity_parent=4_300_000,
        total_equity=4_300_000,
        cash=1_100_000,
        shares=1_000_000_000,
        ocf=400_000,
        capex=-100_000,
        debt=2_100_000,
        prohibited_income=30_000,
    )
    fy25 = _make_statement(
        period_end="2025-12-31",
        months=12,
        scale=1000,
        revenue=13_000_000,
        net_income_parent=1_500_000,
        net_income_total=1_500_000,
        total_assets=12_000_000,
        total_liabilities=7_000_000,
        equity_parent=5_000_000,
        total_equity=5_000_000,
        cash=1_500_000,
        shares=1_000_000_000,
        ocf=2_400_000,
        capex=-400_000,
        debt=2_500_000,
        prohibited_income=130_000,
    )

    m = compute_metrics([fy24, q1_25, fy25], price=15.0)
    assert m.asOfDate == "2025-12-31"
    # TTM Revenue = 13B, Prior = 10B -> +30%
    assert m.ttmRevenue == 13_000_000_000.0
    assert m.revenueGrowthPct == pytest.approx(30.0, abs=1e-2)
    # EPS TTM = 1.5B / 1B = 1.50, Prior = 1.00 -> +50%
    assert m.epsTtm == pytest.approx(1.50, abs=1e-4)
    assert m.epsGrowthPct == pytest.approx(50.0, abs=1e-2)
    assert m.epsCagrPct == pytest.approx(50.0, abs=0.2)
    # BVPS = 5B / 1B = 5.00
    assert m.bvps == pytest.approx(5.00, abs=1e-4)
    # P/E = 15 / 1.5 = 10.0, P/B = 15 / 5 = 3.0, PEG = 10 / 50 = 0.20
    assert m.pe == pytest.approx(10.0, abs=1e-2)
    assert m.pb == pytest.approx(3.0, abs=1e-2)
    assert m.pegRatio == pytest.approx(0.20, abs=1e-2)
    # FCF = 2.4B - 0.4B = 2.0B vs Prior 1.5B - 0.3B = 1.2B -> +66.67%
    assert m.ttmFcf == 2_000_000_000.0
    assert m.fcfGrowthPct == pytest.approx(66.67, abs=0.02)
    # Debt: 2.5B vs 2.0B -> +25%; Net Debt = 2.5B - 1.5B = 1.0B; D/E = 2.5 / 5.0 = 0.5
    assert m.debtGrowthPct == pytest.approx(25.0, abs=1e-2)
    assert m.netDebt == 1_000_000_000.0
    assert m.debtToEquity == pytest.approx(0.5, abs=1e-4)
    # Fair Values matching FairValue.cs:
    # PEG FV = price / peg = 15 / 0.2 = 75.00
    # Graham FV = sqrt(22.5 * 1.5 * 5.0) = sqrt(168.75) = 12.99
    assert len(m.fairValues) == 2
    assert m.fairValues[0].method == "Peg"
    assert m.fairValues[0].fairValue == pytest.approx(75.0, abs=0.05)
    assert m.fairValues[1].method == "Graham"
    assert m.fairValues[1].fairValue == pytest.approx(round(math.sqrt(22.5 * 1.5 * 5.0), 2), abs=0.01)
    # Shariah: debt% = 2.5/12 = 20.83%, prohibited% = 130/13000 = 1.0% -> Compliant across all 6 standards
    assert m.interestDebtPct == pytest.approx(20.83, abs=0.02)
    assert m.prohibitedIncomePct == pytest.approx(1.0, abs=0.02)
    assert m.purificationPerShare == pytest.approx(0.13, abs=1e-4)
    assert all(s.overallStatus == "Compliant" for s in m.shariahStandards)


def test_fair_value_skips_usd_matching_backend_fairvalue_cs():
    fvs = calculate_fair_values(
        price=5.0, pe=10.0, peg=0.5, earnings_growth_pct=20.0, eps=0.5, bvps=4.0, is_dollar=True
    )
    assert fvs == []


def test_shariah_standards_match_meezan_thresholds():
    # Income = 8% (fails AAOIFI/SP 5%, passes EGX33/DFM 10%), Debt = 32% (fails DFM/AAOIFI 30%, passes EGX33/SP 33%)
    verdicts = {
        v.key: v.overallStatus
        for v in evaluate_shariah_standards(prohibited_income_pct=8.0, interest_debt_pct=32.0)
    }
    assert verdicts == {
        "egx33": "Compliant",
        "dfm": "NonCompliant",
        "aaoifi": "NonCompliant",
        "sp": "NonCompliant",
        "klsi": "Compliant",
        "scholars": "Compliant",
    }
