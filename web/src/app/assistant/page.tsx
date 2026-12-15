'use client';

import React, { useEffect, useMemo, useRef, useState } from 'react';
import { useAuth } from '@/context/AuthContext';
import { apiFetch } from '@/lib/api';
import {
  computeFinancialPlan,
  computeFinancingComparison,
  computeGoalPlan,
  computeInflationImpact,
  computeRealEstateComparison,
  computeRebalancePlan,
  type BucketKey,
  type FinancialInput,
} from '@/lib/finance-engine';
import type {
  DashTab,
  MetricKey,
  PortfolioHolding,
  RecommendedItem,
} from '@/components/assistant/types';
import {
  DEFAULT_INPUT,
  STORAGE_KEY,
  type QuestionId,
} from '@/components/assistant/wizard-questions';
import { buildMetricExplanations } from '@/components/assistant/methodology-references';
import { AssistantWizard } from '@/components/assistant/AssistantWizard';
import { AssistantStoryTour } from '@/components/assistant/AssistantStoryTour';
import { AssistantTopNav } from '@/components/assistant/AssistantTopNav';
import { GuestSaveBanner } from '@/components/assistant/GuestSaveBanner';
import { PersonalityHeroCard } from '@/components/assistant/PersonalityHeroCard';
import { SafetyHealthSection } from '@/components/assistant/SafetyHealthSection';
import { AllocationStorySection } from '@/components/assistant/AllocationStorySection';
import { ProInvestorGuideSection } from '@/components/assistant/ProInvestorGuideSection';
import { RecommendedFundsSection } from '@/components/assistant/RecommendedFundsSection';
import { ExpensesTrackerTab } from '@/components/assistant/ExpensesTrackerTab';
import { HoldingsRebalanceTab } from '@/components/assistant/HoldingsRebalanceTab';
import { CalculatorsHubTab } from '@/components/assistant/CalculatorsHubTab';
import type { FinancingState } from '@/components/assistant/FinancingCalculatorTab';
import type { RealEstateState } from '@/components/assistant/RealEstateTab';
import type { InflationState } from '@/components/assistant/InflationTab';
import type { GoalState } from '@/components/assistant/GoalSimulatorTab';
import { MetricExplainModal } from '@/components/assistant/MetricExplainModal';
import { FundAlternativesModal } from '@/components/assistant/FundAlternativesModal';

