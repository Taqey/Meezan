'use client';

import React from 'react';
import { HelpCircle } from 'lucide-react';
import type { FinancialPlanResult } from '@/lib/finance-engine';
import type { MetricKey } from '@/components/assistant/types';

interface SafetyGaugesChartProps {
  plan: FinancialPlanResult;
  onExplain: (key: MetricKey) => void;
}

function RingGauge({
  pct,
  color,
  centerText,
  label,
}: {
  pct: number;
  color: string;
  centerText: string;
  label: string;
}) {
  const clamped = Math.max(0, Math.min(100, pct));
  const r = 34;
  const c = 2 * Math.PI * r;
  const offset = c * (1 - clamped / 100);

  return (
    <svg
      viewBox="0 0 92 92"
      className="w-20 h-20 shrink-0"
      style={{ direction: 'ltr' }}
      aria-label={label}
    >
      <circle cx="46" cy="46" r={r} fill="none" stroke="var(--surface-subtle)" strokeWidth="8" />
      <circle
        cx="46"
        cy="46"
        r={r}
        fill="none"
        stroke={color}
        strokeWidth="8"
        strokeLinecap="round"
        strokeDasharray={c}
        strokeDashoffset={offset}
        transform="rotate(-90 46 46)"
      />
      <text x="46" y="50" textAnchor="middle" fill="var(--ink)" fontSize="14" fontWeight="800">
        {centerText}
      </text>
    </svg>
  );
}

export function SafetyGaugesChart({ plan, onExplain }: SafetyGaugesChartProps) {
  const dtiColor =
    plan.dtiStatus === 'green' ? '#10b981' : plan.dtiStatus === 'yellow' ? '#f59e0b' : '#ef4444';
  const dtiLabel =
    plan.dtiStatus === 'green' ? 'آمن ≤ 36%' : plan.dtiStatus === 'yellow' ? 'حذر 36%–43%' : 'ضغط > 43%';

  return (
    <div className="grid grid-cols-1 md:grid-cols-2 gap-3.5">
      {/* DTI Radial Card */}
      <div className="p-4 rounded-2xl bg-[var(--bg)] border border-[var(--border)] flex items-center gap-3.5">
        <RingGauge
          pct={Math.min(100, plan.dtiPct)}
          color={dtiColor}
          centerText={`${plan.dtiPct}%`}
          label={`نسبة الأقساط ${plan.dtiPct}%`}
        />
        <div className="min-w-0 flex-1 flex flex-col gap-1">
          <div className="flex items-center justify-between gap-2">
            <span className="text-[12.5px] font-bold text-[var(--ink-secondary)]">نسبة الأقساط (DTI)</span>
            <button
              type="button"
              onClick={() => onExplain('dti')}
              aria-label="شرح نسبة الأقساط"
              className="text-[var(--accent)] cursor-pointer p-0.5"
            >
              <HelpCircle className="w-4 h-4" />
            </button>
          </div>
          <strong className="text-[14px] text-[var(--ink)]">{dtiLabel}</strong>
          <span className="text-[11.5px] text-[var(--ink-muted)]">الحد المصرفي الآمن حتى 36%</span>
        </div>
      </div>

      {/* Emergency Radial Card */}
      <div className="p-4 rounded-2xl bg-[var(--bg)] border border-[var(--border)] flex items-center gap-3.5">
        <RingGauge
          pct={plan.emergencyCoveragePct}
          color={plan.emergencyCoveragePct >= 100 ? '#10b981' : '#0ea5e9'}
          centerText={`${plan.emergencyCoveragePct}%`}
          label={`تغطية الطوارئ ${plan.emergencyCoveragePct}%`}
        />
        <div className="min-w-0 flex-1 flex flex-col gap-1">
          <div className="flex items-center justify-between gap-2">
            <span className="text-[12.5px] font-bold text-[var(--ink-secondary)]">
              الطوارئ ({plan.emergencyMonths} ش)
            </span>
            <button
              type="button"
              onClick={() => onExplain('emergency_fund')}
              aria-label="شرح صندوق الطوارئ"
              className="text-[var(--accent)] cursor-pointer p-0.5"
            >
              <HelpCircle className="w-4 h-4" />
            </button>
          </div>
          <strong className="num-ltr text-[14px] text-[var(--ink)]">
            {plan.emergencyGapEgp > 0
              ? `فجوة ${plan.emergencyGapEgp.toLocaleString('en-US')} EGP`
              : 'مكتمل 100%'}
          </strong>
          <span className="num-ltr text-[11.5px] text-[var(--ink-muted)]">
            الهدف: {plan.emergencyTargetEgp.toLocaleString('en-US')} EGP
          </span>
        </div>
      </div>
    </div>
  );
}
