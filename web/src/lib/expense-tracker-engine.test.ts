import { describe, expect, it } from 'vitest';
import {
  computeExpenseAnalytics,
  createSampleExpenses,
  type ExpenseEntry,
} from './expense-tracker-engine';

describe('expense-tracker-engine', () => {
  const ref = new Date(2026, 5, 15); // June 15, 2026

  it('aggregates daily, weekly, and monthly series with category percentages summing to 100', () => {
    const sample = createSampleExpenses(ref);
    expect(sample.length).toBeGreaterThan(10);

    const daily = computeExpenseAnalytics(sample, 'daily', 15000, ref);
    expect(daily.series).toHaveLength(14);
    expect(daily.categories.reduce((s, c) => s + c.pct, 0)).toBe(100);

    const weekly = computeExpenseAnalytics(sample, 'weekly', 15000, ref);
    expect(weekly.series).toHaveLength(8);
    expect(weekly.budgetThresholdEgp).toBe(Math.round(15000 / 4.33));

    const monthly = computeExpenseAnalytics(sample, 'monthly', 15000, ref);
    expect(monthly.series).toHaveLength(6);
    expect(monthly.budgetThresholdEgp).toBe(15000);
  });

  it('triggers burn-rate danger and spike warning when spending jumps over budget', () => {
    const entries: ExpenseEntry[] = [
      { id: '1', date: '2026-06-14', amountEgp: 1000, category: 'food', note: 'yesterday' },
      { id: '2', date: '2026-06-15', amountEgp: 9000, category: 'shopping', note: 'today spike' },
    ];
    const result = computeExpenseAnalytics(entries, 'daily', 12000, ref);
    expect(result.deltaPct).toBe(800);
    expect(result.insights.some((i) => i.severity === 'danger')).toBe(true);
    expect(result.insights.some((i) => i.severity === 'warn')).toBe(true);
    expect(result.insights.some((i) => i.severity === 'tip')).toBe(true);
  });

  it('handles empty entries gracefully', () => {
    const res = computeExpenseAnalytics([], 'daily', 15000, ref);
    expect(res.periodTotalEgp).toBe(0);
    expect(res.categories).toHaveLength(0);
    expect(res.insights[0]?.id).toBe('empty');
  });
});
