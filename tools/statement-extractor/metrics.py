"""Deterministic Growth, Valuation, and Shariah Engine for EGX statements.

Handles Egyptian YTD cumulative reporting (3M, 6M, 9M, 12M) for both
December fiscal years (TMGH, EFID, ORAS, COMI) and June fiscal years (ABUK),
de-cumulating into standalone quarters and TTM, then computing valuation
metrics matching Meezan's backend `FairValue.cs` and `ShariahStandards.cs`.
"""

from __future__ import annotations

import math
from dataclasses import asdict, dataclass, field
from datetime import date
from typing import Any, Sequence

from schema import ExtractedStatement

GRAHAM_FACTOR = 22.5

# Matches Meezan.Domain.Services.Shariah.ShariahStandards.All verbatim
SHARIAH_STANDARDS: tuple[tuple[str, float | None, float], ...] = (
    ("egx33", 10.0, 33.0),
    ("dfm", 10.0, 30.0),
    ("aaoifi", 5.0, 30.0),
    ("sp", 5.0, 33.0),
    ("klsi", 20.0, 33.0),
    ("scholars", None, 50.0),
)


@dataclass
class NormalizedPeriod:
    """Statement with all monetary flow/stock values normalized to base currency (scale=1)."""

    period_end: date
    fiscal_year_key: str  # e.g., "FY-start-2025-01" or "FY-start-2024-07"
    months_covered: int
    currency: str
    statement_type: str
    # Flows (YTD normalized to base currency)
    revenue: float | None
    gross_profit: float | None
    operating_profit: float | None
    net_income_parent: float | None
    net_income_total: float | None
    eps_basic: float | None
    operating_cash_flow: float | None
    capex: float | None
    dividends_paid: float | None
    interest_and_non_compliant_income: float | None
    # Stocks (Point-in-time normalized to base currency)
    total_assets: float | None
    total_liabilities: float | None
    equity_parent: float | None
    total_equity: float | None
    cash_and_equivalents: float | None
    interest_bearing_debt: float | None
    shares_outstanding: float | None
    nominal_value: float | None


@dataclass
class StandaloneQuarter:
    period_end: date
    fiscal_year_key: str
    quarter_number: int  # 1, 2, 3, 4
    revenue: float | None
    net_income_parent: float | None
    net_income_total: float | None
    operating_cash_flow: float | None
    capex: float | None
    interest_and_non_compliant_income: float | None


@dataclass
class FairValueEstimate:
    method: str  # "Peg" | "Graham"
    fairValue: float
    premiumPct: float  # (price / fairValue - 1) * 100, matching Meezan FairValue.cs


@dataclass
class ShariahStandardVerdict:
    key: str
    maxIncomePct: float | None
    maxDebtPct: float
    incomeStatus: str  # Compliant | NonCompliant | Unknown
    debtStatus: str
    overallStatus: str


@dataclass
class ComputedMetrics:
    ticker: str
    asOfDate: str
    currency: str
    # TTM Flows (in base currency)
    ttmRevenue: float | None = None
    ttmNetIncomeParent: float | None = None
    ttmNetIncomeTotal: float | None = None
    ttmOperatingCashFlow: float | None = None
    ttmCapex: float | None = None
    ttmFcf: float | None = None
    # Per-share & Multiples
    epsTtm: float | None = None
    bvps: float | None = None
    pe: float | None = None
    pb: float | None = None
    pegRatio: float | None = None
    # Growth (%)
    revenueGrowthPct: float | None = None
    epsGrowthPct: float | None = None
    epsCagrPct: float | None = None
    debtGrowthPct: float | None = None
    fcfGrowthPct: float | None = None
    # Balance Sheet / Debt
    totalDebt: float | None = None
    netDebt: float | None = None
    debtToEquity: float | None = None
    # Fair Value (matching FairValue.cs)
    fairValues: list[FairValueEstimate] = field(default_factory=list)
    # Shariah
    interestDebtPct: float | None = None
    prohibitedIncomePct: float | None = None
    purificationPerShare: float | None = None
    shariahStandards: list[ShariahStandardVerdict] = field(default_factory=list)

    def to_dict(self) -> dict[str, Any]:
        return asdict(self)


