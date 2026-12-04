import { describe, expect, it } from 'vitest';
import {
  computePurificationByApproach,
  PURIFICATION_APPROACHES,
  SCHOLARS_DEBT_MAX,
  SHARIAH_STANDARDS,
} from './shariah-data';

describe('Multi-Approach Purification & Shariah Standards (TDD)', () => {
  it('dividends-only (Musaffa) ignores capital gain', () => {
    const res = computePurificationByApproach({
      approach: 'dividends-only',
      shares: 1000,
      dividendPerShare: 2.5,
      capitalGain: 10000,
      impurePct: 2.4,
      annualImpurePerShare: 0.2,
      holdingDays: 180,
    });
    expect(res.grossDividends).toBe(2500);
    expect(res.totalBase).toBe(2500);
    expect(res.purificationAmount).toBe(60);
    expect(res.netHalal).toBe(2440);
  });

  it('received-profits (S&P / Bourse Halal) includes dividends + capital gain', () => {
    const res = computePurificationByApproach({
      approach: 'received-profits',
      shares: 1000,
      dividendPerShare: 2.5,
      capitalGain: 5000,
      impurePct: 2.4,
      annualImpurePerShare: 0.2,
      holdingDays: 180,
    });
    expect(res.totalBase).toBe(7500);
    expect(res.purificationAmount).toBe(180);
    expect(res.netHalal).toBe(7320);
  });

  it('ownership (AAOIFI) scales by holding days / 365 regardless of capital gain', () => {
    const res = computePurificationByApproach({
      approach: 'ownership',
      shares: 1000,
      dividendPerShare: 0,
      capitalGain: 0,
      impurePct: 0,
      annualImpurePerShare: 0.365,
      holdingDays: 100,
    });
    expect(res.purificationAmount).toBe(100);
  });

  it('includes all 3 purification approaches and 5 institutional Shariah standards', () => {
    expect(PURIFICATION_APPROACHES).toHaveLength(3);
    expect(SHARIAH_STANDARDS).toHaveLength(5);
    const aaoifi = SHARIAH_STANDARDS.find((s) => s.id === 'aaoifi');
    const egx33 = SHARIAH_STANDARDS.find((s) => s.id === 'egx33');
    expect(aaoifi).toMatchObject({ prohibitedRevenueMax: 5, debtMax: 30, prohibitedInvestmentsMax: 30, cashMax: 70 });
    expect(egx33).toMatchObject({ prohibitedRevenueMax: 10, debtMax: 33, prohibitedInvestmentsMax: 33, cashMax: 70 });
    expect(SCHOLARS_DEBT_MAX).toBe(50);
  });
});
