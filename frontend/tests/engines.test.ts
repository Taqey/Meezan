import { describe, expect, it } from 'vitest';
import { calculateCdBreakEven } from '@meezan/core/engines/calculateCdBreakEven';
import { calculateDtiStatus } from '@meezan/core/engines/calculateDtiStatus';
import { calculateFinancialIndependence } from '@meezan/core/engines/calculateFinancialIndependence';
import { calculateFisherRealReturn } from '@meezan/core/engines/calculateFisherRealReturn';
import { calculateGrahamFairValue } from '@meezan/core/engines/calculateGrahamFairValue';
import { calculatePurification } from '@meezan/core/engines/calculatePurification';
import { calculateRentVsBuy } from '@meezan/core/engines/calculateRentVsBuy';
import { calculateTrueReducingApr } from '@meezan/core/engines/calculateTrueReducingApr';
import { calculateZakat } from '@meezan/core/engines/calculateZakat';
import { evaluateAssistantPlan } from '@meezan/core/engines/evaluateAssistantPlan';

describe('Financial Engines', () => {
  it('computes Graham Fair Value accurately and rejects non-positive inputs', () => {
    const fv = calculateGrahamFairValue(10, 40);
    expect(fv).toBeCloseTo(Math.sqrt(22.5 * 10 * 40), 4);
    expect(calculateGrahamFairValue(0, 40)).toBeNull();
    expect(calculateGrahamFairValue(10, -5)).toBeNull();
  });

  it('computes Fisher real return above inflation', () => {
    const real = calculateFisherRealReturn(0.32, 0.20);
    expect(real).toBeCloseTo(0.10, 4);
  });

  it('exposes true reducing APR higher than advertised flat rate', () => {
    const result = calculateTrueReducingApr(300000, 36, 14, 2.5);
    expect(result.trueAprPercent).toBeGreaterThan(25);
    expect(result.trueAprPercent).toBeLessThan(28);
    expect(result.totalHiddenCost).toBeCloseTo(133500, 0);
  });

  it('classifies DTI thresholds correctly', () => {
    expect(calculateDtiStatus(8000, 30000).status).toBe('safe');
    expect(calculateDtiStatus(12000, 30000).status).toBe('caution');
    expect(calculateDtiStatus(15000, 30000).status).toBe('high');
  });

  it('evaluates Assistant plan with Stol vs CapacityCap and 8 scenarios', () => {
    const plan = evaluateAssistantPlan({
      monthlyNetIncomeEgp: 45000,
      essentialExpensesEgp: 15000,
      variableExpensesEgp: 5000,
      monthlyInstallmentsEgp: 5000,
      highInterestDebtEgp: 0,
      highInterestAprPercent: 0,
      emergencyCashEgp: 80000,
      age: 32,
      incomeStability: 'stable',
      supportsFamily: true,
      soleBreadwinner: false,
      behavioralScores: [10, 10, 5, 5, 10, 5, 10],
      liquidityNeed: 'no',
      horizon: 'gt5',
      goldPreference: 'standard',
      halalOnly: true,
      guidanceMode: 'hands_off',
    });
    expect(plan.monthlySurplusEgp).toBe(20000);
    expect(plan.scenarioKey).toBe('balanced_growth');
    expect(plan.finalRiskScore).toBeLessThanOrEqual(plan.stolScore);
    expect(plan.allocations.reduce((s, a) => s + a.percent, 0)).toBe(100);
  });

  it('computes 4-approach Shariah purification and Zakat nisab', () => {
    const purif = calculatePurification({
      approach: 'aaoifi',
      purificationRatioPercent: 3,
      dividendsEgp: 10000,
      realizedCapitalGainEgp: 5000,
      sharesCount: 1000,
      prohibitedIncomePerShareEgp: 0.4,
      holdingDays: 182.5,
    });
    expect(purif.purificationAmountEgp).toBeCloseTo(200, 1);

    const zakat = calculateZakat({
      cashAndBankEgp: 500000,
      gold24kGrams: 10,
      gold21kGrams: 20,
      gold24kPricePerGramEgp: 4300,
      stocksMarketValueEgp: 100000,
      fundsValueEgp: 0,
      shortTermDebtsEgp: 50000,
    });
    expect(zakat.isZakatDue).toBe(true);
    expect(zakat.zakatDueEgp).toBeGreaterThan(0);
  });

  it('compares Rent vs Buy, Financial Independence, and CD Break-Even', () => {
    const rvb = calculateRentVsBuy({
      propertyPriceEgp: 3000000,
      downPaymentPercent: 20,
      monthlyRentEgp: 12000,
      monthlyInstallmentEgp: 38000,
      years: 10,
      propertyAppreciationPercent: 18,
      investmentReturnPercent: 22,
    });
    expect(rvb.projectedPropertyValueEgp).toBeGreaterThan(0);

    const fi = calculateFinancialIndependence(240000, 500000, 20000, 4);
    expect(fi.targetCapitalEgp).toBe(6000000);
    expect(fi.yearsToGoal).toBeGreaterThan(0);

    const cd = calculateCdBreakEven(200000, 24, 19, 15000, 27);
    expect(cd.keepCdFinalValueEgp).toBeGreaterThan(200000);
  });
});