def normalize_statement(stmt: ExtractedStatement) -> NormalizedPeriod:
    """Convert an ExtractedStatement to base-currency (scale=1) NormalizedPeriod."""
    meta = stmt.metadata
    if not meta.periodEndDate or meta.monthsCovered not in {3, 6, 9, 12}:
        raise ValueError(
            f"Statement {stmt.ticker} missing valid periodEndDate or monthsCovered."
        )
    period_end = date.fromisoformat(meta.periodEndDate)
    scale = float(meta.scale or 1)
    fy_key = _compute_fiscal_year_key(period_end, meta.monthsCovered)

    def sc(v: float | None) -> float | None:
        return None if v is None else v * scale

    inc = stmt.incomeStatement
    bs = stmt.balanceSheet
    cf = stmt.cashFlow
    sh = stmt.shariah

    return NormalizedPeriod(
        period_end=period_end,
        fiscal_year_key=fy_key,
        months_covered=meta.monthsCovered,
        currency=meta.currency or "EGP",
        statement_type=meta.statementType or "Consolidated",
        revenue=sc(inc.revenue),
        gross_profit=sc(inc.grossProfit),
        operating_profit=sc(inc.operatingProfit),
        net_income_parent=sc(inc.netIncomeParent),
        net_income_total=sc(inc.netIncomeTotal),
        eps_basic=inc.epsBasic,
        operating_cash_flow=sc(cf.operatingCashFlow),
        capex=sc(cf.capex),
        dividends_paid=sc(cf.dividendsPaid),
        interest_and_non_compliant_income=sc(sh.interestAndNonCompliantIncome),
        total_assets=sc(bs.totalAssets),
        total_liabilities=sc(bs.totalLiabilities),
        equity_parent=sc(bs.equityParent),
        total_equity=sc(bs.totalEquity),
        cash_and_equivalents=sc(bs.cashAndEquivalents),
        interest_bearing_debt=sc(sh.interestBearingDebt),
        shares_outstanding=bs.sharesOutstanding,
        nominal_value=bs.nominalValue,
    )


def decumulate_quarters(
    periods: Sequence[NormalizedPeriod],
) -> list[StandaloneQuarter]:
    """De-cumulate Egyptian YTD periods (3M, 6M, 9M, 12M) into standalone quarters."""
    by_fy: dict[str, dict[int, NormalizedPeriod]] = {}
    for p in periods:
        by_fy.setdefault(p.fiscal_year_key, {})[p.months_covered] = p

    quarters: list[StandaloneQuarter] = []
    for fy_key, month_map in by_fy.items():
        for months, q_num, prev_months in (
            (3, 1, None),
            (6, 2, 3),
            (9, 3, 6),
            (12, 4, 9),
        ):
            curr = month_map.get(months)
            if curr is None:
                continue
            if prev_months is None:
                quarters.append(
                    StandaloneQuarter(
                        period_end=curr.period_end,
                        fiscal_year_key=fy_key,
                        quarter_number=q_num,
                        revenue=curr.revenue,
                        net_income_parent=curr.net_income_parent,
                        net_income_total=curr.net_income_total,
                        operating_cash_flow=curr.operating_cash_flow,
                        capex=curr.capex,
                        interest_and_non_compliant_income=curr.interest_and_non_compliant_income,
                    )
                )
            else:
                prev = month_map.get(prev_months)
                if prev is None:
                    continue
                quarters.append(
                    StandaloneQuarter(
                        period_end=curr.period_end,
                        fiscal_year_key=fy_key,
                        quarter_number=q_num,
                        revenue=_sub(curr.revenue, prev.revenue),
                        net_income_parent=_sub(
                            curr.net_income_parent, prev.net_income_parent
                        ),
                        net_income_total=_sub(
                            curr.net_income_total, prev.net_income_total
                        ),
                        operating_cash_flow=_sub(
                            curr.operating_cash_flow, prev.operating_cash_flow
                        ),
                        capex=_sub(curr.capex, prev.capex),
                        interest_and_non_compliant_income=_sub(
                            curr.interest_and_non_compliant_income,
                            prev.interest_and_non_compliant_income,
                        ),
                    )
                )

    quarters.sort(key=lambda q: q.period_end)
    return quarters


