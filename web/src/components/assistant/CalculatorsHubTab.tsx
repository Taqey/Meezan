'use client';

import React, { useState } from 'react';
import { Building2, Calculator, Flame, Target } from 'lucide-react';
import type { CalculatorSubTab } from '@/components/assistant/types';
import { FinancingCalculatorTab, type FinancingState } from '@/components/assistant/FinancingCalculatorTab';
import { RealEstateTab, type RealEstateState } from '@/components/assistant/RealEstateTab';
import { InflationTab, type InflationState } from '@/components/assistant/InflationTab';
import { GoalSimulatorTab, type GoalState } from '@/components/assistant/GoalSimulatorTab';
import type {
  computeFinancingComparison,
  computeGoalPlan,
  computeInflationImpact,
  computeRealEstateComparison,
} from '@/lib/finance-engine';

interface CalculatorsHubTabProps {
  fin: FinancingState;
  finResult: ReturnType<typeof computeFinancingComparison>;
  onChangeFin: (next: FinancingState) => void;
  re: RealEstateState;
  reResult: ReturnType<typeof computeRealEstateComparison>;
  onChangeRe: (next: RealEstateState) => void;
  inf: InflationState;
  infResult: ReturnType<typeof computeInflationImpact>;
  onChangeInf: (next: InflationState) => void;
  goal: GoalState;
  goalResult: ReturnType<typeof computeGoalPlan>;
  onChangeGoal: (next: GoalState) => void;
  platformInflationPct: number | null;
}

const SUB_TABS: ReadonlyArray<{
  id: CalculatorSubTab;
  label: string;
  icon: React.ComponentType<{ className?: string }>;
}> = [
  { id: 'financing', label: 'كاش vs تقسيط', icon: Calculator },
  { id: 'realestate', label: 'شقة vs إيجار', icon: Building2 },
  { id: 'inflation', label: 'حاسبة التضخم', icon: Flame },
  { id: 'goal', label: 'محاكي الأهداف', icon: Target },
];

export function CalculatorsHubTab({
  fin,
  finResult,
  onChangeFin,
  re,
  reResult,
  onChangeRe,
  inf,
  infResult,
  onChangeInf,
  goal,
  goalResult,
  onChangeGoal,
  platformInflationPct,
}: CalculatorsHubTabProps) {
  const [subTab, setSubTab] = useState<CalculatorSubTab>('financing');

  return (
    <div className="flex flex-col gap-5">
      <div className="grid grid-cols-2 sm:grid-cols-4 gap-2">
        {SUB_TABS.map((t) => {
          const Icon = t.icon;
          const active = subTab === t.id;
          return (
            <button
              key={t.id}
              type="button"
              onClick={() => setSubTab(t.id)}
              className={`flex items-center justify-center gap-2 px-3 py-3 rounded-2xl border text-[12.5px] sm:text-[13px] font-bold cursor-pointer transition-colors ${
                active
                  ? 'border-[var(--accent)] bg-[var(--accent-soft)] text-[var(--accent)]'
                  : 'border-[var(--border)] bg-[var(--surface)] text-[var(--ink-secondary)] hover:text-[var(--ink)]'
              }`}
            >
              <Icon className="w-4 h-4 shrink-0" />
              <span className="truncate">{t.label}</span>
            </button>
          );
        })}
      </div>

      {subTab === 'financing' && (
        <FinancingCalculatorTab fin={fin} finResult={finResult} onChange={onChangeFin} />
      )}
      {subTab === 'realestate' && (
        <RealEstateTab re={re} reResult={reResult} onChange={onChangeRe} />
      )}
      {subTab === 'inflation' && (
        <InflationTab
          inf={inf}
          infResult={infResult}
          platformInflationPct={platformInflationPct}
          onChange={onChangeInf}
        />
      )}
      {subTab === 'goal' && (
        <GoalSimulatorTab
          goal={goal}
          goalResult={goalResult}
          platformInflationPct={platformInflationPct}
          onChange={onChangeGoal}
        />
      )}
    </div>
  );
}
