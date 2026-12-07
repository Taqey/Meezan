'use client';

import React, { useEffect, useMemo, useState } from 'react';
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

const STEP_TITLES = [
  'الدخل والمصاريف الأساسية',
  'الأقساط والديون',
  'السيولة والطوارئ',
  'مستوى خبرتك في البورصة',
  'المخاطرة والأفق والشرعية',
];

export default function AssistantPage() {
  const { user } = useAuth();

  const [hydrating, setHydrating] = useState(true);
  const [hasCompleted, setHasCompleted] = useState(false);
  const [step, setStep] = useState(0);
  const [input, setInput] = useState<FinancialInput>(DEFAULT_INPUT);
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

  const completeWizard = async () => {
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
          <div className="w-full max-w-2xl rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6 sm:p-10 shadow-lg">
            {/* Step Progress */}
            <div className="flex items-center justify-between gap-4 mb-6">
              <span className="text-[13px] font-bold text-[var(--accent)]">
                الخطوة {step + 1} من {STEP_TITLES.length}
              </span>
              <div className="flex-1 h-2 rounded-full bg-[var(--surface-subtle)] overflow-hidden">
                <motion.div
                  className="h-full bg-[var(--accent)] rounded-full"
                  initial={false}
                  animate={{ width: `${((step + 1) / STEP_TITLES.length) * 100}%` }}
                  transition={{ duration: 0.3, ease: [0.2, 0.8, 0.2, 1] }}
                />
              </div>
            </div>

            <AnimatePresence mode="wait">
              <motion.div
                key={step}
                initial={{ opacity: 0, y: 12 }}
                animate={{ opacity: 1, y: 0 }}
                exit={{ opacity: 0, y: -10 }}
                transition={{ duration: 0.22 }}
              >
                <h1 className="text-2xl font-extrabold mb-2">{STEP_TITLES[step]}</h1>
                <p className="text-[14px] text-[var(--ink-secondary)] mb-6">
                  أجب بدقة لنبني لك خطتك المالية، وبعدها ستفتح لك كل أدوات القرار والمحفظة تلقائياً.
                </p>

                {step === 0 && (
                  <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
                    <FieldNum label="الدخل الشهري الصافي (ج.م)" val={input.monthlyIncome} onChange={(v) => setInput({ ...input, monthlyIncome: v })} />
                    <FieldNum label="المصاريف الأساسية الشهرية (ج.م)" val={input.monthlyEssentials} onChange={(v) => setInput({ ...input, monthlyEssentials: v })} />
                    <FieldNum label="المصاريف الترفيهية / المتغيرة (ج.م)" val={input.monthlyWants} onChange={(v) => setInput({ ...input, monthlyWants: v })} />
                    <FieldNum label="العمر (سنة)" val={input.age} onChange={(v) => setInput({ ...input, age: v })} />
                  </div>
                )}

                {step === 1 && (
                  <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
                    <FieldNum label="إجمالي الأقساط الشهرية الحالية (ج.م)" val={input.monthlyInstallments} onChange={(v) => setInput({ ...input, monthlyInstallments: v })} />
                    <FieldNum label="ديون عالية الفائدة قائمة (بطاقات/قروض)" val={input.highInterestDebt} onChange={(v) => setInput({ ...input, highInterestDebt: v })} />
                    <FieldNum label="نسبة الفائدة السنوية للدين (%)" val={input.debtAprPct} onChange={(v) => setInput({ ...input, debtAprPct: v })} />
                  </div>
                )}

                {step === 2 && (
                  <div className="flex flex-col gap-4">
                    <FieldNum label="السيولة النقدية المتاحة حالياً للطوارئ (ج.م)" val={input.cashSavings} onChange={(v) => setInput({ ...input, cashSavings: v })} />
                    <label className="flex items-center gap-3 p-4 rounded-2xl border border-[var(--border)] bg-[var(--bg)] cursor-pointer">
                      <input
                        type="checkbox"
                        checked={input.dependents}
                        onChange={(e) => setInput({ ...input, dependents: e.target.checked })}
                        className="w-4 h-4 accent-[var(--accent)]"
                      />
                      <span className="font-semibold text-[14px]">لدي أسرة أو التزامات إعالة (يرفع صندوق الطوارئ إلى 6 أشهر)</span>
                    </label>
                  </div>
                )}

                {step === 3 && (
                  <div className="grid grid-cols-1 gap-3">
                    <button
                      type="button"
                      onClick={() => setInput({ ...input, experienceMode: 'hands_off' })}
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
                      onClick={() => setInput({ ...input, experienceMode: 'self_directed' })}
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

                {step === 4 && (
                  <div className="flex flex-col gap-5">
                    <div>
                      <span className="block text-[13px] font-bold mb-2">تقبل المخاطر وتقلبات السوق</span>
                      <div className="grid grid-cols-3 gap-2">
                        {(
                          [
                            { id: 'low', label: 'منخفض' },
                            { id: 'medium', label: 'متوسط' },
                            { id: 'high', label: 'مرتفع' },
                          ] as const
                        ).map((r) => (
                          <button
                            key={r.id}
                            type="button"
                            onClick={() => setInput({ ...input, riskTolerance: r.id })}
                            className={`py-2.5 rounded-xl border font-bold text-[13.5px] cursor-pointer ${
                              input.riskTolerance === r.id
                                ? 'border-[var(--accent)] bg-[var(--accent)] text-[var(--accent-fg)]'
                                : 'border-[var(--border)] bg-[var(--bg)]'
                            }`}
                          >
                            {r.label}
                          </button>
                        ))}
                      </div>
                    </div>

                    <div>
                      <span className="block text-[13px] font-bold mb-2">الأفق الزمني للاستثمار</span>
                      <div className="grid grid-cols-3 gap-2">
                        {(
                          [
                            { id: 'short', label: 'أقل من سنتين' },
                            { id: 'medium', label: '3–5 سنوات' },
                            { id: 'long', label: 'أكثر من 5 سنوات' },
                          ] as const
                        ).map((h) => (
                          <button
                            key={h.id}
                            type="button"
                            onClick={() => setInput({ ...input, horizon: h.id })}
                            className={`py-2.5 rounded-xl border font-bold text-[13.5px] cursor-pointer ${
                              input.horizon === h.id
                                ? 'border-[var(--accent)] bg-[var(--accent)] text-[var(--accent-fg)]'
                                : 'border-[var(--border)] bg-[var(--bg)]'
                            }`}
                          >
                            {h.label}
                          </button>
                        ))}
                      </div>
                    </div>

                    <label className="flex items-center gap-3 p-4 rounded-2xl border border-[var(--border)] bg-[var(--bg)] cursor-pointer">
                      <input
                        type="checkbox"
                        checked={input.halalOnly}
                        onChange={(e) => setInput({ ...input, halalOnly: e.target.checked })}
                        className="w-4 h-4 accent-[var(--accent)]"
                      />
                      <span className="font-semibold text-[14px]">الالتزام بالصناديق والأدوات المتوافقة مع الشريعة فقط</span>
                    </label>
                  </div>
                )}
              </motion.div>
            </AnimatePresence>

            <div className="mt-8 pt-5 border-t border-[var(--border)] flex items-center justify-between">
              <button
                type="button"
                disabled={step === 0}
                onClick={() => setStep((s) => Math.max(0, s - 1))}
                className="inline-flex items-center gap-1.5 px-4 py-2.5 rounded-full border border-[var(--border-strong)] font-bold text-[13.5px] disabled:opacity-40 cursor-pointer"
              >
                <ArrowRight className="w-4 h-4" />
                <span>السابق</span>
              </button>

              {step < STEP_TITLES.length - 1 ? (
                <button
                  type="button"
                  onClick={() => setStep((s) => s + 1)}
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
                    <FieldNum label="القيمة الحالية (ج.م)" val={newAssetValue} onChange={setNewAssetValue} />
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
              <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6 flex flex-col gap-3.5">
                <h2 className="text-lg font-extrabold m-0">بيانات الشراء والتمويل</h2>
                <FieldNum label="سعر الكاش (ج.م)" val={fin.cashPrice} onChange={(v) => setFin({ ...fin, cashPrice: v })} />
                <FieldNum label="المقدم (ج.م)" val={fin.downPayment} onChange={(v) => setFin({ ...fin, downPayment: v })} />
                <FieldNum label="القسط الشهري (ج.م)" val={fin.monthlyInstallment} onChange={(v) => setFin({ ...fin, monthlyInstallment: v })} />
                <FieldNum label="عدد الشهور" val={fin.months} onChange={(v) => setFin({ ...fin, months: v })} />
                <FieldNum label="عائد الاستثمار البديل للكاش (% سنوياً)" val={fin.altReturn} onChange={(v) => setFin({ ...fin, altReturn: v })} />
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
              <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6 flex flex-col gap-3.5">
                <h2 className="text-lg font-extrabold m-0">مقارنة التمليك بالإيجار</h2>
                <FieldNum label="سعر الشقة (ج.م)" val={re.price} onChange={(v) => setRe({ ...re, price: v })} />
                <FieldNum label="المقدم (ج.م)" val={re.down} onChange={(v) => setRe({ ...re, down: v })} />
                <FieldNum label="قسط التمليك الشهري (ج.م)" val={re.mortgage} onChange={(v) => setRe({ ...re, mortgage: v })} />
                <FieldNum label="الإيجار الشهري المكافئ (ج.م)" val={re.rent} onChange={(v) => setRe({ ...re, rent: v })} />
                <FieldNum label="المدة (سنوات)" val={re.years} onChange={(v) => setRe({ ...re, years: v })} />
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
              <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6 flex flex-col gap-3.5">
                <div className="flex flex-wrap items-center justify-between gap-2">
                  <h2 className="text-lg font-extrabold m-0">اختبار القوة الشرائية</h2>
                  {platformInflationPct != null && (
                    <span className="num-ltr text-[11px] font-bold px-2.5 py-1 rounded-full bg-[var(--accent-soft)] text-[var(--accent)]">
                      التضخم المعتمد: {platformInflationPct}%
                    </span>
                  )}
                </div>
                <FieldNum label="المبلغ الحالي (ج.م)" val={inf.amount} onChange={(v) => setInf({ ...inf, amount: v })} />
                <FieldNum label="معدل التضخم السنوي (%)" val={inf.infPct} onChange={(v) => setInf({ ...inf, infPct: v })} />
                <FieldNum label="عدد السنوات" val={inf.years} onChange={(v) => setInf({ ...inf, years: v })} />
                <FieldNum label="العائد الاستثماري المستهدف (%)" val={inf.retPct} onChange={(v) => setInf({ ...inf, retPct: v })} />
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
              <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6 flex flex-col gap-3.5">
                <div className="flex flex-wrap items-center justify-between gap-2">
                  <h2 className="text-lg font-extrabold m-0">محاكي الأهداف المالية</h2>
                  {platformInflationPct != null && (
                    <span className="num-ltr text-[11px] font-bold px-2.5 py-1 rounded-full bg-[var(--accent-soft)] text-[var(--accent)]">
                      التضخم المعتمد: {platformInflationPct}%
                    </span>
                  )}
                </div>
                <FieldNum label="قيمة الهدف اليوم (ج.م)" val={goal.target} onChange={(v) => setGoal({ ...goal, target: v })} />
                <FieldNum label="المدة لتحقيق الهدف (سنوات)" val={goal.years} onChange={(v) => setGoal({ ...goal, years: v })} />
                <FieldNum label="التضخم السنوي المتوقع (%)" val={goal.infPct} onChange={(v) => setGoal({ ...goal, infPct: v })} />
                <FieldNum label="العائد المتوقع للمحفظة (%)" val={goal.retPct} onChange={(v) => setGoal({ ...goal, retPct: v })} />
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

function FieldNum({ label, val, onChange }: { label: string; val: number; onChange: (n: number) => void }) {
  return (
    <div>
      <label className="block text-[12.5px] font-bold text-[var(--ink-secondary)] mb-1">{label}</label>
      <input
        type="number"
        min={0}
        value={val}
        onChange={(e) => onChange(Number(e.target.value || 0))}
        className="num-ltr w-full px-3.5 py-2.5 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)] text-[var(--ink)] text-[14.5px] font-bold"
      />
    </div>
  );
}