def compute_ttm_flow(
    periods: Sequence[NormalizedPeriod],
    as_of: NormalizedPeriod,
    field_name: str,
) -> float | None:
    """Compute Trailing Twelve Months (TTM) for a flow field as of `as_of`.

    Strategy:
      1. If `as_of.months_covered == 12`, return `as_of.<field>` directly.
      2. Otherwise, use institutional YTD formula:
         `as_of(M) + prior_FY(12M) - prior_YTD(M)`
      3. Fallback: sum of 4 consecutive standalone quarters ending at `as_of.period_end`.
    """
    curr_val = getattr(as_of, field_name)
    if as_of.months_covered == 12:
        return curr_val

    if curr_val is not None:
        prior_fy = _find_prior_fy_12m(periods, as_of)
        prior_same_ytd = _find_prior_year_same_period(periods, as_of)
        if prior_fy is not None and prior_same_ytd is not None:
            fy_val = getattr(prior_fy, field_name)
            ytd_val = getattr(prior_same_ytd, field_name)
            if fy_val is not None and ytd_val is not None:
                return curr_val + fy_val - ytd_val

    # Fallback to 4 standalone quarters
    quarters = [
        q for q in decumulate_quarters(periods) if q.period_end <= as_of.period_end
    ]
    if len(quarters) >= 4 and quarters[-1].period_end == as_of.period_end:
        last4 = quarters[-4:]
        vals = [getattr(q, field_name) for q in last4]
        if all(v is not None for v in vals):
            return float(sum(vals))

    return None


def compute_metrics(
    statements: Sequence[ExtractedStatement],
    *,
    price: float | None = None,
    market_cap: float | None = None,
) -> ComputedMetrics:
    """Compute complete growth, valuation, Fair Value, and Shariah metrics for a ticker."""
    if not statements:
        raise ValueError("At least one statement is required to compute metrics.")

    periods = sorted(
        (normalize_statement(s) for s in statements),
        key=lambda p: p.period_end,
    )
    latest = periods[-1]
    prior_same = _find_prior_year_same_period(periods, latest)

    # TTM Flows (current)
    ttm_rev = compute_ttm_flow(periods, latest, "revenue")
    ttm_ni_parent = compute_ttm_flow(periods, latest, "net_income_parent")
    ttm_ni_total = compute_ttm_flow(periods, latest, "net_income_total")
    ttm_ocf = compute_ttm_flow(periods, latest, "operating_cash_flow")
    ttm_capex = compute_ttm_flow(periods, latest, "capex")
    ttm_prohibited = compute_ttm_flow(
        periods, latest, "interest_and_non_compliant_income"
    )
    ttm_fcf = _compute_fcf(ttm_ocf, ttm_capex)

    # TTM Flows (prior year, for YoY TTM growth)
    prev_ttm_rev = (
        compute_ttm_flow(periods, prior_same, "revenue") if prior_same else None
    )
    prev_ttm_ni = (
        compute_ttm_flow(periods, prior_same, "net_income_parent")
        or compute_ttm_flow(periods, prior_same, "net_income_total")
        if prior_same
        else None
    )
    prev_ttm_ocf = (
        compute_ttm_flow(periods, prior_same, "operating_cash_flow")
        if prior_same
        else None
    )
    prev_ttm_capex = (
        compute_ttm_flow(periods, prior_same, "capex") if prior_same else None
    )
    prev_ttm_fcf = _compute_fcf(prev_ttm_ocf, prev_ttm_capex)

    # Per-share metrics
    shares = latest.shares_outstanding
    ni_for_eps = ttm_ni_parent if ttm_ni_parent is not None else ttm_ni_total
    eps_ttm = (
        ni_for_eps / shares
        if (ni_for_eps is not None and shares and shares > 0)
        else (latest.eps_basic if latest.months_covered == 12 else None)
    )

    prev_shares = (
        prior_same.shares_outstanding if prior_same else None
    ) or shares
    prev_eps_ttm = (
        prev_ttm_ni / prev_shares
        if (prev_ttm_ni is not None and prev_shares and prev_shares > 0)
        else (
            prior_same.eps_basic
            if (prior_same and prior_same.months_covered == 12)
            else None
        )
    )

    equity_for_bvps = (
        latest.equity_parent
        if latest.equity_parent is not None
        else latest.total_equity
    )
    bvps = (
        equity_for_bvps / shares
        if (equity_for_bvps is not None and shares and shares > 0)
        else None
    )

    # Multiples
    pe = (
        price / eps_ttm
        if (price is not None and price > 0 and eps_ttm is not None and eps_ttm > 0)
        else None
    )
    pb = (
        price / bvps
        if (price is not None and price > 0 and bvps is not None and bvps > 0)
        else None
    )

    # Growth rates (YoY TTM %)
    rev_growth = _growth_pct(ttm_rev, prev_ttm_rev)
    eps_growth = _growth_pct(eps_ttm, prev_eps_ttm)
    fcf_growth = _growth_pct(ttm_fcf, prev_ttm_fcf)
    eps_cagr = _compute_eps_cagr(periods)

    # Debt metrics
    total_debt = latest.interest_bearing_debt
    prior_debt = prior_same.interest_bearing_debt if prior_same else None
    debt_growth = _growth_pct(total_debt, prior_debt)
    net_debt = (
        total_debt - latest.cash_and_equivalents
        if (total_debt is not None and latest.cash_and_equivalents is not None)
        else None
    )
    debt_to_equity = (
        total_debt / latest.total_equity
        if (
            total_debt is not None
            and latest.total_equity is not None
            and latest.total_equity > 0
        )
        else None
    )

    # PEG & Fair Value (matching Meezan FairValue.cs)
    peg_ratio = (
        pe / eps_growth
        if (pe is not None and pe > 0 and eps_growth is not None and eps_growth > 0)
        else None
    )
    fair_values = calculate_fair_values(
        price=price,
        pe=pe,
        peg=peg_ratio,
        earnings_growth_pct=eps_growth,
        eps=eps_ttm,
        bvps=bvps,
        is_dollar=(latest.currency == "USD"),
    )

    # Shariah ratios & standards (matching ShariahStandards.cs)
    debt_denom = (
        market_cap
        if (market_cap is not None and market_cap > 0)
        else latest.total_assets
    )
    interest_debt_pct = (
        (total_debt / debt_denom) * 100.0
        if (total_debt is not None and debt_denom is not None and debt_denom > 0)
        else None
    )
    prohibited_income_pct = (
        (ttm_prohibited / ttm_rev) * 100.0
        if (
            ttm_prohibited is not None
            and ttm_rev is not None
            and ttm_rev > 0
        )
        else None
    )
    purification_per_share = (
        ttm_prohibited / shares
        if (ttm_prohibited is not None and shares and shares > 0)
        else None
    )
    shariah_verdicts = evaluate_shariah_standards(
        prohibited_income_pct=prohibited_income_pct,
        interest_debt_pct=interest_debt_pct,
    )

    return ComputedMetrics(
        ticker=statements[-1].ticker,
        asOfDate=latest.period_end.isoformat(),
        currency=latest.currency,
        ttmRevenue=_r(ttm_rev, 2),
        ttmNetIncomeParent=_r(ttm_ni_parent, 2),
        ttmNetIncomeTotal=_r(ttm_ni_total, 2),
        ttmOperatingCashFlow=_r(ttm_ocf, 2),
        ttmCapex=_r(ttm_capex, 2),
        ttmFcf=_r(ttm_fcf, 2),
        epsTtm=_r(eps_ttm, 4),
        bvps=_r(bvps, 4),
        pe=_r(pe, 2),
        pb=_r(pb, 2),
        pegRatio=_r(peg_ratio, 2),
        revenueGrowthPct=_r(rev_growth, 2),
        epsGrowthPct=_r(eps_growth, 2),
        epsCagrPct=_r(eps_cagr, 2),
        debtGrowthPct=_r(debt_growth, 2),
        fcfGrowthPct=_r(fcf_growth, 2),
        totalDebt=_r(total_debt, 2),
        netDebt=_r(net_debt, 2),
        debtToEquity=_r(debt_to_equity, 4),
        fairValues=fair_values,
        interestDebtPct=_r(interest_debt_pct, 2),
        prohibitedIncomePct=_r(prohibited_income_pct, 2),
        purificationPerShare=_r(purification_per_share, 6),
        shariahStandards=shariah_verdicts,
    )


