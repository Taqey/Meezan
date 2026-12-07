'use client';

import React, { useEffect, useMemo, useRef, useState } from 'react';
import Link from 'next/link';
import { AnimatePresence, motion } from 'framer-motion';
import {
  AlertTriangle,
  ArrowLeft,
  ArrowRight,
  Building2,
  Calculator,
  CheckCircle2,
  ChevronLeft,
  Flame,
  Plus,
  Printer,
  RefreshCw,
  RotateCcw,
  Target,
  Trash2,
  UserPlus,
} from 'lucide-react';
import { useAuth } from '@/context/AuthContext';
import { apiFetch } from '@/lib/api';
import { BrandMark } from '@/components/BrandMark';
import { StyledSelect } from '@/components/MarketControls';
import { SmartNumberPicker } from '@/components/SmartNumberPicker';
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

const STORAGE_KEY = 'meezan_v2_profile';

type DashTab = 'plan' | 'holdings' | 'financing' | 'realestate' | 'inflation' | 'goal';

interface RecommendedItem {
  bucket: string;
  fund: {
    id: number;
    slug: string;
    nameAr: string;
    assetManagerNameAr?: string;
    typeNameAr?: string;
    return1Y?: number | null;
    isIslamic?: boolean;
  };
}

interface PortfolioHolding {
  id: number;
  bucket: BucketKey | string;
  assetName: string;
  currentValueEgp: number;
}

const DEFAULT_INPUT: FinancialInput = {
  age: 29,
  monthlyIncome: 25000,
  monthlyEssentials: 11000,
  monthlyInstallments: 2500,
  monthlyWants: 4500,
  cashSavings: 35000,
  highInterestDebt: 0,
  debtAprPct: 0,
  dependents: false,
  riskTolerance: 'medium',
  horizon: 'medium',
  experienceMode: 'hands_off',
  halalOnly: true,
};

type QuestionId =
  | 'monthlyIncome'
  | 'monthlyEssentials'
  | 'monthlyWants'
  | 'age'
  | 'monthlyInstallments'
  | 'highInterestDebt'
  | 'debtAprPct'
  | 'cashSavings'
  | 'dependents'
  | 'experienceMode'
  | 'riskTolerance'
  | 'horizon'
  | 'halalOnly';

interface QuestionMeta {
  title: string;
  subtitle: string;
}

const QUESTION_META: Record<QuestionId, QuestionMeta> = {
  monthlyIncome: {
    title: 'كم دخلك الشهري الصافي تقريباً؟',
    subtitle: 'اختر القيمة الأقرب أو حرّك المؤشر — بدون كتابة.',
  },
  monthlyEssentials: {
    title: 'كم مصاريفك الأساسية شهرياً؟',
    subtitle: 'الإيجار، الأكل، الفواتير، المواصلات، والالتزامات الثابتة.',
  },
  monthlyWants: {
    title: 'كم تصرف تقريباً على الترفيه والمصاريف المتغيرة؟',
    subtitle: 'الخروجات، الاشتراكات، التسوق الشخصي، والمصاريف غير الضرورية.',
  },
  age: {
    title: 'كم عمرك؟',
    subtitle: 'يساعدنا العمر في ضبط درجة الأمان والأفق الاستثماري المناسب لك.',
  },
  monthlyInstallments: {
    title: 'هل عليك أقساط شهرية حالياً؟',
    subtitle: 'أقساط سلع، سيارة، أو تمويل شهري ملتزم بسداده.',
  },
  highInterestDebt: {
    title: 'هل عليك ديون بفائدة مرتفعة؟',
    subtitle: 'مثل بطاقات الائتمان أو القروض الاستهلاكية.',
  },
  debtAprPct: {
    title: 'كم نسبة الفائدة السنوية التقريبية على هذا الدين؟',
    subtitle: 'تساعدنا في تحديد هل سداد الدين أولى من الاستثمار الآن.',
  },
  cashSavings: {
    title: 'كم السيولة النقدية المتاحة معك حالياً للطوارئ؟',
    subtitle: 'كاش أو حساب جاري/توفير متاح للسحب الفوري.',
  },
  dependents: {
    title: 'هل تعول أسرة أو لديك التزامات إعالة؟',
    subtitle: 'إعالة أسرة ترفع صندوق الطوارئ الموصى به إلى 6 أشهر أمان.',
  },
  experienceMode: {
    title: 'ما مستوى خبرتك ووقتك للاستثمار؟',
    subtitle: 'نختار لك أسلوب التوصية الأنسب لوقتك.',
  },
  riskTolerance: {
    title: 'ما مدى تقبلك لتقلبات السوق والمخاطرة؟',
    subtitle: 'يحدد نسبة الأصول المتوازنة مقابل الأسهم والنمو في محفظتك.',
  },
  horizon: {
    title: 'ما أفقك الزمني للاستثمار؟',
    subtitle: 'المدة التي لا تحتاج فيها لاسترداد أموالك المستثمرة.',
  },
  halalOnly: {
    title: 'هل تفضل الأدوات المتوافقة مع الشريعة فقط؟',
    subtitle: 'آخر خطوة قبل بناء خطتك المالية الشخصية وفتح الأدوات.',
  },
};