export default function AssistantPage() {
  const { user } = useAuth();

  const [hydrating, setHydrating] = useState(true);
  const [hasCompleted, setHasCompleted] = useState(false);
  const [showStoryTour, setShowStoryTour] = useState(false);
  const [step, setStep] = useState(0);
  const [input, setInput] = useState<FinancialInput>(DEFAULT_INPUT);
  const autoAdvanceTimerRef = useRef<ReturnType<typeof setTimeout> | null>(null);
  const [dashTab, setDashTab] = useState<DashTab>('plan');

  const [activeExplainKey, setActiveExplainKey] = useState<MetricKey | null>(null);
  const [recommendations, setRecommendations] = useState<RecommendedItem[]>([]);
  const [altsModalRec, setAltsModalRec] = useState<RecommendedItem | null>(null);
  const [recsLoading, setRecsLoading] = useState(false);
  const [recsError, setRecsError] = useState(false);
  const [recsRetryNonce, setRecsRetryNonce] = useState(0);

  const [holdings, setHoldings] = useState<PortfolioHolding[]>([]);
  const [newAssetBucket, setNewAssetBucket] = useState<BucketKey>('core');
  const [newAssetName, setNewAssetName] = useState('');
  const [newAssetValue, setNewAssetValue] = useState(50000);

  const [fin, setFin] = useState<FinancingState>({
    cashPrice: 120000,
    downPayment: 20000,
    monthlyInstallment: 8500,
    months: 12,
    altReturn: 23,
  });
  const [re, setRe] = useState<RealEstateState>({
    price: 3200000,
    down: 640000,
    mortgage: 32000,
    rent: 16000,
    years: 10,
    appPct: 18,
    invPct: 23,
  });
  const [inf, setInf] = useState<InflationState>({ amount: 100000, infPct: 13.9, years: 5, retPct: 26 });
  const [goal, setGoal] = useState<GoalState>({ target: 500000, years: 3, retPct: 24, infPct: 13.9 });
  const [platformInflationPct, setPlatformInflationPct] = useState<number | null>(null);

  useEffect(() => {
    if (!altsModalRec) return;
    const onKeyDown = (e: KeyboardEvent) => {
      if (e.key === 'Escape') setAltsModalRec(null);
    };
    window.addEventListener('keydown', onKeyDown);
    return () => window.removeEventListener('keydown', onKeyDown);
  }, [altsModalRec]);

  useEffect(() => {
    let active = true;
    apiFetch<Record<string, string>>('/api/settings/public')
      .then((map) => {
        if (!active || !map) return;
        const raw = map['ASSISTANT_INFLATION_RATE'] ?? map['التضخم'];
        const parsed = raw != null ? Number(raw) : NaN;
        if (Number.isFinite(parsed) && parsed > 0) {
          setPlatformInflationPct(parsed);
          setInf((prev) => ({ ...prev, infPct: parsed }));
          setGoal((prev) => ({ ...prev, infPct: parsed }));
        }
      })
      .catch(() => {});
    return () => {
      active = false;
    };
  }, []);

  useEffect(() => {
    let active = true;
    (async () => {
      try {
        if (user) {
          const [prof, holds] = await Promise.all([
            apiFetch<{ hasProfile: boolean; profileJson: string }>('/api/me/profile', { auth: true }).catch(() => null),
            apiFetch<PortfolioHolding[]>('/api/me/holdings', { auth: true }).catch(() => []),
          ]);
          if (!active) return;
          if (prof?.hasProfile && prof.profileJson && prof.profileJson !== '{}') {
            setInput({ ...DEFAULT_INPUT, ...JSON.parse(prof.profileJson) });
            setHasCompleted(true);
          }
          if (Array.isArray(holds)) setHoldings(holds);
        } else {
          const raw = localStorage.getItem(STORAGE_KEY);
          if (raw) {
            setInput({ ...DEFAULT_INPUT, ...JSON.parse(raw) });
            setHasCompleted(true);
          }
        }
      } catch {
        // start fresh
      } finally {
        if (active) setHydrating(false);
      }
    })();
    return () => {
      active = false;
    };
  }, [user]);

  const effectiveInflation = platformInflationPct ?? 13.9;
  const plan = useMemo(
    () => computeFinancialPlan({ ...input, inflationRatePct: effectiveInflation }),
    [input, effectiveInflation]
  );
  const explanations = useMemo(
    () => buildMetricExplanations(input, plan, effectiveInflation),
    [input, plan, effectiveInflation]
  );
  const finResult = useMemo(
    () =>
      computeFinancingComparison({
        cashPrice: fin.cashPrice,
        downPayment: fin.downPayment,
        monthlyInstallment: fin.monthlyInstallment,
        months: fin.months,
        altAnnualReturnPct: fin.altReturn,
        userIncome: input.monthlyIncome,
        userExistingInstallments: input.monthlyInstallments,
      }),
    [fin, input.monthlyIncome, input.monthlyInstallments]
  );
  const reResult = useMemo(
    () =>
      computeRealEstateComparison({
        propertyPrice: re.price,
        downPayment: re.down,
        monthlyMortgage: re.mortgage,
        monthlyRent: re.rent,
        years: re.years,
        propertyAppreciationPct: re.appPct,
        investReturnPct: re.invPct,
      }),
    [re]
  );
  const infResult = useMemo(() => computeInflationImpact(inf.amount, inf.infPct, inf.years, inf.retPct), [inf]);
  const goalResult = useMemo(() => computeGoalPlan(goal.target, goal.years, goal.retPct, goal.infPct), [goal]);
  const rebalance = useMemo(
    () => computeRebalancePlan(plan.buckets, holdings, plan.monthlyInvestableEgp),
    [plan.buckets, holdings, plan.monthlyInvestableEgp]
  );

  const bucketKeysParam = useMemo(() => plan.buckets.map((b) => b.key).join(','), [plan.buckets]);

  useEffect(() => {
    if (!hasCompleted || !bucketKeysParam) return;
    let active = true;
    const requestedBuckets = bucketKeysParam.split(',').filter(Boolean);
    setRecsLoading(true);
    setRecsError(false);

    (async () => {
      try {
        const res = await apiFetch<{ recommendations: RecommendedItem[] }>('/api/public/assistant/recommend-funds', {
          method: 'POST',
          body: JSON.stringify({ buckets: requestedBuckets, halalOnly: input.halalOnly }),
        });
        if (active && Array.isArray(res?.recommendations) && res.recommendations.length > 0) {
          setRecommendations(res.recommendations);
          setRecsLoading(false);
          return;
        }
      } catch {
        // Fallback below
      }

      try {
        const fundsRes = await apiFetch<{ items: RecommendedItem['fund'][] }>(
          `/api/funds?page=1&pageSize=100&sortBy=return1Y&sortDir=desc${input.halalOnly ? '&isIslamic=true' : ''}`
        );
        if (!active) return;
        if (fundsRes?.items && fundsRes.items.length > 0) {
          const used = new Set<number>();
          const mapped: RecommendedItem[] = [];
          for (const key of requestedBuckets) {
            const match = fundsRes.items.find((f) => !used.has(f.id));
            if (match) {
              used.add(match.id);
              mapped.push({ bucket: key, fund: match });
            }
          }
          setRecommendations(mapped);
          setRecsLoading(false);
          return;
        }
        setRecsError(true);
      } catch {
        if (active) setRecsError(true);
      } finally {
        if (active) setRecsLoading(false);
      }
    })();
    return () => {
      active = false;
    };
  }, [hasCompleted, input.experienceMode, input.halalOnly, bucketKeysParam, recsRetryNonce]);

  const persistProfile = async (nextInput: FinancialInput) => {
    localStorage.setItem(STORAGE_KEY, JSON.stringify(nextInput));
    if (user) {
      try {
        await apiFetch('/api/me/profile', {
          method: 'PUT',
          auth: true,
          body: JSON.stringify({ profileJson: JSON.stringify(nextInput) }),
        });
      } catch {
        // local copy already saved
      }
    }
  };

  useEffect(() => {
    return () => {
      if (autoAdvanceTimerRef.current) clearTimeout(autoAdvanceTimerRef.current);
    };
  }, []);

  const activeQuestions = useMemo<QuestionId[]>(() => {
    const base: QuestionId[] = [
      'monthlyIncome',
      'monthlyEssentials',
      'monthlyWants',
      'age',
      'monthlyInstallments',
      'highInterestDebt',
    ];
    if (input.highInterestDebt > 0) base.push('debtAprPct');
    base.push(
      'cashSavings',
      'dependents',
      'incomeStability',
      'experienceMode',
      'q1',
      'q2',
      'q3',
      'q4',
      'q5',
      'q6',
      'q7',
      'liquidityRisk',
      'horizon',
      'goldPreference',
      'halalOnly'
    );
    return base;
  }, [input.highInterestDebt]);

  const safeStep = Math.min(step, activeQuestions.length - 1);

  const clearAutoAdvance = () => {
    if (autoAdvanceTimerRef.current) {
      clearTimeout(autoAdvanceTimerRef.current);
      autoAdvanceTimerRef.current = null;
    }
  };

  const advanceWithDelay = () => {
    clearAutoAdvance();
    autoAdvanceTimerRef.current = setTimeout(() => {
      setStep((s) => Math.min(activeQuestions.length - 1, s + 1));
    }, 180);
  };

  const essentialPresets = useMemo(() => {
    const inc = Math.max(input.monthlyIncome, 3000);
    const ratios = [
      { pct: 30, label: 'مقتصدة (30%)' },
      { pct: 45, label: 'متوازنة (45%)' },
      { pct: 60, label: 'مرتفعة (60%)' },
      { pct: 75, label: 'ضغط عالٍ (75%)' },
    ];
    const seen = new Set<number>();
    return ratios
      .map((r) => {
        const val = Math.round((inc * (r.pct / 100)) / 500) * 500;
        return { label: `${val.toLocaleString('en-US')} ج.م`, value: val, sublabel: r.label };
      })
      .filter((item) => {
        if (seen.has(item.value)) return false;
        seen.add(item.value);
        return true;
      });
  }, [input.monthlyIncome]);

  const completeWizard = async () => {
    clearAutoAdvance();
    await persistProfile(input);
    setHasCompleted(true);
    setShowStoryTour(true);
    setDashTab('plan');
  };

  const addHolding = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!user || !newAssetName.trim() || newAssetValue < 0) return;
    try {
      const created = await apiFetch<PortfolioHolding>('/api/me/holdings', {
        method: 'POST',
        auth: true,
        body: JSON.stringify({
          bucket: newAssetBucket,
          assetName: newAssetName.trim(),
          currentValueEgp: Number(newAssetValue),
        }),
      });
      setHoldings((prev) => [created, ...prev]);
      setNewAssetName('');
    } catch {
      // ignore
    }
  };

  const deleteHolding = async (id: number) => {
    if (!user) return;
    try {
      await apiFetch(`/api/me/holdings/${id}`, { method: 'DELETE', auth: true });
      setHoldings((prev) => prev.filter((h) => h.id !== id));
    } catch {
      // ignore
    }
  };

  if (hydrating) {
    return (
      <div className="min-h-screen grid place-items-center bg-[var(--bg)]">
        <p className="text-[15px] font-semibold text-[var(--ink-muted)]">جاري تجهيز مساعدك الاقتصادي...</p>
      </div>
    );
  }

  return (
    <div className="min-h-screen bg-[var(--bg)] flex flex-col min-w-0">
      {!hasCompleted ? (
        <AssistantWizard
          input={input}
          onChangeInput={setInput}
          activeQuestions={activeQuestions}
          safeStep={safeStep}
          essentialPresets={essentialPresets}
          onPrev={() => {
            clearAutoAdvance();
            setStep((s) => Math.max(0, s - 1));
          }}
          onNext={() => {
            clearAutoAdvance();
            setStep((s) => Math.min(activeQuestions.length - 1, s + 1));
          }}
          onAdvanceWithDelay={advanceWithDelay}
          onComplete={completeWizard}
        />
      ) : showStoryTour ? (
        <AssistantStoryTour
          input={input}
          plan={plan}
          recommendations={recommendations}
          onExplain={setActiveExplainKey}
          onFinish={() => setShowStoryTour(false)}
        />
      ) : (
        <div className="flex-1 flex flex-col min-w-0">
          <AssistantTopNav
            dashTab={dashTab}
            investorTypeAr={plan.investorTypeAr}
            sScore={plan.sScore}
            onSelectTab={setDashTab}
            onOpenTour={() => setShowStoryTour(true)}
            onResetWizard={() => {
              setHasCompleted(false);
              setShowStoryTour(false);
              setStep(0);
            }}
          />

          <div className="flex-1 min-w-0 p-4 sm:p-6 lg:p-8 max-w-[1160px] w-full mx-auto pb-24 lg:pb-10 flex flex-col gap-5">
            {!user && <GuestSaveBanner />}

            {dashTab === 'plan' && (
              <div className="flex flex-col gap-5">
                <PersonalityHeroCard input={input} plan={plan} onExplain={setActiveExplainKey} />
                <SafetyHealthSection plan={plan} onExplain={setActiveExplainKey} />
                <AllocationStorySection
                  input={input}
                  plan={plan}
                  inflationPct={effectiveInflation}
                  onToggleSimplified={(simplified) => setInput({ ...input, simplifiedBalancedMode: simplified })}
                  onExplain={setActiveExplainKey}
                />
                {input.experienceMode === 'self_directed' && (
                  <ProInvestorGuideSection input={input} plan={plan} />
                )}
                <RecommendedFundsSection
                  input={input}
                  plan={plan}
                  recommendations={recommendations}
                  recsLoading={recsLoading}
                  recsError={recsError}
                  onRetry={() => setRecsRetryNonce((n) => n + 1)}
                  onOpenAlternatives={setAltsModalRec}
                  onExplain={setActiveExplainKey}
                />
              </div>
            )}

            {dashTab === 'expenses' && (
              <ExpensesTrackerTab
                estimatedEssentialsEgp={input.monthlyEssentials}
                estimatedWantsEgp={input.monthlyWants}
                onSyncActualBudget={(essentialsEgp, wantsEgp) => {
                  const next = {
                    ...input,
                    monthlyEssentials: essentialsEgp,
                    monthlyWants: wantsEgp,
                  };
                  setInput(next);
                  void persistProfile(next);
                }}
              />
            )}

            {dashTab === 'holdings' && (
              <HoldingsRebalanceTab
                isAuthenticated={Boolean(user)}
                holdings={holdings}
                newAssetBucket={newAssetBucket}
                newAssetName={newAssetName}
                newAssetValue={newAssetValue}
                rebalance={rebalance}
                onChangeBucket={setNewAssetBucket}
                onChangeName={setNewAssetName}
                onChangeValue={setNewAssetValue}
                onAddHolding={addHolding}
                onDeleteHolding={deleteHolding}
              />
            )}

            {dashTab === 'calculators' && (
              <CalculatorsHubTab
                fin={fin}
                finResult={finResult}
                onChangeFin={setFin}
                re={re}
                reResult={reResult}
                onChangeRe={setRe}
                inf={inf}
                infResult={infResult}
                onChangeInf={setInf}
                goal={goal}
                goalResult={goalResult}
                onChangeGoal={setGoal}
                platformInflationPct={platformInflationPct}
              />
            )}
          </div>
        </div>
      )}

      <MetricExplainModal
        explanation={activeExplainKey ? explanations[activeExplainKey] : null}
        onClose={() => setActiveExplainKey(null)}
      />

      <FundAlternativesModal
        rec={altsModalRec}
        bucketLabel={
          altsModalRec
            ? (plan.buckets.find((b) => b.key === altsModalRec.bucket)?.labelAr ?? String(altsModalRec.bucket))
            : ''
        }
        onClose={() => setAltsModalRec(null)}
      />
    </div>
  );
}