def calculate_fair_values(
    *,
    price: float | None,
    pe: float | None,
    peg: float | None,
    earnings_growth_pct: float | None,
    eps: float | None,
    bvps: float | None,
    is_dollar: bool = False,
) -> list[FairValueEstimate]:
    """Exact port of Meezan.Domain.Services.Stocks.FairValue.Calculate."""
    if price is None or price <= 0:
        return []
    if is_dollar or (pe is not None and 0 < pe < 1):
        return []

    results: list[FairValueEstimate] = []
    if (
        peg is not None
        and peg > 0
        and earnings_growth_pct is not None
        and earnings_growth_pct > 0
    ):
        fv_peg = price / peg
        results.append(
            FairValueEstimate(
                method="Peg",
                fairValue=round(fv_peg, 2),
                premiumPct=round((price / fv_peg - 1.0) * 100.0, 1),
            )
        )
    if eps is not None and eps > 0 and bvps is not None and bvps > 0:
        fv_graham = math.sqrt(GRAHAM_FACTOR * eps * bvps)
        results.append(
            FairValueEstimate(
                method="Graham",
                fairValue=round(fv_graham, 2),
                premiumPct=round((price / fv_graham - 1.0) * 100.0, 1),
            )
        )
    return results


def evaluate_shariah_standards(
    *,
    prohibited_income_pct: float | None,
    interest_debt_pct: float | None,
) -> list[ShariahStandardVerdict]:
    """Exact port of Meezan.Domain.Services.Shariah.ShariahStandards.Check."""
    widest_income = max(s[1] for s in SHARIAH_STANDARDS if s[1] is not None)
    verdicts: list[ShariahStandardVerdict] = []

    def within(val: float | None, limit: float) -> str:
        if val is None:
            return "Unknown"
        return "Compliant" if val <= limit else "NonCompliant"

    for key, max_inc, max_debt in SHARIAH_STANDARDS:
        inc_state = within(
            prohibited_income_pct,
            max_inc if max_inc is not None else widest_income,
        )
        debt_state = within(interest_debt_pct, max_debt)
        if inc_state == "Unknown" or debt_state == "Unknown":
            overall = "Unknown"
        elif inc_state == "Compliant" and debt_state == "Compliant":
            overall = "Compliant"
        else:
            overall = "NonCompliant"
        verdicts.append(
            ShariahStandardVerdict(
                key=key,
                maxIncomePct=max_inc,
                maxDebtPct=max_debt,
                incomeStatus=inc_state,
                debtStatus=debt_state,
                overallStatus=overall,
            )
        )
    return verdicts


