import { describe, expect, it } from 'vitest';
import { resolveExpenseBudgetType } from './expense-categories';
import {
  computeExpenseAnalytics,
  createSampleExpenses,
  type ExpenseEntry,
} from './expense-tracker-engine';

describe('expense-tracker-engine', () => {
  const ref = new Date(2026, 5, 15); // June 15, 2026

  it('classifies essential vs wants subcategories accurately', () => {
    expect(resolveExpenseBudgetType('food', 'vegetables')).toBe('essential');
    expect(resolveExpenseBudgetType('food', 'meat')).toBe('essential');
    expect(resolveExpenseBudgetType('food', 'restaurants')).toBe('wants');
    expect(resolveExpenseBudgetType('bills', 'electricity')).toBe('essential');
    expect(resolveExpenseBudgetType('transport', 'fuel')).toBe('essential');
    expect(resolveExpenseBudgetType('shopping', 'clothes')).toBe('wants');
  });

  it('aggregates daily, weekly, and monthly series with subcategory breakdown', () => {
    const sample = createSampleExpenses(ref);
    expect(sample.length).toBeGreaterThan(10);

    const daily = computeExpenseAnalytics(sample, 'daily', 15000, ref);
    expect(daily.series).toHaveLength(14);
    expect(daily.categories.reduce((s, c) => s + c.pct, 0)).toBe(100);
    expect(daily.categories[0].subcategories.length).toBeGreaterThan(0);

    const weekly = computeExpenseAnalytics(sample, 'weekly', 15000, ref);
    expect(weekly.series).toHaveLength(8);
    expect(weekly.budgetThresholdEgp).toBe(Math.round(15000 / 4.33));

    const monthly = computeExpenseAnalytics(sample, 'monthly', 15000, ref);
    expect(monthly.series).toHaveLength(6);
    expect(monthly.budgetThresholdEgp).toBe(15000);
  });

  it('splits actual & projected essentials vs wants and triggers warnings on spikes', () => {
    const entries: ExpenseEntry[] = [
      { id: '1', date: '2026-06-14', amountEgp: 1000, category: 'food', subcategory: 'meat', note: 'لحوم' },
      { id: '2', date: '2026-06-15', amountEgp: 9000, category: 'shopping', subcategory: 'clothes', note: 'هدوم' },
    ];
    const result = computeExpenseAnalytics(entries, 'daily', 12000, ref);
    expect(result.actualMonthEssentialsEgp).toBe(1000);
    expect(result.actualMonthWantsEgp).toBe(9000);
    expect(result.projectedMonthEssentialsEgp).toBe(2000);
    expect(result.projectedMonthWantsEgp).toBe(18000);
    expect(result.deltaPct).toBe(800);
    expect(result.insights.some((i) => i.severity === 'danger')).toBe(true);
    expect(result.insights.some((i) => i.severity === 'warn')).toBe(true);
    expect(result.insights.some((i) => i.severity === 'tip' && i.titleAr.includes('هدوم وملابس'))).toBe(true);
  });

  it('handles empty entries gracefully', () => {
    const res = computeExpenseAnalytics([], 'daily', 15000, ref);
    expect(res.periodTotalEgp).toBe(0);
    expect(res.categories).toHaveLength(0);
    expect(res.insights[0]?.id).toBe('empty');
  });
});
