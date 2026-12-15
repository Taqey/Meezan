'use client';

import React, { useState } from 'react';
import { CheckCircle2, RefreshCw } from 'lucide-react';

interface ExpenseBudgetSyncCardProps {
  estimatedEssentialsEgp: number;
  estimatedWantsEgp: number;
  projectedEssentialsEgp: number;
  projectedWantsEgp: number;
  onSyncActualBudget: (essentialsEgp: number, wantsEgp: number) => void;
}

export function ExpenseBudgetSyncCard({
  estimatedEssentialsEgp,
  estimatedWantsEgp,
  projectedEssentialsEgp,
  projectedWantsEgp,
  onSyncActualBudget,
}: ExpenseBudgetSyncCardProps) {
  const [synced, setSynced] = useState(false);

  if (projectedEssentialsEgp === 0 && projectedWantsEgp === 0) {
    return null;
  }

  const nextEssentials = projectedEssentialsEgp > 0 ? projectedEssentialsEgp : estimatedEssentialsEgp;
  const nextWants = projectedWantsEgp > 0 ? projectedWantsEgp : estimatedWantsEgp;

  const essDiff = nextEssentials - estimatedEssentialsEgp;
  const wantsDiff = nextWants - estimatedWantsEgp;

  const handleSync = () => {
    onSyncActualBudget(nextEssentials, nextWants);
    setSynced(true);
    setTimeout(() => setSynced(false), 3000);
  };

  return (
    <section className="rounded-3xl bg-[var(--surface)] border border-[var(--accent)]/40 p-4 sm:p-5 flex flex-col gap-3.5">
      <div className="flex flex-wrap items-center justify-between gap-2">
        <div>
          <strong className="block text-[14.5px] font-extrabold text-[var(--ink)]">
            ضبط خطتك المالية بالمصاريف الفعلية
          </strong>
          <span className="text-[12px] text-[var(--ink-secondary)]">
            بدل التقدير المبدئي في الأسئلة، ميزان يحسب المتوقع الشهري من مصاريفك اليومية ويظبط خطتك تلقائياً.
          </span>
        </div>

        <button
          type="button"
          onClick={handleSync}
          className="inline-flex items-center gap-1.5 px-4 py-2 rounded-xl bg-[var(--accent)] text-[var(--accent-fg)] text-[12.5px] font-bold cursor-pointer shrink-0"
        >
          {synced ? <CheckCircle2 className="w-4 h-4" /> : <RefreshCw className="w-4 h-4" />}
          <span>{synced ? 'تم تحديث خطتك المالية!' : 'تحديث خطتي بالمصاريف الفعلية'}</span>
        </button>
      </div>

      <div className="grid grid-cols-1 sm:grid-cols-2 gap-3 text-[12.5px]">
        <div className="p-3 rounded-2xl bg-[var(--bg)] border border-[var(--border)] flex items-center justify-between gap-2">
          <div>
            <span className="block text-[11px] font-bold text-[var(--ink-muted)]">الأساسيات (تقديرك ← المتوقع فعلياً)</span>
            <strong className="num-ltr text-[14px] text-[var(--ink)]">
              {estimatedEssentialsEgp.toLocaleString('en-US')} ← {nextEssentials.toLocaleString('en-US')} EGP
            </strong>
          </div>
          {essDiff !== 0 && (
            <span
              className={`num-ltr px-2 py-0.5 rounded-full text-[11px] font-extrabold ${
                essDiff > 0 ? 'bg-[var(--warn-soft)] text-[var(--warn)]' : 'bg-[var(--good-soft)] text-[var(--good)]'
              }`}
            >
              {essDiff > 0 ? `+${essDiff.toLocaleString('en-US')}` : essDiff.toLocaleString('en-US')}
            </span>
          )}
        </div>

        <div className="p-3 rounded-2xl bg-[var(--bg)] border border-[var(--border)] flex items-center justify-between gap-2">
          <div>
            <span className="block text-[11px] font-bold text-[var(--ink-muted)]">الترفيه والمتغيرات (تقديرك ← المتوقع فعلياً)</span>
            <strong className="num-ltr text-[14px] text-[var(--ink)]">
              {estimatedWantsEgp.toLocaleString('en-US')} ← {nextWants.toLocaleString('en-US')} EGP
            </strong>
          </div>
          {wantsDiff !== 0 && (
            <span
              className={`num-ltr px-2 py-0.5 rounded-full text-[11px] font-extrabold ${
                wantsDiff > 0 ? 'bg-[var(--warn-soft)] text-[var(--warn)]' : 'bg-[var(--good-soft)] text-[var(--good)]'
              }`}
            >
              {wantsDiff > 0 ? `+${wantsDiff.toLocaleString('en-US')}` : wantsDiff.toLocaleString('en-US')}
            </span>
          )}
        </div>
      </div>
    </section>
  );
}
