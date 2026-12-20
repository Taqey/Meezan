import { useCallback, useEffect, useMemo, useRef, useState } from 'react';
import { apiFetch, unwrapPaginationItems, type PaginatedOrList } from '@/lib/api';
import type { FinancialInput } from '@/lib/finance-engine';
import type { PortfolioHolding } from '@/components/assistant/types';
import {
  DEFAULT_INPUT,
  STORAGE_KEY,
  type QuestionId,
} from '@/components/assistant/wizard-questions';

export function useAssistantProfile(user: unknown) {

  const [hydrating, setHydrating] = useState(true);
  const [hasCompleted, setHasCompleted] = useState(false);
  const [showStoryTour, setShowStoryTour] = useState(false);
  const [step, setStep] = useState(0);
  const [input, setInput] = useState<FinancialInput>(DEFAULT_INPUT);
  const autoAdvanceTimerRef = useRef<ReturnType<typeof setTimeout> | null>(null);

  const [holdings, setHoldings] = useState<PortfolioHolding[]>([]);

  useEffect(() => {
    let active = true;
    (async () => {
      try {
        if (user) {
          const [prof, holds] = await Promise.all([
            apiFetch<{ hasProfile: boolean; profileJson: string }>('/api/me/profile', { auth: true }).catch(() => null),
            apiFetch<PaginatedOrList<PortfolioHolding>>('/api/me/holdings', { auth: true }).catch(() => []),
          ]);
          if (!active) return;
          if (prof?.hasProfile && prof.profileJson && prof.profileJson !== '{}') {
            setInput({ ...DEFAULT_INPUT, ...JSON.parse(prof.profileJson) });
            setHasCompleted(true);
          }
          setHoldings(unwrapPaginationItems<PortfolioHolding>(holds));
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

  useEffect(() => {
    return () => {
      if (autoAdvanceTimerRef.current) clearTimeout(autoAdvanceTimerRef.current);
    };
  }, []);

  const persistProfile = useCallback(
    async (nextInput: FinancialInput) => {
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
    },
    [user]
  );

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

  const clearAutoAdvance = useCallback(() => {
    if (autoAdvanceTimerRef.current) {
      clearTimeout(autoAdvanceTimerRef.current);
      autoAdvanceTimerRef.current = null;
    }
  }, []);

  const advanceWithDelay = useCallback(() => {
    clearAutoAdvance();
    autoAdvanceTimerRef.current = setTimeout(() => {
      setStep((s) => Math.min(activeQuestions.length - 1, s + 1));
    }, 180);
  }, [clearAutoAdvance, activeQuestions.length]);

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

  return {
    hydrating,
    hasCompleted,
    setHasCompleted,
    showStoryTour,
    setShowStoryTour,
    step,
    setStep,
    input,
    setInput,
    holdings,
    setHoldings,
    persistProfile,
    activeQuestions,
    safeStep,
    clearAutoAdvance,
    advanceWithDelay,
    essentialPresets,
  };
}
