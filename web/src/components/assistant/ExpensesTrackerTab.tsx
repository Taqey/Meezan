'use client';

import React, { useEffect, useMemo, useState } from 'react';
import { Trash2 } from 'lucide-react';
import {
  computeExpenseAnalytics,
  createSampleExpenses,
  EXPENSE_CATEGORIES,
  EXPENSES_STORAGE_KEY,
  resolveSubcategoryLabel,
  type ExpenseEntry,
  type ExpensePeriodMode,
} from '@/lib/expense-tracker-engine';
import { ExpenseLineChart } from '@/components/assistant/ExpenseLineChart';
import { ExpenseCategoryChart } from '@/components/assistant/ExpenseCategoryChart';
import { ExpenseInsightsPanel } from '@/components/assistant/ExpenseInsightsPanel';
import { ExpenseQuickAddForm } from '@/components/assistant/ExpenseQuickAddForm';
import { ExpenseBudgetSyncCard } from '@/components/assistant/ExpenseBudgetSyncCard';

interface ExpensesTrackerTabProps {
  estimatedEssentialsEgp: number;
  estimatedWantsEgp: number;
  onSyncActualBudget: (essentialsEgp: number, wantsEgp: number) => void;
}

export function ExpensesTrackerTab({
  estimatedEssentialsEgp,
  estimatedWantsEgp,
  onSyncActualBudget,
}: ExpensesTrackerTabProps) {
  const [entries, setEntries] = useState<ExpenseEntry[]>([]);
  const [hydrated, setHydrated] = useState(false);
  const [mode, setMode] = useState<ExpensePeriodMode>('daily');

  useEffect(() => {
    try {
      const raw = localStorage.getItem(EXPENSES_STORAGE_KEY);
      if (raw) {
        const parsed = JSON.parse(raw);
        if (Array.isArray(parsed)) setEntries(parsed);
      }
    } catch {
      // start empty
    } finally {
      setHydrated(true);
    }
  }, []);

  useEffect(() => {
    if (!hydrated) return;
    try {
      localStorage.setItem(EXPENSES_STORAGE_KEY, JSON.stringify(entries));
    } catch {
      // ignore storage quota errors
    }
  }, [entries, hydrated]);

  const monthlyBudgetEgp = Math.max(3000, estimatedEssentialsEgp + estimatedWantsEgp);

  const analytics = useMemo(
    () => computeExpenseAnalytics(entries, mode, monthlyBudgetEgp),
    [entries, mode, monthlyBudgetEgp]
  );

  const handleAdd = (entry: Omit<ExpenseEntry, 'id'>) => {
    const id = `exp-${Date.now()}-${Math.random().toString(36).slice(2, 7)}`;
    setEntries((prev) => [{ id, ...entry }, ...prev]);
  };

  const handleDelete = (id: string) => {
    setEntries((prev) => prev.filter((e) => e.id !== id));
  };

  const handleLoadSample = () => {
    setEntries(createSampleExpenses());
  };

  const sortedRecent = useMemo(
    () => [...entries].sort((a, b) => b.date.localeCompare(a.date)).slice(0, 15),
    [entries]
  );

  return (
    <div className="flex flex-col gap-5">
      {/* Line Chart Trend (Daily / Weekly / Monthly) */}
      <ExpenseLineChart
        mode={mode}
        series={analytics.series}
        periodTotalEgp={analytics.periodTotalEgp}
        deltaPct={analytics.deltaPct}
        budgetThresholdEgp={analytics.budgetThresholdEgp}
        onChangeMode={setMode}
      />

      {/* Auto-Calibrate Plan Estimates vs Actual Tracked Expenses */}
      <ExpenseBudgetSyncCard
        estimatedEssentialsEgp={estimatedEssentialsEgp}
        estimatedWantsEgp={estimatedWantsEgp}
        projectedEssentialsEgp={analytics.projectedMonthEssentialsEgp}
        projectedWantsEgp={analytics.projectedMonthWantsEgp}
        onSyncActualBudget={onSyncActualBudget}
      />

      {/* Smart Insights + Category Breakdown */}
      <div className="grid grid-cols-1 lg:grid-cols-12 gap-5">
        <div className="lg:col-span-7">
          <ExpenseInsightsPanel insights={analytics.insights} />
        </div>
        <div className="lg:col-span-5">
          <ExpenseCategoryChart categories={analytics.categories} />
        </div>
      </div>

      {/* Quick Add Form + Recent Entries */}
      <div className="grid grid-cols-1 lg:grid-cols-12 gap-5">
        <div className="lg:col-span-6">
          <ExpenseQuickAddForm
            hasEntries={entries.length > 0}
            onAddExpense={handleAdd}
            onLoadSample={handleLoadSample}
          />
        </div>

        <section className="lg:col-span-6 rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-5 flex flex-col gap-3">
          <div className="flex items-center justify-between gap-2">
            <strong className="text-[15px] font-extrabold text-[var(--ink)]">آخر المصاريف المسجلة</strong>
            <span className="num-ltr text-[12px] font-bold text-[var(--ink-muted)]">
              {entries.length} عملية
            </span>
          </div>

          {sortedRecent.length === 0 ? (
            <p className="text-[13px] text-[var(--ink-muted)] m-0 py-6 text-center">
              لا توجد مصاريف مسجلة بعد — أضف أول مصروف أو جرّب البيانات التوضيحية.
            </p>
          ) : (
            <div className="flex flex-col gap-2 max-h-72 overflow-y-auto pr-1">
              {sortedRecent.map((e) => {
                const cat = EXPENSE_CATEGORIES[e.category];
                const subLabel = resolveSubcategoryLabel(e.category, e.subcategory);
                return (
                  <div
                    key={e.id}
                    className="flex items-center justify-between gap-3 p-3 rounded-2xl bg-[var(--bg)] border border-[var(--border)]"
                  >
                    <div className="flex items-center gap-2.5 min-w-0">
                      <i className="w-2.5 h-2.5 rounded-full shrink-0" style={{ backgroundColor: cat.color }} />
                      <div className="min-w-0">
                        <strong className="block text-[13px] text-[var(--ink)] truncate">{e.note}</strong>
                        <span className="num-ltr text-[11px] text-[var(--ink-muted)]">
                          {e.date} · {cat.labelAr}
                          {subLabel ? ` ← ${subLabel}` : ''}
                        </span>
                      </div>
                    </div>

                    <div className="flex items-center gap-2 shrink-0">
                      <strong className="num-ltr text-[13.5px] font-extrabold text-[var(--ink)]">
                        {e.amountEgp.toLocaleString('en-US')} EGP
                      </strong>
                      <button
                        type="button"
                        onClick={() => handleDelete(e.id)}
                        aria-label="حذف المصروف"
                        className="p-1.5 rounded-lg text-[var(--bad)] hover:bg-[var(--bad-soft)] cursor-pointer"
                      >
                        <Trash2 className="w-3.5 h-3.5" />
                      </button>
                    </div>
                  </div>
                );
              })}
            </div>
          )}
        </section>
      </div>
    </div>
  );
}