export default function AssistantPage() {
  const { user } = useAuth();

  const [hydrating, setHydrating] = useState(true);
  const [hasCompleted, setHasCompleted] = useState(false);
  const [step, setStep] = useState(0);
  const [input, setInput] = useState<FinancialInput>(DEFAULT_INPUT);
  const autoAdvanceTimerRef = useRef<ReturnType<typeof setTimeout> | null>(null);
  const [dashTab, setDashTab] = useState<DashTab>('plan');

  const [recommendations, setRecommendations] = useState<RecommendedItem[]>([]);
  const [holdings, setHoldings] = useState<PortfolioHolding[]>([]);
  const [newAssetBucket, setNewAssetBucket] = useState<BucketKey>('core');
  const [newAssetName, setNewAssetName] = useState('');
  const [newAssetValue, setNewAssetValue] = useState(50000);

  // Calculator states
  const [fin, setFin] = useState({ cashPrice: 120000, downPayment: 20000, monthlyInstallment: 8500, months: 12, altReturn: 23 });
  const [re, setRe] = useState({ price: 3200000, down: 640000, mortgage: 32000, rent: 16000, years: 10, appPct: 18, invPct: 23 });
  const [inf, setInf] = useState({ amount: 100000, infPct: 13.9, years: 5, retPct: 26 });
  const [goal, setGoal] = useState({ target: 500000, years: 3, retPct: 24, infPct: 13.9 });
  const [platformInflationPct, setPlatformInflationPct] = useState<number | null>(null);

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

  // Hydrate saved profile from API (if authenticated) or localStorage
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

  const plan = useMemo(() => computeFinancialPlan(input), [input]);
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
  const infResult = useMemo(
    () => computeInflationImpact(inf.amount, inf.infPct, inf.years, inf.retPct),
    [inf]
  );
  const goalResult = useMemo(
    () => computeGoalPlan(goal.target, goal.years, goal.retPct, goal.infPct),
    [goal]
  );
  const rebalance = useMemo(
    () => computeRebalancePlan(plan.buckets, holdings, plan.monthlyInvestableEgp),
    [plan.buckets, holdings, plan.monthlyInvestableEgp]
  );

  // Fetch #1 Fund per bucket when plan is active and hands_off
  useEffect(() => {
    if (!hasCompleted || input.experienceMode !== 'hands_off') return;
    let active = true;
    (async () => {
      try {
        const res = await apiFetch<{ recommendations: RecommendedItem[] }>(
          '/api/public/assistant/recommend-funds',
          {
            method: 'POST',
            body: JSON.stringify({
              buckets: plan.buckets.map((b) => b.key),
              halalOnly: input.halalOnly,
            }),
          }
        );
        if (active && res?.recommendations) setRecommendations(res.recommendations);
      } catch {
        // Fallback if remote backend hasn't deployed /recommend-funds yet
        try {
          const fundsRes = await apiFetch<{ items: RecommendedItem['fund'][] }>(
            `/api/funds?page=1&pageSize=20&sortBy=return1Y&sortDir=desc${input.halalOnly ? '&isIslamic=true' : ''}`
          );
          if (!active || !fundsRes?.items) return;
          const used = new Set<number>();
          const mapped: RecommendedItem[] = [];
          for (const b of plan.buckets) {
            const match = fundsRes.items.find((f) => !used.has(f.id));
            if (match) {
              used.add(match.id);
              mapped.push({ bucket: b.key, fund: match });
            }
          }
          setRecommendations(mapped);
        } catch {
          // ignore
        }
      }
    })();
    return () => {
      active = false;
    };
  }, [hasCompleted, input.experienceMode, input.halalOnly, plan.buckets]);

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
    base.push('cashSavings', 'dependents', 'experienceMode', 'riskTolerance', 'horizon', 'halalOnly');
    return base;
  }, [input.highInterestDebt]);

  const safeStep = Math.min(step, activeQuestions.length - 1);
  const currentQuestionId = activeQuestions[safeStep];
  const currentMeta = QUESTION_META[currentQuestionId];

  const clearAutoAdvance = () => {
    if (autoAdvanceTimerRef.current) {
      clearTimeout(autoAdvanceTimerRef.current);
      autoAdvanceTimerRef.current = null;
    }
  };

  const goToNextQuestion = () => {
    clearAutoAdvance();
    setStep((s) => Math.min(activeQuestions.length - 1, s + 1));
  };

  const goToPrevQuestion = () => {
    clearAutoAdvance();
    setStep((s) => Math.max(0, s - 1));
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
        return {
          label: `${val.toLocaleString('en-US')} ج.م`,
          value: val,
          sublabel: r.label,
        };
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
    <div className="min-h-screen bg-[var(--bg)] flex flex-col">
      {/* Full-Screen Focused Top Bar */}
      <header className="no-print h-16 border-b border-[var(--border)] bg-[var(--surface)] px-4 sm:px-8 flex items-center justify-between">
        <div className="flex items-center gap-4">
          <Link href="/" className="no-underline">
            <BrandMark compact />
          </Link>
          <span className="hidden sm:inline-block text-[13px] font-bold text-[var(--ink-muted)]">
            المساعد الاقتصادي الشخصي
          </span>
        </div>

        <div className="flex items-center gap-2.5">
          {hasCompleted && (
            <>
              <button
                type="button"
                onClick={() => window.print()}
                className="inline-flex items-center gap-1.5 px-3.5 py-1.5 rounded-full border border-[var(--border-strong)] bg-[var(--bg)] text-[12.5px] font-bold cursor-pointer"
              >
                <Printer className="w-3.5 h-3.5" />
                <span className="hidden sm:inline">طباعة / PDF</span>
              </button>
              <button
                type="button"
                onClick={() => {
                  setHasCompleted(false);
                  setStep(0);
                }}
                className="inline-flex items-center gap-1.5 px-3.5 py-1.5 rounded-full border border-[var(--border-strong)] bg-[var(--bg)] text-[12.5px] font-bold text-[var(--accent)] cursor-pointer"
              >
                <RotateCcw className="w-3.5 h-3.5" />
                <span>تحديث وضعي المالي</span>
              </button>
            </>
          )}
          <Link
            href="/"
            className="inline-flex items-center gap-1 px-3.5 py-1.5 rounded-full bg-[var(--surface-subtle)] text-[12.5px] font-bold no-underline text-[var(--ink)]"
          >
            <span>الرئيسية</span>
          </Link>
        </div>
      </header>

      {/* ==================== FIRST-RUN FULL-SCREEN GATED WIZARD ==================== */}
      {!hasCompleted ? (
        <main className="flex-1 flex items-center justify-center p-4 sm:p-8">
          <div className="w-full max-w-2xl rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-5 sm:p-10 shadow-lg min-w-0">
            {/* Step Progress */}
            <div className="flex items-center justify-between gap-4 mb-6">
              <span className="text-[13px] font-bold text-[var(--accent)] shrink-0">
                السؤال {safeStep + 1} من {activeQuestions.length}
              </span>
              <div className="flex-1 h-2 rounded-full bg-[var(--surface-subtle)] overflow-hidden">
                <motion.div
                  className="h-full bg-[var(--accent)] rounded-full"
                  initial={false}
                  animate={{ width: `${((safeStep + 1) / activeQuestions.length) * 100}%` }}
                  transition={{ duration: 0.3, ease: [0.2, 0.8, 0.2, 1] }}
                />
              </div>
            </div>

            <AnimatePresence mode="wait">
              <motion.div
                key={currentQuestionId}
                initial={{ opacity: 0, y: 12 }}
                animate={{ opacity: 1, y: 0 }}
                exit={{ opacity: 0, y: -10 }}
                transition={{ duration: 0.2 }}
                className="min-w-0"
              >
                <h1 className="text-xl sm:text-2xl font-extrabold mb-2">{currentMeta.title}</h1>
                <p className="text-[14px] text-[var(--ink-secondary)] mb-6">{currentMeta.subtitle}</p>

                {currentQuestionId === 'monthlyIncome' && (
                  <SmartNumberPicker
                    variant="wizard"
                    value={input.monthlyIncome}
                    onChange={(v) => setInput({ ...input, monthlyIncome: v })}
                    min={3000}
                    max={150000}
                    step={1000}
                    unit="ج.م"
                    presets={[
                      { label: '8,000', value: 8000, sublabel: 'بداية المسار' },
                      { label: '15,000', value: 15000, sublabel: 'متوسط أول' },
                      { label: '25,000', value: 25000, sublabel: 'متوسط مريح' },
                      { label: '40,000', value: 40000, sublabel: 'دخل جيد' },
                      { label: '60,000', value: 60000, sublabel: 'دخل مرتفع' },
                      { label: '100,000', value: 100000, sublabel: 'فئة عليا' },
                    ]}
                  />
                )}

                {currentQuestionId === 'monthlyEssentials' && (
                  <SmartNumberPicker
                    variant="wizard"
                    value={input.monthlyEssentials}
                    onChange={(v) => setInput({ ...input, monthlyEssentials: v })}
                    min={0}
                    max={Math.max(input.monthlyIncome, 50000)}
                    step={500}
                    unit="ج.م"
                    presets={essentialPresets}
                  />
                )}

                {currentQuestionId === 'monthlyWants' && (
                  <SmartNumberPicker
                    variant="wizard"
                    value={input.monthlyWants}
                    onChange={(v) => setInput({ ...input, monthlyWants: v })}
                    min={0}
                    max={Math.max(Math.round(input.monthlyIncome * 0.6), 20000)}
                    step={500}
                    unit="ج.م"
                    presets={[
                      { label: 'لا شيء (0)', value: 0, sublabel: 'تقشف كامل' },
                      { label: '1,500', value: 1500, sublabel: 'محدود' },
                      { label: '3,000', value: 3000, sublabel: 'معتدل' },
                      { label: '5,000', value: 5000, sublabel: 'متوسط' },
                      { label: '8,000', value: 8000, sublabel: 'مرن' },
                      { label: '12,000', value: 12000, sublabel: 'مرتفع' },
                    ]}
                  />
                )}

                {currentQuestionId === 'age' && (
                  <SmartNumberPicker
                    variant="wizard"
                    value={input.age}
                    onChange={(v) => setInput({ ...input, age: v })}
                    min={18}
                    max={70}
                    step={1}
                    unit="سنة"
                    presets={[
                      { label: 'أقل من 25', value: 23, sublabel: 'شباب وبداية' },
                      { label: '25 – 34', value: 29, sublabel: 'نمو وتأسيس' },
                      { label: '35 – 44', value: 39, sublabel: 'استقرار ونمو' },
                      { label: '45 – 54', value: 49, sublabel: 'توازن وحفظ' },
                      { label: '55 فأكثر', value: 58, sublabel: 'أمان وتقاعد' },
                    ]}
                  />
                )}

                {currentQuestionId === 'monthlyInstallments' && (
                  <SmartNumberPicker
                    variant="wizard"
                    value={input.monthlyInstallments}
                    onChange={(v) => setInput({ ...input, monthlyInstallments: v })}
                    min={0}
                    max={Math.max(input.monthlyIncome, 50000)}
                    step={500}
                    unit="ج.م"
                    presets={[
                      { label: 'لا توجد (0)', value: 0, sublabel: 'بدون أقساط' },
                      { label: '2,000', value: 2000 },
                      { label: '5,000', value: 5000 },
                      { label: '10,000', value: 10000 },
                      { label: '15,000', value: 15000 },
                      { label: '25,000', value: 25000 },
                    ]}
                  />
                )}

                {currentQuestionId === 'highInterestDebt' && (
                  <SmartNumberPicker
                    variant="wizard"
                    value={input.highInterestDebt}
                    onChange={(v) => setInput({ ...input, highInterestDebt: v })}
                    min={0}
                    max={300000}
                    step={5000}
                    unit="ج.م"
                    presets={[
                      { label: 'لا توجد ديون (0)', value: 0, sublabel: 'وضع سليم' },
                      { label: '10,000', value: 10000 },
                      { label: '25,000', value: 25000 },
                      { label: '50,000', value: 50000 },
                      { label: '100,000', value: 100000 },
                      { label: '200,000', value: 200000 },
                    ]}
                  />
                )}

                {currentQuestionId === 'debtAprPct' && (
                  <SmartNumberPicker
                    variant="wizard"
                    value={input.debtAprPct}
                    onChange={(v) => setInput({ ...input, debtAprPct: v })}
                    min={5}
                    max={60}
                    step={1}
                    unit="%"
                    presets={[
                      { label: '18%', value: 18, sublabel: 'منخفضة نسبياً' },
                      { label: '24%', value: 24, sublabel: 'متوسطة' },
                      { label: '30%', value: 30, sublabel: 'مرتفعة' },
                      { label: '36%', value: 36, sublabel: 'فائدة بطاقة' },
                      { label: '42%', value: 42, sublabel: 'عالية جداً' },
                      { label: '48%', value: 48, sublabel: 'حرجة' },
                    ]}
                  />
                )}

                {currentQuestionId === 'cashSavings' && (
                  <SmartNumberPicker
                    variant="wizard"
                    value={input.cashSavings}
                    onChange={(v) => setInput({ ...input, cashSavings: v })}
                    min={0}
                    max={1000000}
                    step={5000}
                    unit="ج.م"
                    presets={[
                      { label: 'لا يوجد (0)', value: 0, sublabel: 'تحتاج بناء طوارئ' },
                      { label: '15,000', value: 15000 },
                      { label: '50,000', value: 50000 },
                      { label: '100,000', value: 100000 },
                      { label: '250,000', value: 250000 },
                      { label: '500,000', value: 500000 },
                    ]}
                  />
                )}

                {currentQuestionId === 'dependents' && (
                  <div className="grid grid-cols-1 gap-3">
                    <button
                      type="button"
                      onClick={() => {
                        setInput({ ...input, dependents: true });
                        advanceWithDelay();
                      }}
                      className={`text-start p-5 rounded-2xl border transition-colors cursor-pointer ${
                        input.dependents
                          ? 'border-[var(--accent)] bg-[var(--accent-soft)]'
                          : 'border-[var(--border)] bg-[var(--bg)]'
                      }`}
                    >
                      <strong className="block text-[16px] mb-1">نعم، أعول أسرة أو لدي التزامات إعالة</strong>
                      <span className="text-[13.5px] text-[var(--ink-secondary)]">
                        سيضبط ميزان صندوق الطوارئ تلقائياً ليغطي 6 أشهر من المصاريف الأساسية.
                      </span>
                    </button>
                    <button
                      type="button"
                      onClick={() => {
                        setInput({ ...input, dependents: false });
                        advanceWithDelay();
                      }}
                      className={`text-start p-5 rounded-2xl border transition-colors cursor-pointer ${
                        !input.dependents
                          ? 'border-[var(--accent)] bg-[var(--accent-soft)]'
                          : 'border-[var(--border)] bg-[var(--bg)]'
                      }`}
                    >
                      <strong className="block text-[16px] mb-1">لا، مسؤول عن نفسي فقط</strong>
                      <span className="text-[13.5px] text-[var(--ink-secondary)]">
                        يكفي صندوق طوارئ يغطي 3 أشهر قبل التوسع في الاستثمار.
                      </span>
                    </button>
                  </div>
                )}

                {currentQuestionId === 'experienceMode' && (
                  <div className="grid grid-cols-1 gap-3">
                    <button
                      type="button"
                      onClick={() => {
                        setInput({ ...input, experienceMode: 'hands_off' });
                        advanceWithDelay();
                      }}
                      className={`text-start p-5 rounded-2xl border transition-colors cursor-pointer ${
                        input.experienceMode === 'hands_off'
                          ? 'border-[var(--accent)] bg-[var(--accent-soft)]'
                          : 'border-[var(--border)] bg-[var(--bg)]'
                      }`}
                    >
                      <strong className="block text-[16px] mb-1">غير متفرغ / مبتدئ في البورصة</strong>
                      <span className="text-[13.5px] text-[var(--ink-secondary)]">
                        أريد من ميزان ترشيح أفضل صندوق استثماري جاهز لكل فئة بدون متابعة يومية للأسهم.
                      </span>
                    </button>
                    <button
                      type="button"
                      onClick={() => {
                        setInput({ ...input, experienceMode: 'self_directed' });
                        advanceWithDelay();
                      }}
                      className={`text-start p-5 rounded-2xl border transition-colors cursor-pointer ${
                        input.experienceMode === 'self_directed'
                          ? 'border-[var(--accent)] bg-[var(--accent-soft)]'
                          : 'border-[var(--border)] bg-[var(--bg)]'
                      }`}
                    >
                      <strong className="block text-[16px] mb-1">مستثمر متمرس / أدير محفظتي بنفسي</strong>
                      <span className="text-[13.5px] text-[var(--ink-secondary)]">
                        أعطني الفئات والأوزان النسبية فقط وسأختار أدواتي بنفسي (بدون ترشيح أسهم فردية).
                      </span>
                    </button>
                  </div>
                )}

                {currentQuestionId === 'riskTolerance' && (
                  <div className="grid grid-cols-1 gap-3">
                    {(
                      [
                        {
                          id: 'low',
                          label: 'منخفض — الأولوية لحفظ رأس المال',
                          desc: 'تفضّل استقرار العائد وتجنب التذبذب الكبير حتى لو كان العائد أهدأ.',
                        },
                        {
                          id: 'medium',
                          label: 'متوسط — توازن بين الأمان والنمو',
                          desc: 'تتقبل تذبذباً محدوداً مقابل عائد يتفوق على التضخم على المدى المتوسط.',
                        },
                        {
                          id: 'high',
                          label: 'مرتفع — السعي لأعلى نمو ممكن',
                          desc: 'تتقبل تقلبات السوق والأسهم لفترات من أجل تعظيم العائد على المدى الطويل.',
                        },
                      ] as const
                    ).map((r) => (
                      <button
                        key={r.id}
                        type="button"
                        onClick={() => {
                          setInput({ ...input, riskTolerance: r.id });
                          advanceWithDelay();
                        }}
                        className={`text-start p-4 sm:p-5 rounded-2xl border transition-colors cursor-pointer ${
                          input.riskTolerance === r.id
                            ? 'border-[var(--accent)] bg-[var(--accent-soft)]'
                            : 'border-[var(--border)] bg-[var(--bg)]'
                        }`}
                      >
                        <strong className="block text-[15.5px] mb-1">{r.label}</strong>
                        <span className="text-[13px] text-[var(--ink-secondary)]">{r.desc}</span>
                      </button>
                    ))}
                  </div>
                )}

                {currentQuestionId === 'horizon' && (
                  <div className="grid grid-cols-1 gap-3">
                    {(
                      [
                        {
                          id: 'short',
                          label: 'أقل من سنتين',
                          desc: 'السيولة قريبة الاستخدام — نركّز على الصناديق النقدية وحفظ القيمة.',
                        },
                        {
                          id: 'medium',
                          label: '3 – 5 سنوات',
                          desc: 'أفق متوازن يجمع بين الصناديق النقدية والأسهم والذهب.',
                        },
                        {
                          id: 'long',
                          label: 'أكثر من 5 سنوات',
                          desc: 'أفق طويل يسمح بوزن أكبر للأسهم والنمو الحقيقي فوق التضخم.',
                        },
                      ] as const
                    ).map((h) => (
                      <button
                        key={h.id}
                        type="button"
                        onClick={() => {
                          setInput({ ...input, horizon: h.id });
                          advanceWithDelay();
                        }}
                        className={`text-start p-4 sm:p-5 rounded-2xl border transition-colors cursor-pointer ${
                          input.horizon === h.id
                            ? 'border-[var(--accent)] bg-[var(--accent-soft)]'
                            : 'border-[var(--border)] bg-[var(--bg)]'
                        }`}
                      >
                        <strong className="block text-[15.5px] mb-1">{h.label}</strong>
                        <span className="text-[13px] text-[var(--ink-secondary)]">{h.desc}</span>
                      </button>
                    ))}
                  </div>
                )}

                {currentQuestionId === 'halalOnly' && (
                  <div className="grid grid-cols-1 gap-3">
                    <button
                      type="button"
                      onClick={() => setInput({ ...input, halalOnly: true })}
                      className={`text-start p-5 rounded-2xl border transition-colors cursor-pointer ${
                        input.halalOnly
                          ? 'border-[var(--accent)] bg-[var(--accent-soft)]'
                          : 'border-[var(--border)] bg-[var(--bg)]'
                      }`}
                    >
                      <strong className="block text-[16px] mb-1">نعم، متوافق مع الشريعة فقط</strong>
                      <span className="text-[13.5px] text-[var(--ink-secondary)]">
                        يعرض ميزان الصناديق الإسلامية والأدوات المجازة شرعياً فقط.
                      </span>
                    </button>
                    <button
                      type="button"
                      onClick={() => setInput({ ...input, halalOnly: false })}
                      className={`text-start p-5 rounded-2xl border transition-colors cursor-pointer ${
                        !input.halalOnly
                          ? 'border-[var(--accent)] bg-[var(--accent-soft)]'
                          : 'border-[var(--border)] bg-[var(--bg)]'
                      }`}
                    >
                      <strong className="block text-[16px] mb-1">الكل (شرعي وتقليدي)</strong>
                      <span className="text-[13.5px] text-[var(--ink-secondary)]">
                        يعرض كافة الصناديق والأدوات المتاحة في السوق المصري بدون استبعاد.
                      </span>
                    </button>
                  </div>
                )}
              </motion.div>
            </AnimatePresence>

            <div className="mt-8 pt-5 border-t border-[var(--border)] flex items-center justify-between gap-3">
              <button
                type="button"
                disabled={safeStep === 0}
                onClick={goToPrevQuestion}
                className="inline-flex items-center gap-1.5 px-4 py-2.5 rounded-full border border-[var(--border-strong)] font-bold text-[13.5px] disabled:opacity-40 cursor-pointer"
              >
                <ArrowRight className="w-4 h-4" />
                <span>السابق</span>
              </button>

              {safeStep < activeQuestions.length - 1 ? (
                <button
                  type="button"
                  onClick={goToNextQuestion}
                  className="inline-flex items-center gap-1.5 px-6 py-2.5 rounded-full bg-[var(--accent)] text-[var(--accent-fg)] font-bold text-[14px] cursor-pointer"
                >
                  <span>التالي</span>
                  <ArrowLeft className="w-4 h-4" />
                </button>
              ) : (
                <button
                  type="button"
                  onClick={completeWizard}
                  className="inline-flex items-center gap-2 px-6 py-2.5 rounded-full bg-[var(--accent)] text-[var(--accent-fg)] font-bold text-[14px] cursor-pointer"
                >
                  <CheckCircle2 className="w-4 h-4" />
                  <span>اعرض خطتي وافتح الأدوات</span>
                </button>
              )}
            </div>
          </div>
        </main>
      ) : (
        /* ==================== UNLOCKED PERSONAL ECONOMIC DASHBOARD ==================== */
        <main className="flex-1 max-w-[1240px] w-full mx-auto px-4 sm:px-6 py-8">
          {/* Guest Registration Prompt */}
          {!user && (
            <div className="no-print mb-6 rounded-2xl border border-[var(--accent)] bg-[var(--accent-soft)] p-5 flex flex-wrap items-center justify-between gap-4">
              <div>
                <strong className="block text-[15px] text-[var(--ink)] mb-0.5">
                  تحب تسجّل حسابك عشان نحفظ خطتك المالية؟
                </strong>
                <p className="text-[13.5px] text-[var(--ink-secondary)] m-0">
                  بالتسجيل تقدر تضيف استثماراتك الحالية وميزان يقولك تعيد توزيعها إزاي أو توجه فلوسك الجديدة فين من أي جهاز.
                </p>
              </div>
              <div className="flex items-center gap-2">
                <Link
                  href="/register"
                  className="inline-flex items-center gap-1.5 px-4 py-2 rounded-full bg-[var(--accent)] text-[var(--accent-fg)] text-[13px] font-bold no-underline"
                >
                  <UserPlus className="w-4 h-4" />
                  <span>سجّل واحفظ خطتك</span>
                </Link>
                <Link
                  href="/login"
                  className="px-4 py-2 rounded-full bg-[var(--surface)] border border-[var(--border-strong)] text-[13px] font-bold no-underline"
                >
                  لدي حساب
                </Link>
              </div>
            </div>
          )}

          {/* Dashboard Tabs */}
          <div className="no-print flex flex-wrap gap-1.5 p-1.5 rounded-2xl bg-[var(--surface)] border border-[var(--border)] mb-6">
            {(
              [
                { id: 'plan', label: 'خطتك وخط الأرقام', icon: CheckCircle2 },
                { id: 'holdings', label: 'محفظتي وإعادة التوازن', icon: RefreshCw },
                { id: 'financing', label: 'كاش vs تقسيط vs مرابحة', icon: Calculator },
                { id: 'realestate', label: 'شراء شقة vs إيجار', icon: Building2 },
                { id: 'inflation', label: 'حاسبة الغلا والتضخم', icon: Flame },
                { id: 'goal', label: 'محاكي الأهداف المالية', icon: Target },
              ] as const
            ).map((t) => {
              const Icon = t.icon;
              const active = dashTab === t.id;
              return (
                <button
                  key={t.id}
                  type="button"
                  onClick={() => setDashTab(t.id)}
                  className={`relative inline-flex items-center gap-1.5 px-3.5 py-2 rounded-xl text-[13px] font-bold cursor-pointer transition-colors ${
                    active ? 'text-[var(--accent-fg)]' : 'text-[var(--ink-secondary)] hover:text-[var(--ink)]'
                  }`}
                >
                  {active && (
                    <motion.span
                      layoutId="dash-tab-bg"
                      transition={{ type: 'spring', stiffness: 380, damping: 32 }}
                      className="absolute inset-0 rounded-xl bg-[var(--accent)]"
                    />
                  )}
                  <Icon className="w-4 h-4 relative z-10" />
                  <span className="relative z-10">{t.label}</span>
                </button>
              );
            })}
          </div>

          {/* TAB 1: PLAN & NUMBER-LINE */}
          {dashTab === 'plan' && (
            <div className="flex flex-col gap-6">
              {/* Top Executive Number-Line */}
              <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6 shadow-sm">
                <div className="flex flex-wrap items-center justify-between gap-4 mb-5">
                  <div>
                    <span className="text-[12.5px] font-bold text-[var(--accent)]">شخصيتك المالية: {plan.investorTypeAr}</span>
                    <h2 className="text-2xl font-extrabold m-0 mt-1">
                      المبلغ الشهري المتاح للاستثمار:{' '}
                      <span className="num-ltr text-[var(--accent)]">{plan.monthlyInvestableEgp.toLocaleString('en-US')} EGP</span>
                    </h2>
                  </div>

                  <div className="flex flex-wrap gap-3 text-[13px]">
                    <div className="px-3.5 py-2 rounded-xl bg-[var(--surface-subtle)]">
                      <span className="text-[var(--ink-muted)] block text-[11.5px]">نسبة الأقساط للدخل (DTI)</span>
                      <strong className="num-ltr text-[15px]">{plan.dtiPct}%</strong>
                    </div>
                    <div className="px-3.5 py-2 rounded-xl bg-[var(--surface-subtle)]">
                      <span className="text-[var(--ink-muted)] block text-[11.5px]">فجوة صندوق الطوارئ</span>
                      <strong className="num-ltr text-[15px]">{plan.emergencyGapEgp.toLocaleString('en-US')} EGP</strong>
                    </div>
                  </div>
                </div>

                {plan.debtAlert && (
                  <div className="mb-5 p-3.5 rounded-xl bg-[var(--bad-soft)] text-[var(--bad)] text-[13.5px] font-bold flex items-center gap-2">
                    <AlertTriangle className="w-4 h-4 flex-shrink-0" />
                    <span>تنبيه: لديك دين عالي الفائدة ({input.debtAprPct}%) — الأولوية لتصفية هذا الدين قبل التوسع في المخاطرة.</span>
                  </div>
                )}

                {/* Visual Number-Line */}
                <div className="flex h-4 rounded-full overflow-hidden gap-0.5 bg-[var(--surface-subtle)] mb-3">
                  {plan.buckets.map((b) => (
                    <div key={b.key} style={{ flexGrow: b.pct, backgroundColor: b.color }} title={`${b.labelAr}: ${b.pct}%`} />
                  ))}
                </div>

                <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-3 mt-4">
                  {plan.buckets.map((b) => (
                    <div key={b.key} className="p-4 rounded-2xl bg-[var(--bg)] border border-[var(--border)]">
                      <div className="flex items-center justify-between mb-1">
                        <span className="inline-flex items-center gap-1.5 text-[13px] font-bold">
                          <i className="w-2.5 h-2.5 rounded-full inline-block" style={{ backgroundColor: b.color }} />
                          {b.labelAr}
                        </span>
                        <span className="num-ltr text-[12px] font-extrabold text-[var(--ink-muted)]">{b.pct}%</span>
                      </div>
                      <strong className="num-ltr text-[20px] font-extrabold text-[var(--ink)]">
                        {b.amountEgp.toLocaleString('en-US')} EGP
                      </strong>
                    </div>
                  ))}
                </div>
              </div>

              {/* Recommendations (Hands-off Funds vs Self-Directed Categories Only) */}
              {input.experienceMode === 'hands_off' ? (
                <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6">
                  <h3 className="text-lg font-extrabold mb-4">أفضل الصناديق المرشحة لكل فئة في خطتك</h3>
                  <div className="grid grid-cols-1 md:grid-cols-2 gap-3.5">
                    {recommendations.map((rec) => {
                      const bInfo = plan.buckets.find((x) => x.key === rec.bucket);
                      return (
                        <Link
                          key={rec.bucket}
                          href={`/markets/funds/${rec.fund.slug}`}
                          className="p-4 rounded-2xl border border-[var(--border)] bg-[var(--bg)] no-underline text-inherit flex items-center justify-between gap-3 hover:border-[var(--accent)]"
                        >
                          <div>
                            <span className="text-[11.5px] font-bold text-[var(--accent)]">{bInfo?.labelAr}</span>
                            <strong className="block text-[15px] mt-0.5">{rec.fund.nameAr}</strong>
                            <small className="text-[12px] text-[var(--ink-muted)]">
                              {rec.fund.assetManagerNameAr} · {bInfo?.amountEgp.toLocaleString('en-US')} EGP/شهر
                            </small>
                          </div>
                          <div className="text-end flex-shrink-0">
                            {rec.fund.return1Y != null && (
                              <strong className="num-ltr block text-[15px] text-[var(--good)]">+{rec.fund.return1Y.toFixed(1)}%</strong>
                            )}
                            <span className="inline-flex items-center gap-0.5 text-[12px] text-[var(--ink-muted)]">
                              التفاصيل <ChevronLeft className="w-3.5 h-3.5" />
                            </span>
                          </div>
                        </Link>
                      );
                    })}
                  </div>
                </div>
              ) : (
                <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6">
                  <h3 className="text-lg font-extrabold mb-2">وضع المستثمر المحترف — الفئات والأوزان فقط</h3>
                  <p className="text-[14px] text-[var(--ink-secondary)] m-0">
                    بناءً على اختيارك لإدارة استثماراتك بنفسك، يعرض لك ميزان نسب الأوعية والمبالغ الشهرية بدون ترشيح أسهم فردية. يمكنك استكشاف الأسهم والصناديق من{' '}
                    <Link href="/markets" className="font-bold text-[var(--accent)]">بوابة الأسواق</Link>.
                  </p>
                </div>
              )}
            </div>
          )}

          {/* TAB 2: HOLDINGS & REBALANCE */}
          {dashTab === 'holdings' && (
            <div className="grid grid-cols-1 lg:grid-cols-12 gap-6">
              <div className="lg:col-span-5 rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6">
                <h2 className="text-lg font-extrabold mb-3">إضافة استثمار حالي</h2>
                {!user ? (
                  <p className="text-[14px] text-[var(--ink-secondary)]">
                    سجّل الدخول أولاً لحفظ استثماراتك الحالية ومتابعة إعادة التوازن تلقائياً من أي جهاز.{' '}
                    <Link href="/register" className="font-bold text-[var(--accent)]">إنشاء حساب</Link>
                  </p>
                ) : (
                  <form onSubmit={addHolding} className="flex flex-col gap-3">
                    <div>
                      <label className="block text-[12.5px] font-bold mb-1">الفئة</label>
                      <StyledSelect
                        ariaLabel="اختيار الفئة"
                        value={newAssetBucket}
                        onChange={setNewAssetBucket}
                        options={[
                          { value: 'core', label: 'صناديق أسهم رئيسية' },
                          { value: 'fi', label: 'صناديق نقدية وعائد ثابت / شهادات' },
                          { value: 'gold', label: 'ذهب وتحوط تضخم' },
                          { value: 'sat', label: 'نمو وقطاعات مختارة' },
                        ]}
                      />
                    </div>
                    <div>
                      <label className="block text-[12.5px] font-bold mb-1">اسم الأصل</label>
                      <input
                        required
                        value={newAssetName}
                        onChange={(e) => setNewAssetName(e.target.value)}
                        placeholder="مثال: صندوق بلتون وفرة أو شهادة ادخار"
                        className="w-full px-3 py-2.5 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)] text-[14px]"
                      />
                    </div>
                    <SmartNumberPicker
                      label="القيمة الحالية"
                      value={newAssetValue}
                      onChange={setNewAssetValue}
                      min={0}
                      max={1000000}
                      step={5000}
                      unit="ج.م"
                      presets={[
                        { label: '10k', value: 10000 },
                        { label: '25k', value: 25000 },
                        { label: '50k', value: 50000 },
                        { label: '100k', value: 100000 },
                        { label: '250k', value: 250000 },
                      ]}
                    />
                    <button
                      type="submit"
                      className="mt-1 py-2.5 rounded-full bg-[var(--accent)] text-[var(--accent-fg)] font-bold text-[14px] inline-flex items-center justify-center gap-1.5 cursor-pointer"
                    >
                      <Plus className="w-4 h-4" />
                      <span>إضافة للمحفظة</span>
                    </button>
                  </form>
                )}

                {holdings.length > 0 && (
                  <div className="mt-6 pt-5 border-t border-[var(--border)] flex flex-col gap-2">
                    {holdings.map((h) => (
                      <div key={h.id} className="flex items-center justify-between p-3 rounded-xl bg-[var(--bg)] border border-[var(--border)]">
                        <div>
                          <strong className="block text-[13.5px]">{h.assetName}</strong>
                          <span className="num-ltr text-[12.5px] text-[var(--accent)] font-bold">
                            {h.currentValueEgp.toLocaleString('en-US')} EGP
                          </span>
                        </div>
                        <button type="button" onClick={() => deleteHolding(h.id)} className="text-[var(--bad)] p-1.5 cursor-pointer" aria-label="حذف">
                          <Trash2 className="w-4 h-4" />
                        </button>
                      </div>
                    ))}
                  </div>
                )}
              </div>

              <div className="lg:col-span-7 rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6">
                <h2 className="text-lg font-extrabold mb-2">تحليل إعادة التوازن الذكي</h2>
                {rebalance.hasDriftAlert && (
                  <div className="mb-4 p-3.5 rounded-xl bg-[var(--warn-soft)] text-[var(--warn)] text-[13px] font-bold flex items-center gap-2">
                    <AlertTriangle className="w-4 h-4 flex-shrink-0" />
                    <span>تنبيه انحراف (±10%): محفظتك الحالية منحرفة عن خطة ميزان المستهدفة.</span>
                  </div>
                )}
                <div className="flex flex-col gap-3">
                  {rebalance.rows.map((r) => (
                    <div key={r.bucket} className="p-4 rounded-2xl bg-[var(--bg)] border border-[var(--border)]">
                      <div className="flex flex-wrap justify-between items-center gap-2 mb-1.5">
                        <strong className="text-[14.5px]">{r.labelAr}</strong>
                        <span className="num-ltr text-[12.5px] font-bold">
                          فعلي {r.actualPct}% ← مستهدف {r.targetPct}%
                        </span>
                      </div>
                      <div className="flex flex-wrap justify-between text-[13px] text-[var(--ink-secondary)]">
                        <span>
                          الإضافة الجديدة المقترحة بدون بيع:{' '}
                          <strong className="num-ltr text-[var(--accent)]">{r.suggestedNewContributionEgp.toLocaleString('en-US')} EGP</strong>
                        </span>
                        <span className="num-ltr">
                          {r.deltaEgp >= 0 ? `عجز ${r.deltaEgp.toLocaleString('en-US')}` : `فائض ${Math.abs(r.deltaEgp).toLocaleString('en-US')}`} EGP
                        </span>
                      </div>
                    </div>
                  ))}
                </div>
              </div>
            </div>
          )}

          {/* TAB 3: FINANCING */}
          {dashTab === 'financing' && (
            <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
              <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6 flex flex-col gap-3.5 min-w-0">
                <h2 className="text-lg font-extrabold m-0">بيانات الشراء والتمويل</h2>
                <SmartNumberPicker
                  label="سعر الكاش"
                  value={fin.cashPrice}
                  onChange={(v) => setFin({ ...fin, cashPrice: v })}
                  min={10000}
                  max={1000000}
                  step={5000}
                  unit="ج.م"
                  presets={[
                    { label: '50k', value: 50000 },
                    { label: '120k', value: 120000 },
                    { label: '250k', value: 250000 },
                    { label: '500k', value: 500000 },
                  ]}
                />
                <SmartNumberPicker
                  label="المقدم"
                  value={fin.downPayment}
                  onChange={(v) => setFin({ ...fin, downPayment: v })}
                  min={0}
                  max={Math.max(fin.cashPrice, 500000)}
                  step={2500}
                  unit="ج.م"
                  presets={[
                    { label: '0', value: 0 },
                    { label: '20k', value: 20000 },
                    { label: '50k', value: 50000 },
                    { label: '100k', value: 100000 },
                  ]}
                />
                <SmartNumberPicker
                  label="القسط الشهري"
                  value={fin.monthlyInstallment}
                  onChange={(v) => setFin({ ...fin, monthlyInstallment: v })}
                  min={500}
                  max={60000}
                  step={500}
                  unit="ج.م"
                  presets={[
                    { label: '3,000', value: 3000 },
                    { label: '5,000', value: 5000 },
                    { label: '8,500', value: 8500 },
                    { label: '15,000', value: 15000 },
                  ]}
                />
                <SmartNumberPicker
                  label="عدد الشهور"
                  value={fin.months}
                  onChange={(v) => setFin({ ...fin, months: v })}
                  min={3}
                  max={60}
                  step={3}
                  unit="شهر"
                  presets={[
                    { label: '6', value: 6 },
                    { label: '12', value: 12 },
                    { label: '24', value: 24 },
                    { label: '36', value: 36 },
                    { label: '48', value: 48 },
                  ]}
                />
                <SmartNumberPicker
                  label="عائد الاستثمار البديل للكاش"
                  value={fin.altReturn}
                  onChange={(v) => setFin({ ...fin, altReturn: v })}
                  min={5}
                  max={45}
                  step={1}
                  unit="%"
                  presets={[
                    { label: '18%', value: 18 },
                    { label: '21%', value: 21 },
                    { label: '23%', value: 23 },
                    { label: '27%', value: 27 },
                  ]}
                />
              </div>
              <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6 flex flex-col justify-between gap-4">
                <div>
                  <span className="text-[12.5px] font-bold text-[var(--accent)]">الخلاصة المالية</span>
                  <h3 className="text-xl font-extrabold mt-1 mb-2">{finResult.recommendationAr}</h3>
                  <div className={`p-3 rounded-xl text-[13px] font-bold ${finResult.dtiSafe ? 'bg-[var(--good-soft)] text-[var(--good)]' : 'bg-[var(--bad-soft)] text-[var(--bad)]'}`}>
                    نسبة الأقساط بعد القسط الجديد: <span className="num-ltr">{finResult.newDtiPct}%</span> ({finResult.dtiSafe ? 'في النطاق الآمن ≤ 35%' : 'يتجاوز حد الأمان 35%'})
                  </div>
                </div>
                <div className="grid grid-cols-2 gap-3">
                  <div className="p-4 rounded-2xl bg-[var(--bg)] border border-[var(--border)]">
                    <small className="block text-[12px] text-[var(--ink-muted)]">إجمالي مدفوع التقسيط</small>
                    <strong className="num-ltr text-[18px]">{finResult.totalInstallmentPaid.toLocaleString('en-US')} EGP</strong>
                  </div>
                  <div className="p-4 rounded-2xl bg-[var(--bg)] border border-[var(--border)]">
                    <small className="block text-[12px] text-[var(--ink-muted)]">صافي ميزة الفرصة البديلة</small>
                    <strong className="num-ltr text-[18px] text-[var(--accent)]">{finResult.netOpportunityAdvantage.toLocaleString('en-US')} EGP</strong>
                  </div>
                </div>
              </div>
            </div>
          )}

          {/* TAB 4: REAL ESTATE */}
          {dashTab === 'realestate' && (
            <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
              <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6 flex flex-col gap-3.5 min-w-0">
                <h2 className="text-lg font-extrabold m-0">مقارنة التمليك بالإيجار</h2>
                <SmartNumberPicker
                  label="سعر الشقة"
                  value={re.price}
                  onChange={(v) => setRe({ ...re, price: v })}
                  min={500000}
                  max={15000000}
                  step={100000}
                  unit="ج.م"
                  presets={[
                    { label: '1.5M', value: 1500000 },
                    { label: '3.2M', value: 3200000 },
                    { label: '5M', value: 5000000 },
                    { label: '8M', value: 8000000 },
                  ]}
                />
                <SmartNumberPicker
                  label="المقدم"
                  value={re.down}
                  onChange={(v) => setRe({ ...re, down: v })}
                  min={100000}
                  max={Math.max(re.price, 3000000)}
                  step={50000}
                  unit="ج.م"
                  presets={[
                    { label: '300k', value: 300000 },
                    { label: '640k', value: 640000 },
                    { label: '1M', value: 1000000 },
                    { label: '2M', value: 2000000 },
                  ]}
                />
                <SmartNumberPicker
                  label="قسط التمليك الشهري"
                  value={re.mortgage}
                  onChange={(v) => setRe({ ...re, mortgage: v })}
                  min={5000}
                  max={150000}
                  step={1000}
                  unit="ج.م"
                  presets={[
                    { label: '15k', value: 15000 },
                    { label: '32k', value: 32000 },
                    { label: '50k', value: 50000 },
                    { label: '80k', value: 80000 },
                  ]}
                />
                <SmartNumberPicker
                  label="الإيجار الشهري المكافئ"
                  value={re.rent}
                  onChange={(v) => setRe({ ...re, rent: v })}
                  min={3000}
                  max={80000}
                  step={1000}
                  unit="ج.م"
                  presets={[
                    { label: '8k', value: 8000 },
                    { label: '16k', value: 16000 },
                    { label: '25k', value: 25000 },
                    { label: '40k', value: 40000 },
                  ]}
                />
                <SmartNumberPicker
                  label="المدة"
                  value={re.years}
                  onChange={(v) => setRe({ ...re, years: v })}
                  min={3}
                  max={20}
                  step={1}
                  unit="سنة"
                  presets={[
                    { label: '5', value: 5 },
                    { label: '8', value: 8 },
                    { label: '10', value: 10 },
                    { label: '15', value: 15 },
                  ]}
                />
              </div>
              <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6 flex flex-col justify-center gap-4">
                <h3 className="text-2xl font-extrabold m-0">
                  {reResult.winner === 'buy' ? 'الشراء والتمليك أنسب على هذه المدة' : 'الإيجار + استثمار الفارق أعلى عائداً'}
                </h3>
                <div className="grid grid-cols-2 gap-3">
                  <div className="p-4 rounded-2xl bg-[var(--bg)] border border-[var(--border)]">
                    <small className="block text-[12px] text-[var(--ink-muted)]">قيمة العقار التقديرية</small>
                    <strong className="num-ltr text-[18px]">{reResult.buyEquityEgp.toLocaleString('en-US')} EGP</strong>
                  </div>
                  <div className="p-4 rounded-2xl bg-[var(--bg)] border border-[var(--border)]">
                    <small className="block text-[12px] text-[var(--ink-muted)]">محفظة المستأجر المستثمرة</small>
                    <strong className="num-ltr text-[18px] text-[var(--accent)]">{reResult.rentPortfolioEgp.toLocaleString('en-US')} EGP</strong>
                  </div>
                </div>
              </div>
            </div>
          )}

          {/* TAB 5: INFLATION */}
          {dashTab === 'inflation' && (
            <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
              <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6 flex flex-col gap-3.5 min-w-0">
                <div className="flex flex-wrap items-center justify-between gap-2">
                  <h2 className="text-lg font-extrabold m-0">اختبار القوة الشرائية</h2>
                  {platformInflationPct != null && (
                    <span className="num-ltr text-[11px] font-bold px-2.5 py-1 rounded-full bg-[var(--accent-soft)] text-[var(--accent)]">
                      التضخم المعتمد: {platformInflationPct}%
                    </span>
                  )}
                </div>
                <SmartNumberPicker
                  label="المبلغ الحالي"
                  value={inf.amount}
                  onChange={(v) => setInf({ ...inf, amount: v })}
                  min={10000}
                  max={2000000}
                  step={10000}
                  unit="ج.م"
                  presets={[
                    { label: '50k', value: 50000 },
                    { label: '100k', value: 100000 },
                    { label: '250k', value: 250000 },
                    { label: '500k', value: 500000 },
                    { label: '1M', value: 1000000 },
                  ]}
                />
                <SmartNumberPicker
                  label="معدل التضخم السنوي"
                  value={inf.infPct}
                  onChange={(v) => setInf({ ...inf, infPct: v })}
                  min={5}
                  max={40}
                  step={0.5}
                  unit="%"
                  presets={[
                    { label: `${platformInflationPct ?? 13.9}% (المعتمد)`, value: platformInflationPct ?? 13.9 },
                    { label: '15%', value: 15 },
                    { label: '20%', value: 20 },
                    { label: '25%', value: 25 },
                  ]}
                />
                <SmartNumberPicker
                  label="عدد السنوات"
                  value={inf.years}
                  onChange={(v) => setInf({ ...inf, years: v })}
                  min={1}
                  max={20}
                  step={1}
                  unit="سنة"
                  presets={[
                    { label: '1', value: 1 },
                    { label: '3', value: 3 },
                    { label: '5', value: 5 },
                    { label: '10', value: 10 },
                  ]}
                />
                <SmartNumberPicker
                  label="العائد الاستثماري المستهدف"
                  value={inf.retPct}
                  onChange={(v) => setInf({ ...inf, retPct: v })}
                  min={5}
                  max={45}
                  step={1}
                  unit="%"
                  presets={[
                    { label: '20%', value: 20 },
                    { label: '26%', value: 26 },
                    { label: '30%', value: 30 },
                    { label: '35%', value: 35 },
                  ]}
                />
              </div>
              <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6 flex flex-col justify-center gap-4">
                <div className="p-4 rounded-2xl bg-[var(--bad-soft)]">
                  <small className="block text-[12px] text-[var(--bad)] font-bold">القوة الشرائية للكاش الراكد</small>
                  <strong className="num-ltr text-2xl text-[var(--bad)]">{infResult.idlePurchasingPower.toLocaleString('en-US')} EGP</strong>
                </div>
                <div className="p-4 rounded-2xl bg-[var(--good-soft)]">
                  <small className="block text-[12px] text-[var(--good)] font-bold">القيمة الحقيقية بعد الاستثمار</small>
                  <strong className="num-ltr text-2xl text-[var(--good)]">{infResult.investedReal.toLocaleString('en-US')} EGP</strong>
                </div>
              </div>
            </div>
          )}

          {/* TAB 6: GOAL PLANNER */}
          {dashTab === 'goal' && (
            <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
              <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6 flex flex-col gap-3.5 min-w-0">
                <div className="flex flex-wrap items-center justify-between gap-2">
                  <h2 className="text-lg font-extrabold m-0">محاكي الأهداف المالية</h2>
                  {platformInflationPct != null && (
                    <span className="num-ltr text-[11px] font-bold px-2.5 py-1 rounded-full bg-[var(--accent-soft)] text-[var(--accent)]">
                      التضخم المعتمد: {platformInflationPct}%
                    </span>
                  )}
                </div>
                <SmartNumberPicker
                  label="قيمة الهدف اليوم"
                  value={goal.target}
                  onChange={(v) => setGoal({ ...goal, target: v })}
                  min={50000}
                  max={5000000}
                  step={25000}
                  unit="ج.م"
                  presets={[
                    { label: '150k', value: 150000 },
                    { label: '300k', value: 300000 },
                    { label: '500k', value: 500000 },
                    { label: '1M', value: 1000000 },
                    { label: '2M', value: 2000000 },
                  ]}
                />
                <SmartNumberPicker
                  label="المدة لتحقيق الهدف"
                  value={goal.years}
                  onChange={(v) => setGoal({ ...goal, years: v })}
                  min={1}
                  max={15}
                  step={1}
                  unit="سنة"
                  presets={[
                    { label: '1', value: 1 },
                    { label: '3', value: 3 },
                    { label: '5', value: 5 },
                    { label: '7', value: 7 },
                    { label: '10', value: 10 },
                  ]}
                />
                <SmartNumberPicker
                  label="التضخم السنوي المتوقع"
                  value={goal.infPct}
                  onChange={(v) => setGoal({ ...goal, infPct: v })}
                  min={5}
                  max={40}
                  step={0.5}
                  unit="%"
                  presets={[
                    { label: `${platformInflationPct ?? 13.9}% (المعتمد)`, value: platformInflationPct ?? 13.9 },
                    { label: '15%', value: 15 },
                    { label: '20%', value: 20 },
                    { label: '25%', value: 25 },
                  ]}
                />
                <SmartNumberPicker
                  label="العائد المتوقع للمحفظة"
                  value={goal.retPct}
                  onChange={(v) => setGoal({ ...goal, retPct: v })}
                  min={5}
                  max={45}
                  step={1}
                  unit="%"
                  presets={[
                    { label: '20%', value: 20 },
                    { label: '24%', value: 24 },
                    { label: '28%', value: 28 },
                    { label: '32%', value: 32 },
                  ]}
                />
              </div>
              <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6 flex flex-col justify-center gap-4">
                <div>
                  <span className="text-[12.5px] font-bold text-[var(--ink-muted)]">الهدف المعدّل بالتضخم بعد {goal.years} سنوات</span>
                  <div className="num-ltr text-2xl font-extrabold">{goalResult.inflationAdjustedTarget.toLocaleString('en-US')} EGP</div>
                </div>
                <div className="p-5 rounded-2xl bg-[var(--accent-soft)] border border-[var(--accent)]">
                  <span className="block text-[13px] font-bold text-[var(--accent)]">الاستثمار الشهري المطلوب للوصول لهدفك</span>
                  <strong className="num-ltr text-3xl font-extrabold text-[var(--ink)]">
                    {goalResult.requiredMonthly.toLocaleString('en-US')} EGP / شهر
                  </strong>
                </div>
              </div>
            </div>
          )}
        </main>
      )}
    </div>
  );
}
