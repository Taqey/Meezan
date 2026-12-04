import { describe, expect, it } from 'vitest';
import {
  computeFinancialPlan,
  computeFinancingComparison,
  computeGoalPlan,
  computeInflationImpact,
  computePurification,
  computeRealEstateComparison,
  computeRebalancePlan,
} from './finance-engine';

describe('Meezan Finance Engine (TDD)', () => {
  it('computes DTI, emergency gap, and 100% bucket sum', () => {
    const res = computeFinancialPlan({
      age: 30,
      monthlyIncome: 30000,
      monthlyEssentials: 12000,
      monthlyInstallments: 6000,
      monthlyWants: 4000,
      cashSavings: 30000,
      highInterestDebt: 0,
      debtAprPct: 0,
      dependents: false,
      riskTolerance: 'medium',
      horizon: 'medium',
      experienceMode: 'hands_off',
      halalOnly: true,
    });

    expect(res.monthlySurplus).toBe(8000);
    expect(res.dtiPct).toBe(20);
    expect(res.dtiStatus).toBe('green');
    expect(res.emergencyTargetEgp).toBe((12000 + 6000) * 4);
    expect(res.emergencyGapEgp).toBe(42000);
    expect(res.buckets.reduce((s, b) => s + b.pct, 0)).toBe(100);
  });

  it('evaluates 0% installment opportunity cost and DTI safety', () => {
    const res = computeFinancingComparison({
      cashPrice: 120000,
      downPayment: 0,
      monthlyInstallment: 10000,
      months: 12,
      altAnnualReturnPct: 24,
      userIncome: 30000,
      userExistingInstallments: 3000,
    });

    expect(res.totalInstallmentPaid).toBe(120000);
    expect(res.netOpportunityAdvantage).toBeGreaterThan(0);
    expect(res.dtiSafe).toBe(false); // (3000 + 10000) / 30000 = 43.3% > 35%
  });

  it('compares buy vs rent and computes break-even', () => {
    const res = computeRealEstateComparison({
      propertyPrice: 3000000,
      downPayment: 600000,
      monthlyMortgage: 30000,
      monthlyRent: 15000,
      years: 10,
      propertyAppreciationPct: 18,
      investReturnPct: 22,
    });

    expect(res.buyEquityEgp).toBeGreaterThan(3000000);
    expect(res.rentPortfolioEgp).toBeGreaterThan(600000);
    expect(['buy', 'rent']).toContain(res.winner);
  });

  it('calculates inflation erosion and goal planner monthly contribution', () => {
    const inf = computeInflationImpact(100000, 24, 5, 26);
    expect(inf.idlePurchasingPower).toBeLessThan(100000);
    expect(inf.investedNominal).toBeGreaterThan(100000);

    const goal = computeGoalPlan(500000, 3, 24, 20);
    expect(goal.inflationAdjustedTarget).toBeGreaterThan(500000);
    expect(goal.requiredMonthly).toBeGreaterThan(0);
  });

  it('detects >=10% portfolio drift and directs extra cash to underweight buckets', () => {
    const plan = computeFinancialPlan({
      age: 30,
      monthlyIncome: 25000,
      monthlyEssentials: 10000,
      monthlyInstallments: 0,
      monthlyWants: 5000,
      cashSavings: 100000,
      highInterestDebt: 0,
      debtAprPct: 0,
      dependents: false,
      riskTolerance: 'medium',
      horizon: 'medium',
      experienceMode: 'hands_off',
      halalOnly: true,
    });

    const reb = computeRebalancePlan(
      plan.buckets,
      [{ bucket: 'fi', currentValueEgp: 100000 }], // 100% in fixed income -> huge drift!
      10000
    );

    expect(reb.hasDriftAlert).toBe(true);
    const fiRow = reb.rows.find((r) => r.bucket === 'fi')!;
    const coreRow = reb.rows.find((r) => r.bucket === 'core')!;
    expect(fiRow.suggestedNewContributionEgp).toBe(0); // overweight receives 0 of new cash
    expect(coreRow.suggestedNewContributionEgp).toBeGreaterThan(0);
  });

  it('computes shariah purification precisely', () => {
    const p = computePurification(1000, 2.5, 4);
    expect(p.grossDividend).toBe(2500);
    expect(p.purificationAmount).toBe(100);
    expect(p.netHalal).toBe(2400);
  });
});
