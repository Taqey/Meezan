import { describe, expect, it } from 'vitest';
import { computeFinancialPlan } from '../../lib/finance-engine';
import { DEFAULT_INPUT } from './wizard-questions';
import { buildMetricExplanations } from './methodology-references';
import type { MetricKey } from './types';

const EXPECTED_KEYS: MetricKey[] = [
  'risk_score',
  'monthly_investable',
  'dti',
  'emergency_fund',
  'allocation_rule',
  'real_return',
  'gold_hedge',
  'fund_scoring',
];

describe('buildMetricExplanations', () => {
  it('returns explanations for all 8 metrics with live user numbers and valid references', () => {
    const plan = computeFinancialPlan({ ...DEFAULT_INPUT, inflationRatePct: 13.9 });
    const map = buildMetricExplanations(DEFAULT_INPUT, plan, 13.9);

    for (const key of EXPECTED_KEYS) {
      const item = map[key];
      expect(item).toBeDefined();
      expect(item.titleAr.length).toBeGreaterThan(3);
      expect(item.formulaAr.length).toBeGreaterThan(3);
      expect(item.userCalculationAr.length).toBeGreaterThan(10);
      expect(item.references.length).toBeGreaterThanOrEqual(1);
      for (const ref of item.references) {
        expect(ref.url.startsWith('https://') || ref.url.startsWith('/')).toBe(true);
      }
    }

    expect(map.risk_score.valueDisplay).toContain(`${plan.sScore}/100`);
    expect(map.dti.valueDisplay).toBe(`${plan.dtiPct}%`);
    expect(map.real_return.valueDisplay).toContain(`${plan.expectedReturnNominal}%`);
    expect(map.real_return.valueDisplay).toContain(`${plan.expectedReturnReal}%`);
  });

  it('reflects conservative vs aggressive profiles accurately', () => {
    const aggressiveInput = {
      ...DEFAULT_INPUT,
      age: 26,
      cashSavings: 200000,
      horizon: 'over_10' as const,
      liquidityRisk: 'no' as const,
      behavioralScores: [10, 10, 10, 10, 10, 10, 10] as [number, number, number, number, number, number, number],
      halalOnly: false,
    };
    const plan = computeFinancialPlan({ ...aggressiveInput, inflationRatePct: 14 });
    const map = buildMetricExplanations(aggressiveInput, plan, 14);

    expect(map.risk_score.userCalculationAr).toContain('70/70');
    expect(map.fund_scoring.valueDisplay).toBe('كافة الصناديق المصرية');
  });
});
