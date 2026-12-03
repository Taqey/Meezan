import { computeFinancialHealth, computeInvestment, DEFAULT_ASSISTANT_CONFIG } from './assistant-calc';

describe('AssistantCalc Engine', () => {
  it('should compute financial health, emergency target, and investment allocation summing to 100%', () => {
    const health = computeFinancialHealth({
      age: 28,
      incomeType: 'fixed',
      income: 20000,
      essentials: 12000,
      installments: 2000,
      wants: 6000,
      cash: 40000,
      emMode: 'unknown',
      stability: 'medium',
      ausChoice: 'yes'
    }, DEFAULT_ASSISTANT_CONFIG);

    expect(health.S_prime).toBeGreaterThan(0);
    expect(health.T).toBeGreaterThan(0);

    const inv = computeInvestment(health, {
      q1: '5', q2: '5', q3: '5', q4: '5', q5: '5', q6: '5', q7: '5',
      q8: 'maybe', q9: '3_to_5', q10: 'somewhat', q11: 'yes'
    }, DEFAULT_ASSISTANT_CONFIG);

    expect(inv.skipped).toBeFalse();
    const pcts = inv.percentages!;
    const sumPct = Math.round((pcts.fi + pcts.core + pcts.gold + pcts.sat) * 10) / 10;
    expect(sumPct).toBe(100);
    expect(inv.amounts!.fi + inv.amounts!.core + inv.amounts!.gold + inv.amounts!.sat).toBe(inv.amountsBase!);
  });

  it('should skip investment when S_prime <= 0 and provide deficit plan', () => {
    const health = computeFinancialHealth({
      age: 33, income: 12000, essentials: 9000, installments: 1500, wants: 3000, cash: 4000, ausChoice: 'no'
    });
    expect(health.S_prime).toBeLessThanOrEqual(0);
    expect(health.deficitPlan).toBeTruthy();

    const inv = computeInvestment(health, {});
    expect(inv.skipped).toBeTrue();
  });
});