# ----------------------------------------------------------------------
# Internal helpers
# ----------------------------------------------------------------------


def _compute_fiscal_year_key(period_end: date, months_covered: int) -> str:
    """Identify the fiscal year start (YYYY-MM) from period_end and months_covered.

    Examples:
      - 2025-03-31 (3M)  -> FY start 2025-01
      - 2025-12-31 (12M) -> FY start 2025-01
      - 2024-09-30 (3M)  -> FY start 2024-07 (ABUK June FY)
      - 2025-06-30 (12M) -> FY start 2024-07 (ABUK June FY)
    """
    end_month_index = period_end.year * 12 + (period_end.month - 1)
    start_month_index = end_month_index - (months_covered - 1)
    start_year, start_month_zero = divmod(start_month_index, 12)
    return f"FY-{start_year:04d}-{start_month_zero + 1:02d}"


def _find_prior_fy_12m(
    periods: Sequence[NormalizedPeriod], as_of: NormalizedPeriod
) -> NormalizedPeriod | None:
    candidates = [
        p
        for p in periods
        if p.months_covered == 12
        and p.period_end < as_of.period_end
        and p.fiscal_year_key != as_of.fiscal_year_key
        and (as_of.period_end - p.period_end).days <= 400
    ]
    return candidates[-1] if candidates else None


def _find_prior_year_same_period(
    periods: Sequence[NormalizedPeriod], as_of: NormalizedPeriod
) -> NormalizedPeriod | None:
    for p in reversed(periods):
        if p.months_covered != as_of.months_covered:
            continue
        delta_days = (as_of.period_end - p.period_end).days
        if 350 <= delta_days <= 380:
            return p
    return None


def _compute_eps_cagr(periods: Sequence[NormalizedPeriod]) -> float | None:
    annuals = [p for p in periods if p.months_covered == 12]
    if len(annuals) < 2:
        return None
    first, last = annuals[0], annuals[-1]
    years = (last.period_end - first.period_end).days / 365.25
    if years < 0.9:
        return None

    def get_eps(p: NormalizedPeriod) -> float | None:
        ni = p.net_income_parent if p.net_income_parent is not None else p.net_income_total
        if ni is not None and p.shares_outstanding and p.shares_outstanding > 0:
            return ni / p.shares_outstanding
        return p.eps_basic

    start_eps = get_eps(first)
    end_eps = get_eps(last)
    if start_eps is None or end_eps is None or start_eps <= 0 or end_eps <= 0:
        return None
    return ((end_eps / start_eps) ** (1.0 / years) - 1.0) * 100.0


def _compute_fcf(ocf: float | None, capex: float | None) -> float | None:
    if ocf is None or capex is None:
        return None
    return ocf - abs(capex)


def _growth_pct(current: float | None, prior: float | None) -> float | None:
    if current is None or prior is None or prior <= 0:
        return None
    return ((current - prior) / prior) * 100.0


def _sub(a: float | None, b: float | None) -> float | None:
    if a is None or b is None:
        return None
    return a - b


def _r(value: float | None, digits: int) -> float | None:
    return None if value is None else round(value, digits)
