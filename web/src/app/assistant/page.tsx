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
  Menu,
  Plus,
  Printer,
  RefreshCw,
  RotateCcw,
  Target,
  Trash2,
  UserPlus,
  X,
} from 'lucide-react';
import { useAuth } from '@/context/AuthContext';
import { apiFetch } from '@/lib/api';
import { BrandMark } from '@/components/BrandMark';
import { StyledSelect } from '@/components/MarketControls';
import { SmartNumberPicker } from '@/components/SmartNumberPicker';
import { StepCalculatorFlow } from '@/components/StepCalculatorFlow';
import { resolveFundLogo, resolveFundShortName } from '@/lib/fund-display';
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

interface FundSummary {
  id: number;
  slug: string;
  nameAr: string;
  displayName?: string | null;
  assetManagerName?: string;
  assetManagerNameEn?: string;
  assetManagerNameAr?: string;
  typeNameAr?: string;
  currentPrice?: number | null;
  return1Y?: number | null;
  return3Y?: number | null;
  totalScore?: number | null;
  managementFee?: number | null;
  minimumInvestment?: string;
  isIslamic?: boolean;
  logoUrl?: string | null;
  localLogoPath?: string | null;
}

interface AlternativeFundItem {
  rank: number;
  fund: FundSummary;
  ytdReturnPct?: number | null;
  oneYearReturnPct?: number | null;
  longTermLabelAr?: string | null;
  longTermReturnPct?: number | null;
  isNewFund?: boolean;
  fairScore?: number | null;
  shariahReviewNote?: string | null;
}

interface RecommendedItem {
  bucket: BucketKey | string;
  fund: FundSummary;
  alternative?: FundSummary | null;
  alternatives?: AlternativeFundItem[];
  ytdReturnPct?: number | null;
  longTermLabelAr?: string | null;
  longTermReturnPct?: number | null;
  isNewFund?: boolean;
  fairScore?: number | null;
  altYtdReturnPct?: number | null;
  reasonAr?: string | null;
  shariahReviewNote?: string | null;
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
  horizon: '3_to_5',
  experienceMode: 'hands_off',
  halalOnly: true,
  behavioralScores: [5, 5, 5, 5, 5, 5, 5],
  liquidityRisk: 'maybe',
  goldPreference: 'somewhat',
  incomeStability: 'medium',
  soleEarner: false,
  simplifiedBalancedMode: false,
};

type BehavioralKey = 'q1' | 'q2' | 'q3' | 'q4' | 'q5' | 'q6' | 'q7';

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
  | 'incomeStability'
  | 'experienceMode'
  | BehavioralKey
  | 'liquidityRisk'
  | 'horizon'
  | 'goldPreference'
  | 'halalOnly';

interface QuestionMeta {
  title: string;
  subtitle: string;
}

const BEHAVIORAL_QUESTIONS: Record<
  BehavioralKey,
  {
    index: number;
    title: string;
    subtitle: string;
    options: ReadonlyArray<{ score: 0 | 5 | 10; label: string; desc: string }>;
  }
> = {
  q1: {
    index: 0,
    title: 'لو استثمرت 100 ألف جنيه وبعد شهرين السوق نزل وبقوا 82 ألف، هتعمل إيه؟',
    subtitle: 'يقيس هذا الموقف رد فعلك الفعلي وقت التراجعات الحادة.',
    options: [
      { score: 0, label: 'أبيع فوراً لتجنب خسارة أكبر', desc: 'الأمان النفسي عندي أهم من انتظار تعافي السوق.' },
      { score: 5, label: 'أنتظر حتى يعود المبلغ لرأس مالي بدون إضافة', desc: 'أتحمل الهبوط المؤقت لكن دون ضخ أموال إضافية.' },
      { score: 10, label: 'أتركه أو أزيد الشراء لأن الأسعار أرخص', desc: 'أرى التراجع فرصة استثمارية على المدى الطويل.' },
    ],
  },
  q2: {
    index: 1,
    title: 'أي مسار عائد تفضله لمبلغ لا تحتاجه خلال السنوات القادمة؟',
    subtitle: 'يحدد مدى استعدادك لمبادلة الاستقرار بعائد أعلى محتمل.',
    options: [
      { score: 0, label: 'عائد ثابت ~20% بدون أي تذبذب', desc: 'استقرار تام دون مفاجآت هبوطية.' },
      { score: 5, label: 'عائد متوقع 28% مع احتمال نزول مؤقت 10%', desc: 'توازن منطقي بين النمو والأمان.' },
      { score: 10, label: 'عائد +40% طويل الأجل حتى لو نزل 25% في النص', desc: 'أستهدف أعلى نمو مركب رغم التذبذب.' },
    ],
  },
  q3: {
    index: 2,
    title: 'ما مدى خبرتك العملية مع أدوات الادخار والاستثمار؟',
    subtitle: 'الخبرة العملية تجعلك أكثر هدوءاً عند تقلبات الأسعار.',
    options: [
      { score: 0, label: 'أول مرة — تعاملت مع البنك والشهادات فقط', desc: 'أفضل التدرج الهادئ وبداية آمنة.' },
      { score: 5, label: 'جربت الذهب أو صناديق استثمارية بسيطة', desc: 'لدي فكرة عن تحرك الأسعار صعوداً وهبوطاً.' },
      { score: 10, label: 'متمرس في البورصة أو الصناديق وتقلباتها', desc: 'معتاد على متابعة الأسواق وتقلبات الأسهم.' },
    ],
  },
  q4: {
    index: 3,
    title: 'كيف تتابع استثماراتك عادةً؟',
    subtitle: 'المتابعة اللحظية للأسعار تزيد التوتر وتؤثر على القرار.',
    options: [
      { score: 0, label: 'أتابع يومياً وأتوتر عند أي رقم أحمر', desc: 'التذبذب اليومي يسبب لي قلقاً كبيراً.' },
      { score: 5, label: 'أتابع أسبوعياً أو شهرياً بهدوء', desc: 'أراجع الأداء بشكل دوري دون انفعال.' },
      { score: 10, label: 'استثمار تلقائي طويل الأجل دون متابعة يومية', desc: 'أركز على الهدف النهائي بعد سنوات.' },
    ],
  },
  q5: {
    index: 4,
    title: 'لو تراجعت محفظتك 15% خلال عام واحد، ما قرارك الأقرب؟',
    subtitle: 'يعكس قدرتك على الالتزام بالخطة في سنوات الهبوط.',
    options: [
      { score: 0, label: 'أحوّلها لودائع أو نقدي لحماية الباقي', desc: 'لا أحتمل استمرار الخسارة الدفترية.' },
      { score: 5, label: 'أحتفظ بالمحفظة كما هي وألتزم بالخطة', desc: 'أنتظر تحسن الدورة الاقتصادية.' },
      { score: 10, label: 'ألتزم بالشراء الشهري المعتاد بسعر أقل', desc: 'الشراء المنتظم وقت الهبوط يخفض متوسط التكلفة.' },
    ],
  },
  q6: {
    index: 5,
    title: 'ما أولويتك الأساسية عند استثمار فائضك الشهري؟',
    subtitle: 'نحدد بها التوازن بين حفظ أصل المبلغ والتفوق على التضخم.',
    options: [
      { score: 0, label: 'حماية رأس المال أولاً ولو بعائد أهدأ', desc: 'عدم خسارة أصل المبلغ هو الأولوية القصوى.' },
      { score: 5, label: 'مواجهة التضخم مع حماية متوازنة', desc: 'مزيج بين العائد الثابت والأصول الحقيقية.' },
      { score: 10, label: 'تعظيم القوة الشرائية ونمو الثروة فوق التضخم', desc: 'أبحث عن عائد حقيقي قوي على المدى الطويل.' },
    ],
  },
  q7: {
    index: 6,
    title: 'إذا احتاجت خطتك لنسبة أعلى في الأسهم للوصول لهدفك، ما رأيك؟',
    subtitle: 'التوافق النفسي مع الخطة شرط الاستمرار فيها.',
    options: [
      { score: 0, label: 'لا أرتاح — أفضل أن تظل الغالبية في النقدي', desc: 'أفضل هدوء العائد الثابت والدخل المنتظم.' },
      { score: 5, label: 'مناسب بشرط وجود حصة أمان واضحة بجوارها', desc: 'نعم بنسب متوازنة وموزعة.' },
      { score: 10, label: 'موافق تماماً طالما الأفق الزمني مناسب', desc: 'أرحب بنسبة نمو أكبر لتحقيق الهدف.' },
    ],
  },
};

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
    subtitle: 'يساعدنا العمر في تطبيق القواعد العالمية (100/110/120 − السن) وضبط الأمان.',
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
    subtitle: 'نقارنها بعائد الأذون المرجعي لنحدد أولوية السداد مقابل الاستثمار.',
  },
  cashSavings: {
    title: 'كم السيولة النقدية المتاحة معك حالياً للطوارئ؟',
    subtitle: 'كاش أو حساب جاري/توفير متاح للسحب الفوري.',
  },
  dependents: {
    title: 'هل تعول أسرة أو لديك التزامات إعالة؟',
    subtitle: 'إعالة أسرة ترفع صندوق الطوارئ الموصى به إلى 6 أشهر أمان.',
  },
  incomeStability: {
    title: 'ما مدى استقرار دخلك الشهري؟',
    subtitle: 'الدخل المتغير يحتاج صندوق طوارئ أكبر وسقف مخاطرة أكثر تحفظاً.',
  },
  experienceMode: {
    title: 'ما مستوى وقتك لمتابعة الاستثمار؟',
    subtitle: 'نختار لك أسلوب التوصية الأنسب لوقتك.',
  },
  q1: { title: BEHAVIORAL_QUESTIONS.q1.title, subtitle: BEHAVIORAL_QUESTIONS.q1.subtitle },
  q2: { title: BEHAVIORAL_QUESTIONS.q2.title, subtitle: BEHAVIORAL_QUESTIONS.q2.subtitle },
  q3: { title: BEHAVIORAL_QUESTIONS.q3.title, subtitle: BEHAVIORAL_QUESTIONS.q3.subtitle },
  q4: { title: BEHAVIORAL_QUESTIONS.q4.title, subtitle: BEHAVIORAL_QUESTIONS.q4.subtitle },
  q5: { title: BEHAVIORAL_QUESTIONS.q5.title, subtitle: BEHAVIORAL_QUESTIONS.q5.subtitle },
  q6: { title: BEHAVIORAL_QUESTIONS.q6.title, subtitle: BEHAVIORAL_QUESTIONS.q6.subtitle },
  q7: { title: BEHAVIORAL_QUESTIONS.q7.title, subtitle: BEHAVIORAL_QUESTIONS.q7.subtitle },
  liquidityRisk: {
    title: 'هل وارد تحتاج تسحب من هذه الفلوس فجأة خلال السنة القادمة؟',
    subtitle: 'الاحتياج المفاجئ للسيولة يفرض سقف أمان يحميك من البيع وقت الهبوط.',
  },
  horizon: {
    title: 'ما أفقك الزمني للاستثمار؟',
    subtitle: 'المدة التي لا تحتاج فيها لاسترداد أموالك المستثمرة.',
  },
  goldPreference: {
    title: 'ما موقفك من إضافة حصة ذهب للتحوط ضد التضخم؟',
    subtitle: 'يوصي مجلس الذهب العالمي بحصة 5% إلى 10% لتوازن المحفظة.',
  },
  halalOnly: {
    title: 'هل تفضل الأدوات المتوافقة مع الشريعة فقط؟',
    subtitle: 'آخر خطوة قبل بناء خطتك المالية الشخصية وفتح لوحة المساعد.',
  },
};

function FundLogoBox({
  src,
  title,
  sizeClass = 'w-11 h-11 rounded-xl p-1',
  textClass = 'text-[12px]',
}: {
  src: string | null;
  title: string;
  sizeClass?: string;
  textClass?: string;
}) {
  const [failed, setFailed] = useState(false);

  useEffect(() => {
    setFailed(false);
  }, [src]);

  return (
    <div
      className={`${sizeClass} bg-white border border-[var(--border)] shrink-0 grid place-items-center overflow-hidden`}
    >
      {src && !failed ? (
        <img
          src={src}
          alt={title}
          onError={() => setFailed(true)}
          className="w-full h-full object-contain"
        />
      ) : (
        <span className={`${textClass} font-extrabold text-[#0b1320]`}>
          {title.slice(0, 2)}
        </span>
      )}
    </div>
  );
}

export default function AssistantPage() {
  const { user } = useAuth();

  const [hydrating, setHydrating] = useState(true);
  const [hasCompleted, setHasCompleted] = useState(false);
  const [step, setStep] = useState(0);
  const [input, setInput] = useState<FinancialInput>(DEFAULT_INPUT);
  const autoAdvanceTimerRef = useRef<ReturnType<typeof setTimeout> | null>(null);
  const [dashTab, setDashTab] = useState<DashTab>('plan');
  const [mobileNavOpen, setMobileNavOpen] = useState(false);

  const [recommendations, setRecommendations] = useState<RecommendedItem[]>([]);
  const [altsModalRec, setAltsModalRec] = useState<RecommendedItem | null>(null);
  const [recsLoading, setRecsLoading] = useState(false);

  useEffect(() => {
    if (!altsModalRec) return;
    const onKeyDown = (e: KeyboardEvent) => {
      if (e.key === 'Escape') setAltsModalRec(null);
    };
    window.addEventListener('keydown', onKeyDown);
    return () => window.removeEventListener('keydown', onKeyDown);
  }, [altsModalRec]);
  const [recsError, setRecsError] = useState(false);
  const [recsRetryNonce, setRecsRetryNonce] = useState(0);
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

  const plan = useMemo(
    () =>
      computeFinancialPlan({
        ...input,
        inflationRatePct: platformInflationPct ?? 13.9,
      }),
    [input, platformInflationPct]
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

  const bucketKeysParam = useMemo(
    () => plan.buckets.map((b) => b.key).join(','),
    [plan.buckets]
  );

  // Fetch #1 + Top 5 alternative funds per bucket whenever plan is active
  useEffect(() => {
    if (!hasCompleted || !bucketKeysParam) return;
    let active = true;
    const requestedBuckets = bucketKeysParam.split(',').filter(Boolean);
    setRecsLoading(true);
    setRecsError(false);

    (async () => {
      try {
        const res = await apiFetch<{ recommendations: RecommendedItem[] }>(
          '/api/public/assistant/recommend-funds',
          {
            method: 'POST',
            body: JSON.stringify({
              buckets: requestedBuckets,
              halalOnly: input.halalOnly,
            }),
          }
        );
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
      {/* Focused Top Bar during Wizard */}
      {!hasCompleted && (
        <header className="no-print h-16 border-b border-[var(--border)] bg-[var(--surface)] px-4 sm:px-8 flex items-center justify-between">
          <div className="flex items-center gap-4">
            <Link href="/" className="no-underline">
              <BrandMark compact />
            </Link>
            <span className="hidden sm:inline-block text-[13px] font-bold text-[var(--ink-muted)]">
              المساعد الاقتصادي الشخصي
            </span>
          </div>

          <Link
            href="/"
            className="inline-flex items-center gap-1 px-3.5 py-1.5 rounded-full bg-[var(--surface-subtle)] text-[12.5px] font-bold no-underline text-[var(--ink)]"
          >
            <span>الرئيسية</span>
            <ChevronLeft className="w-3.5 h-3.5" />
          </Link>
        </header>
      )}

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

                {currentQuestionId === 'incomeStability' && (
                  <div className="grid grid-cols-1 gap-3">
                    {(
                      [
                        { id: 'stable', label: 'ثابت ومستقر (راتب أو عقد منتظم)', desc: 'يكفي صندوق طوارئ 3 أشهر أمان (أو 6 مع الإعالة).' },
                        { id: 'medium', label: 'مستقر نسبياً مع عمولات أو حوافز', desc: 'صندوق طوارئ 4–6 أشهر أمان.' },
                        { id: 'unstable', label: 'متغير / عمل حر (مشاريع أو تجارة)', desc: 'نرفع صندوق الطوارئ إلى 9 أشهر ونضع سقف أمان للمخاطرة.' },
                      ] as const
                    ).map((st) => (
                      <button
                        key={st.id}
                        type="button"
                        onClick={() => {
                          setInput({ ...input, incomeStability: st.id });
                          advanceWithDelay();
                        }}
                        className={`text-start p-4 sm:p-5 rounded-2xl border transition-colors cursor-pointer ${
                          (input.incomeStability ?? 'medium') === st.id
                            ? 'border-[var(--accent)] bg-[var(--accent-soft)]'
                            : 'border-[var(--border)] bg-[var(--bg)]'
                        }`}
                      >
                        <strong className="block text-[15.5px] mb-1">{st.label}</strong>
                        <span className="text-[13px] text-[var(--ink-secondary)]">{st.desc}</span>
                      </button>
                    ))}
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

                {(currentQuestionId === 'q1' ||
                  currentQuestionId === 'q2' ||
                  currentQuestionId === 'q3' ||
                  currentQuestionId === 'q4' ||
                  currentQuestionId === 'q5' ||
                  currentQuestionId === 'q6' ||
                  currentQuestionId === 'q7') && (
                  <div className="grid grid-cols-1 gap-3">
                    {BEHAVIORAL_QUESTIONS[currentQuestionId].options.map((opt) => {
                      const bIdx = BEHAVIORAL_QUESTIONS[currentQuestionId].index;
                      const currentScores = input.behavioralScores ?? [5, 5, 5, 5, 5, 5, 5];
                      const selected = currentScores[bIdx] === opt.score;
                      return (
                        <button
                          key={opt.score}
                          type="button"
                          onClick={() => {
                            const nextScores = [...currentScores] as [
                              number,
                              number,
                              number,
                              number,
                              number,
                              number,
                              number
                            ];
                            nextScores[bIdx] = opt.score;
                            setInput({ ...input, behavioralScores: nextScores });
                            advanceWithDelay();
                          }}
                          className={`text-start p-4 sm:p-5 rounded-2xl border transition-colors cursor-pointer ${
                            selected
                              ? 'border-[var(--accent)] bg-[var(--accent-soft)]'
                              : 'border-[var(--border)] bg-[var(--bg)]'
                          }`}
                        >
                          <strong className="block text-[15.5px] mb-1">{opt.label}</strong>
                          <span className="text-[13px] text-[var(--ink-secondary)]">{opt.desc}</span>
                        </button>
                      );
                    })}
                  </div>
                )}

                {currentQuestionId === 'liquidityRisk' && (
                  <div className="grid grid-cols-1 gap-3">
                    {(
                      [
                        { id: 'yes', label: 'نعم، وارد جداً أحتاج أسحبها قريباً', desc: 'سنركّز على السيولة وحفظ رأس المال ونلغي مخاطر الأسهم.' },
                        { id: 'maybe', label: 'محتمل بنسبة بسيطة', desc: 'نحافظ على توازن السيولة مع تجنب الاندفاع.' },
                        { id: 'no', label: 'لا، لدي صندوق طوارئ منفصل تماماً', desc: 'يسمح لك باستثمار طويل الأمد بدون ضغط سحب.' },
                      ] as const
                    ).map((lq) => (
                      <button
                        key={lq.id}
                        type="button"
                        onClick={() => {
                          setInput({ ...input, liquidityRisk: lq.id });
                          advanceWithDelay();
                        }}
                        className={`text-start p-4 sm:p-5 rounded-2xl border transition-colors cursor-pointer ${
                          (input.liquidityRisk ?? 'maybe') === lq.id
                            ? 'border-[var(--accent)] bg-[var(--accent-soft)]'
                            : 'border-[var(--border)] bg-[var(--bg)]'
                        }`}
                      >
                        <strong className="block text-[15.5px] mb-1">{lq.label}</strong>
                        <span className="text-[13px] text-[var(--ink-secondary)]">{lq.desc}</span>
                      </button>
                    ))}
                  </div>
                )}

                {currentQuestionId === 'horizon' && (
                  <div className="grid grid-cols-1 gap-2.5">
                    {(
                      [
                        { id: 'under_2', label: 'أقل من سنتين', desc: 'أولوية قصوى للسيولة وحفظ رأس المال (بدون أسهم).' },
                        { id: '2_to_3', label: '2 – 3 سنوات', desc: 'توازن حذر بين الدخل الثابت وحفظ رأس المال.' },
                        { id: '3_to_5', label: '3 – 5 سنوات', desc: 'أفق متوازن يجمع بين الدخل الثابت والأسهم والذهب.' },
                        { id: '6_to_10', label: '6 – 10 سنوات', desc: 'أفق طويل يسمح بنمو الأسهم وتقليص أثر التقلبات.' },
                        { id: 'over_10', label: 'أكثر من 10 سنوات', desc: 'أفق تراكم ثروة طويل الأجل لتعظيم العائد الحقيقي.' },
                      ] as const
                    ).map((h) => (
                      <button
                        key={h.id}
                        type="button"
                        onClick={() => {
                          setInput({ ...input, horizon: h.id });
                          advanceWithDelay();
                        }}
                        className={`text-start p-4 rounded-2xl border transition-colors cursor-pointer ${
                          input.horizon === h.id
                            ? 'border-[var(--accent)] bg-[var(--accent-soft)]'
                            : 'border-[var(--border)] bg-[var(--bg)]'
                        }`}
                      >
                        <strong className="block text-[15px] mb-0.5">{h.label}</strong>
                        <span className="text-[12.5px] text-[var(--ink-secondary)]">{h.desc}</span>
                      </button>
                    ))}
                  </div>
                )}

                {currentQuestionId === 'goldPreference' && (
                  <div className="grid grid-cols-1 gap-3">
                    {(
                      [
                        { id: 'very', label: 'نعم، أفضل وجود حصة ذهب للتحوط', desc: 'نخصص 5% إلى 10% حسب شخصيتك الاستثمارية.' },
                        { id: 'somewhat', label: 'لا مانع بنسبة متوازنة (توصية ميزان)', desc: 'حصة تحوط ضد التضخم بدون إضعاف النمو المركب.' },
                        { id: 'not', label: 'لا أريد ذهباً في الخطة حالياً', desc: 'تُوزّع حصته على الصناديق النقدية والأسهم.' },
                      ] as const
                    ).map((g) => (
                      <button
                        key={g.id}
                        type="button"
                        onClick={() => {
                          setInput({ ...input, goldPreference: g.id });
                          advanceWithDelay();
                        }}
                        className={`text-start p-4 sm:p-5 rounded-2xl border transition-colors cursor-pointer ${
                          (input.goldPreference ?? 'somewhat') === g.id
                            ? 'border-[var(--accent)] bg-[var(--accent-soft)]'
                            : 'border-[var(--border)] bg-[var(--bg)]'
                        }`}
                      >
                        <strong className="block text-[15.5px] mb-1">{g.label}</strong>
                        <span className="text-[13px] text-[var(--ink-secondary)]">{g.desc}</span>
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
        /* ==================== UNLOCKED DASHBOARD LAYOUT WITH RTL ASIDE SIDEBAR ==================== */
        <div className="flex-1 flex flex-col md:flex-row min-w-0">
          {/* Compact Mobile Header (< 768px) */}
          <div className="no-print md:hidden h-14 bg-[#0b1320] text-[#e2e8f0] px-4 flex items-center justify-between border-b border-white/10 sticky top-0 z-30">
            <Link href="/" className="no-underline inline-flex items-center">
              <BrandMark compact />
            </Link>
            <button
              type="button"
              onClick={() => setMobileNavOpen(true)}
              className="inline-flex items-center gap-1.5 px-3 py-1.5 rounded-xl bg-white/10 text-white text-[12.5px] font-bold cursor-pointer"
            >
              <Menu className="w-4 h-4" />
              <span>القائمة</span>
            </button>
          </div>

          {/* Mobile Slide-Over Drawer (< 768px) */}
          {mobileNavOpen && (
            <div className="no-print fixed inset-0 z-50 md:hidden flex">
              <div
                className="fixed inset-0 bg-black/60"
                onClick={() => setMobileNavOpen(false)}
                aria-hidden="true"
              />
              <aside className="relative z-10 w-72 max-w-[85vw] bg-[#0b1320] text-[#e2e8f0] p-4 flex flex-col justify-between h-full overflow-y-auto shadow-2xl">
                <div>
                  <div className="pb-3 mb-3 border-b border-white/10 flex items-center justify-between">
                    <Link href="/" className="no-underline inline-block">
                      <BrandMark compact />
                    </Link>
                    <button
                      type="button"
                      onClick={() => setMobileNavOpen(false)}
                      aria-label="إغلاق القائمة"
                      className="w-8 h-8 rounded-lg bg-white/10 text-white grid place-items-center cursor-pointer"
                    >
                      <X className="w-4 h-4" />
                    </button>
                  </div>

                  <div className="mb-3 p-3 rounded-2xl bg-white/5 border border-white/10 flex flex-col gap-1.5">
                    <div className="flex items-center justify-between gap-2">
                      <span className="text-[11px] text-white/60">الشخصية المالية</span>
                      <span className="num-ltr text-[11px] font-extrabold px-2 py-0.5 rounded-full bg-[#10b981]/20 text-[#34d399]">
                        {plan.sScore}/100
                      </span>
                    </div>
                    <strong className="text-[13px] text-white leading-snug">{plan.investorTypeAr}</strong>
                    <div className="flex items-center justify-between gap-2 pt-1.5 border-t border-white/10 text-[12px]">
                      <span className="text-white/65">المتاح شهرياً</span>
                      <strong className="num-ltr text-[#34d399]">{plan.monthlyInvestableEgp.toLocaleString('en-US')} EGP</strong>
                    </div>
                  </div>

                  <nav aria-label="أقسام المساعد الاقتصادي" className="flex flex-col gap-1">
                    {(
                      [
                        { id: 'plan', label: 'خطتك والصناديق', icon: CheckCircle2 },
                        { id: 'holdings', label: 'محفظتي وإعادة التوازن', icon: RefreshCw },
                        { id: 'financing', label: 'كاش vs تقسيط', icon: Calculator },
                        { id: 'realestate', label: 'شراء شقة vs إيجار', icon: Building2 },
                        { id: 'inflation', label: 'حاسبة التضخم', icon: Flame },
                        { id: 'goal', label: 'محاكي الأهداف', icon: Target },
                      ] as const
                    ).map((t) => {
                      const Icon = t.icon;
                      const active = dashTab === t.id;
                      return (
                        <button
                          key={t.id}
                          type="button"
                          onClick={() => {
                            setDashTab(t.id);
                            setMobileNavOpen(false);
                          }}
                          className={`flex items-center gap-2.5 px-3 py-2.5 rounded-xl text-[13px] font-bold transition-colors cursor-pointer text-start ${
                            active
                              ? 'bg-[var(--accent)] text-[var(--accent-fg)]'
                              : 'text-white/75 hover:bg-white/5 hover:text-white'
                          }`}
                        >
                          <Icon className="w-4 h-4 shrink-0" />
                          <span>{t.label}</span>
                        </button>
                      );
                    })}
                  </nav>
                </div>

                <div className="pt-3 mt-3 border-t border-white/10 flex flex-col gap-1.5">
                  <button
                    type="button"
                    onClick={() => {
                      setMobileNavOpen(false);
                      setHasCompleted(false);
                      setStep(0);
                    }}
                    className="w-full inline-flex items-center justify-center gap-1.5 px-3.5 py-2 rounded-xl bg-white/10 text-white text-[12.5px] font-bold cursor-pointer"
                  >
                    <RotateCcw className="w-3.5 h-3.5" />
                    <span>تحديث وضعي المالي</span>
                  </button>
                  <div className="flex gap-2">
                    <button
                      type="button"
                      onClick={() => {
                        setMobileNavOpen(false);
                        window.print();
                      }}
                      className="flex-1 inline-flex items-center justify-center gap-1.5 px-3 py-2 rounded-xl border border-white/15 text-white/85 text-[12px] font-bold cursor-pointer"
                    >
                      <Printer className="w-3.5 h-3.5" />
                      <span>طباعة</span>
                    </button>
                    <Link
                      href="/"
                      className="flex-1 inline-flex items-center justify-center gap-1 px-3 py-2 rounded-xl border border-white/15 text-white/85 text-[12px] font-bold no-underline"
                    >
                      <span>الرئيسية</span>
                      <ChevronLeft className="w-3.5 h-3.5" />
                    </Link>
                  </div>
                </div>
              </aside>
            </div>
          )}

          {/* Desktop & Tablet Side Aside (>= 768px) */}
          <aside className="no-print hidden md:flex md:w-64 lg:w-72 shrink-0 bg-[#0b1320] text-[#e2e8f0] p-4 flex-col justify-between border-l border-white/10 md:sticky md:top-0 md:h-screen md:overflow-y-auto">
            <div>
              <div className="pb-3 mb-3 border-b border-white/10">
                <Link href="/" className="no-underline inline-block">
                  <BrandMark />
                </Link>
                <span className="inline-block text-[11px] text-[#34d399] font-extrabold mt-1.5 px-2.5 py-0.5 rounded-full bg-[#10b981]/15">
                  المساعد الاقتصادي الشخصي
                </span>
              </div>

              {/* Compact Profile Summary inside Aside */}
              <div className="mb-3 p-3 rounded-2xl bg-white/5 border border-white/10 flex flex-col gap-1.5">
                <div className="flex items-center justify-between gap-2">
                  <span className="text-[11px] text-white/60">الشخصية المالية</span>
                  <span className="num-ltr text-[11px] font-extrabold px-2 py-0.5 rounded-full bg-[#10b981]/20 text-[#34d399]">
                    {plan.sScore}/100
                  </span>
                </div>
                <strong className="text-[13px] text-white leading-snug">{plan.investorTypeAr}</strong>
                <div className="flex items-center justify-between gap-2 pt-1.5 border-t border-white/10 text-[12px]">
                  <span className="text-white/65">المتاح شهرياً</span>
                  <strong className="num-ltr text-[#34d399]">{plan.monthlyInvestableEgp.toLocaleString('en-US')} EGP</strong>
                </div>
                <div className="flex flex-wrap gap-1 text-[10.5px]">
                  <span className="px-2 py-0.5 rounded-full bg-white/10 text-white/85">
                    {input.halalOnly ? 'متوافق مع الشريعة' : 'شامل كل الصناديق'}
                  </span>
                  <span className="px-2 py-0.5 rounded-full bg-white/10 text-white/75">{plan.selectedRuleName}</span>
                </div>
              </div>

              {/* Sidebar Tab Navigation */}
              <nav aria-label="أقسام المساعد الاقتصادي" className="flex flex-col gap-1">
                {(
                  [
                    { id: 'plan', label: 'خطتك والصناديق', icon: CheckCircle2 },
                    { id: 'holdings', label: 'محفظتي وإعادة التوازن', icon: RefreshCw },
                    { id: 'financing', label: 'كاش vs تقسيط', icon: Calculator },
                    { id: 'realestate', label: 'شراء شقة vs إيجار', icon: Building2 },
                    { id: 'inflation', label: 'حاسبة التضخم', icon: Flame },
                    { id: 'goal', label: 'محاكي الأهداف', icon: Target },
                  ] as const
                ).map((t) => {
                  const Icon = t.icon;
                  const active = dashTab === t.id;
                  return (
                    <button
                      key={t.id}
                      type="button"
                      onClick={() => setDashTab(t.id)}
                      className={`flex items-center gap-2.5 px-3 py-2 rounded-xl text-[12.5px] font-bold transition-colors cursor-pointer text-start min-w-0 ${
                        active
                          ? 'bg-[var(--accent)] text-[var(--accent-fg)]'
                          : 'text-white/75 hover:bg-white/5 hover:text-white'
                      }`}
                    >
                      <Icon className="w-4 h-4 shrink-0" />
                      <span className="truncate">{t.label}</span>
                    </button>
                  );
                })}
              </nav>
            </div>

            {/* Sidebar Actions */}
            <div className="pt-3 mt-3 border-t border-white/10 flex flex-col gap-1.5">
              <button
                type="button"
                onClick={() => {
                  setHasCompleted(false);
                  setStep(0);
                }}
                className="w-full inline-flex items-center justify-center gap-1.5 px-3.5 py-2 rounded-xl bg-white/10 hover:bg-white/15 text-white text-[12.5px] font-bold cursor-pointer transition-colors"
              >
                <RotateCcw className="w-3.5 h-3.5" />
                <span>تحديث وضعي المالي</span>
              </button>
              <div className="flex gap-2 w-full">
                <button
                  type="button"
                  onClick={() => window.print()}
                  className="flex-1 inline-flex items-center justify-center gap-1.5 px-3 py-2 rounded-xl border border-white/15 text-white/85 hover:text-white text-[12px] font-bold cursor-pointer"
                >
                  <Printer className="w-3.5 h-3.5" />
                  <span>طباعة</span>
                </button>
                <Link
                  href="/"
                  className="flex-1 inline-flex items-center justify-center gap-1 px-3 py-2 rounded-xl border border-white/15 text-white/85 hover:text-white text-[12px] font-bold no-underline"
                >
                  <span>الرئيسية</span>
                  <ChevronLeft className="w-3.5 h-3.5" />
                </Link>
              </div>
            </div>
          </aside>

          {/* Main Dashboard Content */}
          <main className="flex-1 min-w-0 p-4 sm:p-6 lg:p-8 max-w-[1160px] w-full mx-auto">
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

            {/* TAB 1: PLAN & RECOMMENDED FUNDS */}
            {dashTab === 'plan' && (
              <div className="flex flex-col gap-6">
                {/* Top Executive Number-Line */}
                <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-5 sm:p-6 shadow-sm">
                  <div className="flex flex-wrap items-start justify-between gap-4 mb-4">
                    <div>
                      <span className="text-[12.5px] font-bold text-[var(--accent)]">
                        شخصيتك المالية: {plan.investorTypeAr} · {plan.selectedRuleName}
                      </span>
                      <h2 className="text-xl sm:text-2xl font-extrabold m-0 mt-1">
                        المبلغ الشهري المتاح للاستثمار:{' '}
                        <span className="num-ltr text-[var(--accent)]">
                          {plan.monthlyInvestableEgp.toLocaleString('en-US')} EGP
                        </span>
                      </h2>
                    </div>

                    <div className="flex flex-wrap gap-2.5 text-[12.5px]">
                      <div className="px-3 py-2 rounded-xl bg-[var(--surface-subtle)]">
                        <span className="text-[var(--ink-muted)] block text-[11px]">نسبة الأقساط (DTI)</span>
                        <strong className="num-ltr text-[14.5px]">{plan.dtiPct}%</strong>
                      </div>
                      <div className="px-3 py-2 rounded-xl bg-[var(--surface-subtle)]">
                        <span className="text-[var(--ink-muted)] block text-[11px]">فجوة الطوارئ ({plan.emergencyMonths} ش)</span>
                        <strong className="num-ltr text-[14.5px]">{plan.emergencyGapEgp.toLocaleString('en-US')} EGP</strong>
                      </div>
                      <div className="px-3 py-2 rounded-xl bg-[var(--surface-subtle)]">
                        <span className="text-[var(--ink-muted)] block text-[11px]">عائد متوقع (اسمي / حقيقي)</span>
                        <strong className="num-ltr text-[14.5px]">
                          {plan.expectedReturnNominal}% /{' '}
                          <span className={plan.expectedReturnReal >= 0 ? 'text-[var(--good)]' : 'text-[var(--bad)]'}>
                            {plan.expectedReturnReal}%
                          </span>
                        </strong>
                      </div>
                    </div>
                  </div>

                  {/* Scientific Explainability & Simplified/Detailed Toggle */}
                  <div className="mb-5 p-3.5 rounded-2xl bg-[var(--bg)] border border-[var(--border)] flex flex-wrap items-center justify-between gap-3">
                    <p className="text-[13px] text-[var(--ink-secondary)] m-0">
                      <strong className="text-[var(--ink)]">لماذا هذه الخطة؟ </strong>
                      {plan.whyThisProfileAr}
                    </p>
                    {plan.canUseSimplifiedBalanced && (
                      <div className="inline-flex rounded-xl bg-[var(--surface-subtle)] p-1 gap-1 shrink-0">
                        <button
                          type="button"
                          onClick={() => setInput({ ...input, simplifiedBalancedMode: false })}
                          className={`px-3 py-1 rounded-lg text-[12px] font-bold cursor-pointer transition-colors ${
                            !input.simplifiedBalancedMode
                              ? 'bg-[var(--accent)] text-[var(--accent-fg)]'
                              : 'text-[var(--ink-secondary)]'
                          }`}
                        >
                          خطة مفصّلة
                        </button>
                        <button
                          type="button"
                          onClick={() => setInput({ ...input, simplifiedBalancedMode: true })}
                          className={`px-3 py-1 rounded-lg text-[12px] font-bold cursor-pointer transition-colors ${
                            input.simplifiedBalancedMode
                              ? 'bg-[var(--accent)] text-[var(--accent-fg)]'
                              : 'text-[var(--ink-secondary)]'
                          }`}
                        >
                          مبسّطة (متوازن)
                        </button>
                      </div>
                    )}
                  </div>

                  {plan.deficitNoteAr && (
                    <div className="mb-4 p-3.5 rounded-xl bg-[var(--bad-soft)] text-[var(--bad)] text-[13.5px] font-bold flex items-center gap-2">
                      <AlertTriangle className="w-4 h-4 shrink-0" />
                      <span>{plan.deficitNoteAr}</span>
                    </div>
                  )}

                  {plan.debtDecisionText && (
                    <div
                      className={`mb-5 p-3.5 rounded-xl text-[13.5px] font-bold flex items-center gap-2 ${
                        plan.debtAlert ? 'bg-[var(--bad-soft)] text-[var(--bad)]' : 'bg-[var(--warn-soft)] text-[var(--warn)]'
                      }`}
                    >
                      <AlertTriangle className="w-4 h-4 shrink-0" />
                      <span>{plan.debtDecisionText}</span>
                    </div>
                  )}

                  {/* Visual Number-Line */}
                  <div className="flex h-4 rounded-full overflow-hidden gap-0.5 bg-[var(--surface-subtle)] mb-3">
                    {plan.buckets.map((b) => (
                      <div key={b.key} style={{ flexGrow: b.pct, backgroundColor: b.color }} title={`${b.labelAr}: ${b.pct}%`} />
                    ))}
                  </div>

                  <div className="grid grid-cols-1 sm:grid-cols-2 xl:grid-cols-4 gap-3 mt-4">
                    {plan.buckets.map((b) => (
                      <div key={b.key} className="p-4 rounded-2xl bg-[var(--bg)] border border-[var(--border)]">
                        <div className="flex items-center justify-between gap-2 mb-1">
                          <span className="inline-flex items-center gap-1.5 text-[12.5px] font-bold">
                            <i className="w-2.5 h-2.5 rounded-full inline-block shrink-0" style={{ backgroundColor: b.color }} />
                            {b.labelAr}
                          </span>
                          <span className="num-ltr text-[12px] font-extrabold text-[var(--ink-muted)] shrink-0">{b.pct}%</span>
                        </div>
                        <strong className="num-ltr text-[19px] font-extrabold text-[var(--ink)]">
                          {b.amountEgp.toLocaleString('en-US')} EGP
                        </strong>
                      </div>
                    ))}
                  </div>
                </div>

                {/* Emergency Phased Roadmap (if gap exists) */}
                {plan.emergencyGapEgp > 0 && plan.emergencyPhases.length > 0 && (
                  <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-5 sm:p-6">
                    <h3 className="text-[16px] font-extrabold mb-3">خطة بناء صندوق الطوارئ التدريجية</h3>
                    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-3">
                      {plan.emergencyPhases.map((ph, idx) => (
                        <div key={idx} className="p-3.5 rounded-2xl bg-[var(--bg)] border border-[var(--border)]">
                          <div className="flex items-center justify-between gap-2 text-[12px] font-bold text-[var(--accent)] mb-1">
                            <span>المرحلة {idx + 1}</span>
                            <span className="num-ltr">{typeof ph.months === 'number' ? `${ph.months} شهر` : ph.months}</span>
                          </div>
                          <strong className="block text-[13.5px] mb-1">{ph.nameAr}</strong>
                          <span className="num-ltr text-[12px] text-[var(--ink-secondary)]">
                            طوارئ: {ph.emAmountEgp.toLocaleString('en-US')} · استثمار: {ph.invAmountEgp.toLocaleString('en-US')} EGP
                          </span>
                        </div>
                      ))}
                    </div>
                  </div>
                )}

                {/* Pro Investor Dual Options & Stock Portfolio Architecture Guide */}
                {input.experienceMode === 'self_directed' && (
                  <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-5 sm:p-6 flex flex-col gap-4">
                    <div>
                      <span className="text-[11.5px] font-bold text-[var(--accent)] block mb-1">
                        خيارات المستثمر المتمرس — الصناديق أو بناء محفظة أسهم بنفسك
                      </span>
                      <h3 className="text-lg font-extrabold m-0 mb-1.5">
                        عندك خيارين لتنفيذ خطتك الاستثمارية
                      </h3>
                      <p className="text-[13.5px] text-[var(--ink-secondary)] m-0">
                        تقدر تعتمد على <strong className="text-[var(--ink)]">ترشيحات الصناديق وأفضل 5 بدائل</strong> بالأسفل، أو تبني <strong className="text-[var(--ink)]">محفظة أسهم مباشرة</strong> بالتركيب العلمي التالي وتختبر أوزانها بأدوات <span className="num-ltr font-bold">SIM / CCM</span>:
                      </p>
                    </div>

                    {/* 2 Options Summary Cards */}
                    <div className="grid grid-cols-1 md:grid-cols-2 gap-3">
                      <div className="p-4 rounded-2xl bg-[var(--bg)] border border-[var(--border)]">
                        <span className="inline-block px-2 py-0.5 rounded-md bg-[var(--good-soft)] text-[var(--good)] text-[11px] font-bold mb-1.5">
                          الخيار 1 — الصناديق الجاهزة
                        </span>
                        <h4 className="text-[14.5px] font-extrabold m-0 mb-1">تنفيذ سريع بالصناديق المرشحة</h4>
                        <p className="text-[12.5px] text-[var(--ink-secondary)] m-0">
                          استخدم الصندوق #1 أو افتح مودال أعلى 5 بدائل في كل فئة لتوزيع المبلغ الشهري فوراً بدون متابعة يومية للأسهم.
                        </p>
                      </div>
                      <div className="p-4 rounded-2xl bg-[var(--bg)] border border-[var(--border)]">
                        <span className="inline-block px-2 py-0.5 rounded-md bg-[var(--accent-soft)] text-[var(--accent)] text-[11px] font-bold mb-1.5">
                          الخيار 2 — بناء محفظة أسهم (SIM / CCM)
                        </span>
                        <h4 className="text-[14.5px] font-extrabold m-0 mb-1">انتقاء الأسهم وتوزيع الأوزان علمياً</h4>
                        <p className="text-[12.5px] text-[var(--ink-secondary)] m-0">
                          اختر أسهمك من القطاعات بالأسفل، ثم ادخل على أداة <strong className="num-ltr">SIM / CCM</strong> لحساب التوزيع الأمثل والمخاطرة والعائد المتوقع لمحفظتك.
                        </p>
                      </div>
                    </div>

                    {/* Core-Satellite Exact Old Mapping + SIM / CCM Techniques */}
                    <div className="p-4 rounded-2xl bg-[var(--bg)] border border-[var(--border)] flex flex-col gap-3">
                      <div className="flex flex-wrap items-center justify-between gap-2">
                        <strong className="text-[14px]">
                          هيكلة الأسهم بمنهجية Core-Satellite ({plan.investorTypeAr} · {plan.selectedRuleName})
                        </strong>
                        <span className="text-[11.5px] text-[var(--ink-muted)]">
                          Core للقياديات القوية + Satellite للقطاعات
                        </span>
                      </div>
                      <div className="grid grid-cols-1 md:grid-cols-2 gap-2.5 text-[12.5px]">
                        <div className="p-3.5 rounded-xl bg-[var(--surface)] border border-[var(--border)] flex flex-col gap-1.5">
                          <div className="flex items-center justify-between gap-1">
                            <strong className="text-[var(--ink)]">1. Core — الأسهم القيادية القوية مالياً</strong>
                            <span className="num-ltr font-extrabold text-[var(--good)]">
                              {plan.profileKey === 'conservative' ? '80%' : plan.profileKey === 'balanced' ? '70%' : '60%'} من الأسهم
                            </span>
                          </div>
                          <p className="text-[11.5px] text-[var(--ink-secondary)] m-0">
                            العمود الفقري للمحفظة: شركات قيادية بميزانيات قوية وتدفقات مستقرة (أو صندوق مؤشر EGX33/EGX30).
                          </p>
                          <div className="text-[11px] font-bold text-[var(--accent)]">
                            التكنيك: <span className="num-ltr">SIM</span> (Single Index Model) لقياس حساسية السهم للمؤشر واختيار القائد.
                          </div>
                        </div>

                        <div className="p-3.5 rounded-xl bg-[var(--surface)] border border-[var(--border)] flex flex-col gap-1.5">
                          <div className="flex items-center justify-between gap-1">
                            <strong className="text-[var(--ink)]">
                              2. Satellite —{' '}
                              {plan.profileKey === 'conservative'
                                ? 'قطاعات دفاعية فقط'
                                : plan.profileKey === 'balanced'
                                  ? 'مزيج دفاعي + هجومي (50/50)'
                                  : 'قطاعات هجومية / نمو فقط'}
                            </strong>
                            <span className="num-ltr font-extrabold text-[var(--warn)]">
                              {plan.profileKey === 'conservative' ? '20%' : plan.profileKey === 'balanced' ? '30%' : '40%'} من الأسهم
                            </span>
                          </div>
                          <p className="text-[11.5px] text-[var(--ink-secondary)] m-0">
                            {plan.profileKey === 'conservative'
                              ? 'دفاعي فقط (100%): سلع استهلاكية أساسية، رعاية صحية وأدوية، ومرافق للحماية وقت الهبوط.'
                              : plan.profileKey === 'balanced'
                                ? 'مزيج متوازن (50% دفاعي + 50% هجومي): يجمع بين الاستهلاكي/الدوائي وقطاعات النمو كالعقاري والصناعي.'
                                : 'هجومي/نمو فقط (100%): العقاري ومواد البناء، الصناعي، التكنولوجي، والخدمات المالية لتعظيم العائد.'}
                          </p>
                          <div className="text-[11px] font-bold text-[var(--accent)]">
                            التكنيك: <span className="num-ltr">Sector Champions + CCM</span> لاختيار بطل كل قطاع وتوزيع الأوزان بأقل ارتباط.
                          </div>
                        </div>
                      </div>

                      {/* Target EGX Sectors to pick from */}
                      <div className="pt-2 border-t border-[var(--border)] flex flex-col gap-2">
                        <span className="text-[12px] font-bold text-[var(--ink)]">
                          القطاعات المستهدفة لجزء الـ Satellite في البورصة المصرية:
                        </span>
                        <div className="flex flex-wrap gap-1.5 text-[11.5px]">
                          {[
                            ...(plan.profileKey !== 'aggressive'
                              ? [
                                  { label: 'الأغذية والمشروبات (دفاعي)', tone: 'good' },
                                  { label: 'الرعاية الصحية والأدوية (دفاعي)', tone: 'good' },
                                  { label: 'المرافق والاتصالات (دفاعي)', tone: 'good' },
                                ]
                              : []),
                            ...(plan.profileKey !== 'conservative'
                              ? [
                                  { label: 'العقارات ومواد البناء (هجومي/نمو)', tone: 'accent' },
                                  { label: 'الصناعة والكيماويات (هجومي/نمو)', tone: 'accent' },
                                  { label: 'التكنولوجيا والمدفوعات (هجومي/نمو)', tone: 'accent' },
                                  { label: 'الموارد الأساسية والتعدين (هجومي/نمو)', tone: 'accent' },
                                  ...(!input.halalOnly
                                    ? [{ label: 'الخدمات المالية والبنوك (هجومي)', tone: 'accent' }]
                                    : []),
                                ]
                              : []),
                          ].map((sec) => (
                            <Link
                              key={sec.label}
                              href="/markets"
                              className={`no-underline px-2.5 py-1 rounded-lg font-bold border transition-colors ${
                                sec.tone === 'good'
                                  ? 'bg-[var(--good-soft)] text-[var(--good)] border-transparent hover:border-[var(--good)]'
                                  : 'bg-[var(--surface)] text-[var(--ink)] border-[var(--border)] hover:border-[var(--accent)] hover:text-[var(--accent)]'
                              }`}
                            >
                              {sec.label}
                            </Link>
                          ))}
                        </div>
                        {input.halalOnly && (
                          <p className="text-[11.5px] text-[var(--warn)] font-bold m-0">
                            ملحوظة شرعية: فعّل فلتر «متوافق مع الشريعة» داخل بوابة الأسواق عند اختيار الأسهم الفردية لتجنب البنوك والتمويل التقليدي.
                          </p>
                        )}
                      </div>
                    </div>

                    {/* Direct Action Buttons to SIM/CCM & Markets */}
                    <div className="flex flex-wrap gap-2.5">
                      <Link
                        href="/tools?tab=optimizer"
                        className="no-underline px-4 py-2.5 rounded-xl bg-[var(--accent)] text-[var(--accent-fg)] text-[13px] font-bold inline-flex items-center gap-1.5"
                      >
                        <span>بناء وحساب المحفظة بـ (SIM / CCM)</span>
                        <ChevronLeft className="w-4 h-4" />
                      </Link>
                      <Link
                        href="/markets"
                        className="no-underline px-4 py-2.5 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)] text-[var(--ink)] hover:border-[var(--accent)] text-[13px] font-bold inline-flex items-center gap-1.5"
                      >
                        <span>اختيار الأسهم من بوابة الأسواق</span>
                        <ChevronLeft className="w-4 h-4" />
                      </Link>
                      {input.halalOnly && (
                        <Link
                          href="/tools?tab=purification"
                          className="no-underline px-4 py-2.5 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)] text-[var(--ink)] hover:border-[var(--accent)] text-[13px] font-bold inline-flex items-center gap-1.5"
                        >
                          <span>حاسبة التطهير الشرعي</span>
                        </Link>
                      )}
                    </div>
                  </div>
                )}

                {/* Recommendations (Shown for BOTH hands_off and self_directed) */}
                <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-5 sm:p-6">
                    <div className="flex flex-wrap items-center justify-between gap-2 mb-4">
                      <h3 className="text-lg font-extrabold m-0">أفضل الصناديق المرشحة لكل فئة في خطتك</h3>
                      <div className="flex items-center gap-2">
                        <span className="text-[12px] text-[var(--ink-muted)]">
                          تقييم عادل متعدد الفترات: العام الحالي + المدى الطويل ({input.halalOnly ? 'متوافق شرعياً' : 'كافة الصناديق'})
                        </span>
                        <button
                          type="button"
                          onClick={() => setRecsRetryNonce((n) => n + 1)}
                          className="inline-flex items-center gap-1 px-2.5 py-1 rounded-lg border border-[var(--border-strong)] bg-[var(--bg)] text-[11.5px] font-bold cursor-pointer hover:border-[var(--accent)]"
                        >
                          <RefreshCw className={`w-3 h-3 ${recsLoading ? 'animate-spin' : ''}`} />
                          <span>تحديث</span>
                        </button>
                      </div>
                    </div>

                    {recsLoading && recommendations.length === 0 ? (
                      <div className="p-5 rounded-2xl bg-[var(--bg)] border border-[var(--border)] text-[13.5px] text-[var(--ink-secondary)]">
                        جاري تحميل ترشيحات الصناديق الحية من قاعدة بيانات ميزان...
                      </div>
                    ) : recommendations.length === 0 ? (
                      <div className="p-5 rounded-2xl bg-[var(--bg)] border border-[var(--border)] flex flex-wrap items-center justify-between gap-3">
                        <span className="text-[13.5px] text-[var(--ink-secondary)]">
                          {recsError ? 'تعذر الاتصال بخادم الصناديق حالياً.' : 'لم يتم العثور على ترشيحات مطابقة بعد.'}
                        </span>
                        <button
                          type="button"
                          onClick={() => setRecsRetryNonce((n) => n + 1)}
                          className="px-4 py-1.5 rounded-full bg-[var(--accent)] text-[var(--accent-fg)] text-[12.5px] font-bold cursor-pointer"
                        >
                          إعادة المحاولة
                        </button>
                      </div>
                    ) : (
                      <div className="grid grid-cols-1 md:grid-cols-2 gap-3.5">
                        {recommendations.map((rec) => {
                          const bInfo = plan.buckets.find((x) => x.key === rec.bucket);
                          const fundLogo = resolveFundLogo({
                            slug: rec.fund.slug,
                            assetManagerName: rec.fund.assetManagerName ?? rec.fund.assetManagerNameAr,
                            assetManagerNameAr: rec.fund.assetManagerNameAr,
                            logoUrl: rec.fund.logoUrl ?? rec.fund.localLogoPath,
                          });
                          const altsList: AlternativeFundItem[] =
                            rec.alternatives && rec.alternatives.length > 0
                              ? rec.alternatives
                              : rec.alternative
                                ? [
                                    {
                                      rank: 2,
                                      fund: rec.alternative,
                                      ytdReturnPct: rec.altYtdReturnPct,
                                    },
                                  ]
                                : [];
                          const primaryYtd = rec.ytdReturnPct ?? rec.fund.return1Y;

                          const primaryTitle = resolveFundShortName({
                            slug: rec.fund.slug,
                            displayName: rec.fund.displayName,
                            nameAr: rec.fund.nameAr,
                          });

                          return (
                            <div
                              key={rec.bucket}
                              className="p-4 rounded-2xl border border-[var(--border)] bg-[var(--bg)] flex flex-col justify-between gap-3"
                            >
                              <Link
                                href={`/markets/funds/${rec.fund.slug}`}
                                className="no-underline text-inherit w-full flex items-center gap-3 min-w-0 group"
                              >
                                <FundLogoBox src={fundLogo} title={primaryTitle} />

                                <div className="min-w-0 flex-1">
                                  <span className="text-[11.5px] font-bold text-[var(--accent)] block">
                                    {bInfo?.labelAr ?? rec.bucket}
                                  </span>
                                  <strong className="block text-[15px] mt-0.5 group-hover:text-[var(--accent)] transition-colors leading-snug">
                                    {primaryTitle}
                                  </strong>
                                  <small className="text-[12px] text-[var(--ink-muted)] block mt-0.5 truncate">
                                    {rec.fund.assetManagerName ?? rec.fund.assetManagerNameAr ?? ''}
                                  </small>
                                </div>
                              </Link>

                              {/* Highlighted Monthly Invested Amount */}
                              <div className="px-3 py-2 rounded-xl bg-[var(--surface)] border border-[var(--border)] flex items-center justify-between gap-2">
                                <span className="text-[12px] font-bold text-[var(--ink-secondary)]">
                                  القيمة المستثمرة شهرياً
                                </span>
                                <div className="flex items-baseline gap-1.5 num-ltr whitespace-nowrap">
                                  <strong className="text-[16px] font-extrabold text-[var(--good)]">
                                    {bInfo?.amountEgp.toLocaleString('en-US') ?? 0} EGP
                                  </strong>
                                  {bInfo && (
                                    <span className="text-[11.5px] font-bold text-[var(--ink-muted)]">
                                      ({bInfo.pct}%)
                                    </span>
                                  )}
                                </div>
                              </div>

                              {/* Performance Comparison Badges (YTD + Long-Term Horizon + Score) */}
                              <div className="flex flex-wrap gap-1.5 text-[11.5px]">
                                {primaryYtd != null && (
                                  <span className="px-2.5 py-1 rounded-lg bg-[var(--good-soft)] text-[var(--good)] font-bold">
                                    العام الحالي:{' '}
                                    <span className="num-ltr">
                                      {primaryYtd >= 0 ? `+${primaryYtd.toFixed(1)}%` : `${primaryYtd.toFixed(1)}%`}
                                    </span>
                                  </span>
                                )}
                                {rec.longTermReturnPct != null && rec.longTermLabelAr && (
                                  <span className="px-2.5 py-1 rounded-lg bg-[var(--surface-subtle)] text-[var(--ink)] font-bold">
                                    {rec.longTermLabelAr}:{' '}
                                    <span className="num-ltr text-[var(--accent)]">
                                      {rec.longTermReturnPct >= 0
                                        ? `+${rec.longTermReturnPct.toFixed(1)}%`
                                        : `${rec.longTermReturnPct.toFixed(1)}%`}
                                    </span>
                                  </span>
                                )}
                                {rec.fund.totalScore != null && (
                                  <span className="px-2.5 py-1 rounded-lg bg-[var(--accent-soft)] text-[var(--accent)] font-bold">
                                    التقييم الكلي:{' '}
                                    <span className="num-ltr">
                                      {rec.fund.totalScore.toFixed(1)}
                                    </span>
                                  </span>
                                )}
                                {rec.isNewFund && (
                                  <span className="px-2.5 py-1 rounded-lg bg-[var(--accent-soft)] text-[var(--accent)] font-bold">
                                    صندوق حديث
                                  </span>
                                )}
                              </div>

                              {rec.reasonAr && (
                                <p className="text-[12px] text-[var(--ink-secondary)] m-0">{rec.reasonAr}</p>
                              )}

                              {rec.shariahReviewNote && (
                                <div className="p-2.5 rounded-xl bg-[var(--warn-soft)] text-[var(--warn)] text-[12px] font-bold flex items-start gap-2">
                                  <AlertTriangle className="w-4 h-4 shrink-0 mt-0.5" />
                                  <span>{rec.shariahReviewNote}</span>
                                </div>
                              )}

                              {altsList.length > 0 && (
                                <div className="pt-2 border-t border-[var(--border)]">
                                  <button
                                    type="button"
                                    onClick={() => setAltsModalRec(rec)}
                                    className="w-full px-3 py-2 rounded-xl border border-[var(--border)] bg-[var(--surface)] hover:border-[var(--accent)] hover:text-[var(--accent)] text-[12.5px] font-bold text-[var(--ink)] flex items-center justify-between gap-2 transition-colors cursor-pointer"
                                  >
                                    <span>عرض أعلى {altsList.length} بدائل بالتفاصيل</span>
                                    <ChevronLeft className="w-4 h-4 shrink-0" />
                                  </button>
                                </div>
                              )}
                            </div>
                          );
                        })}
                      </div>
                    )}
                  </div>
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
                          { value: 'core', label: 'صناديق أسهم رئيسية (مؤشرات)' },
                          { value: 'sat', label: 'نمو وقطاعات مختارة' },
                          { value: 'balanced', label: 'صناديق متوازنة (أسهم + دخل ثابت)' },
                          { value: 'fi', label: 'صناديق نقدية وعائد ثابت / شهادات' },
                          { value: 'capital_preservation', label: 'حفاظ على رأس المال' },
                          { value: 'gold', label: 'ذهب وتحوط تضخم' },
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
            <StepCalculatorFlow
              key="financing"
              title="حاسبة الكاش vs التقسيط"
              ctaLabel="احسب القرار الأنسب"
              steps={[
                {
                  id: 'fin-cash',
                  question: 'كم سعر الشراء كاش؟',
                  subtitle: 'إجمالي سعر السلعة أو الجهاز عند الدفع الفوري.',
                  value: fin.cashPrice,
                  onChange: (v) => setFin({ ...fin, cashPrice: v }),
                  min: 10000,
                  max: 1000000,
                  step: 5000,
                  unit: 'ج.م',
                  presets: [
                    { label: '50,000', value: 50000 },
                    { label: '120,000', value: 120000 },
                    { label: '250,000', value: 250000 },
                    { label: '500,000', value: 500000 },
                  ],
                },
                {
                  id: 'fin-down',
                  question: 'كم قيمة المقدم المطلوب؟',
                  subtitle: 'المبلغ المدفوع عند التعاقد (0 إذا كان تقسيط بدون مقدم).',
                  value: fin.downPayment,
                  onChange: (v) => setFin({ ...fin, downPayment: v }),
                  min: 0,
                  max: Math.max(fin.cashPrice, 500000),
                  step: 2500,
                  unit: 'ج.م',
                  presets: [
                    { label: 'بدون مقدم (0)', value: 0 },
                    { label: '20,000', value: 20000 },
                    { label: '50,000', value: 50000 },
                    { label: '100,000', value: 100000 },
                  ],
                },
                {
                  id: 'fin-inst',
                  question: 'كم القسط الشهري؟',
                  value: fin.monthlyInstallment,
                  onChange: (v) => setFin({ ...fin, monthlyInstallment: v }),
                  min: 500,
                  max: 60000,
                  step: 500,
                  unit: 'ج.م',
                  presets: [
                    { label: '3,000', value: 3000 },
                    { label: '5,000', value: 5000 },
                    { label: '8,500', value: 8500 },
                    { label: '15,000', value: 15000 },
                  ],
                },
                {
                  id: 'fin-months',
                  question: 'كم عدد شهور التقسيط؟',
                  value: fin.months,
                  onChange: (v) => setFin({ ...fin, months: v }),
                  min: 3,
                  max: 60,
                  step: 3,
                  unit: 'شهر',
                  presets: [
                    { label: '6 شهور', value: 6 },
                    { label: '12 شهر', value: 12 },
                    { label: '24 شهر', value: 24 },
                    { label: '36 شهر', value: 36 },
                    { label: '48 شهر', value: 48 },
                  ],
                },
                {
                  id: 'fin-alt',
                  question: 'كم العائد البديل المتوقع لاستثمار الكاش سنوياً؟',
                  subtitle: 'مثل عائد الصناديق النقدية أو الدخل الثابت المتاح حالياً.',
                  value: fin.altReturn,
                  onChange: (v) => setFin({ ...fin, altReturn: v }),
                  min: 5,
                  max: 45,
                  step: 1,
                  unit: '%',
                  presets: [
                    { label: '18%', value: 18 },
                    { label: '21%', value: 21 },
                    { label: '23%', value: 23 },
                    { label: '27%', value: 27 },
                  ],
                },
              ]}
              renderResult={() => (
                <div className="flex flex-col gap-4">
                  <div>
                    <span className="text-[12px] font-bold text-[var(--accent)] block mb-1">الخلاصة المالية</span>
                    <h3 className="text-xl sm:text-2xl font-extrabold m-0">{finResult.recommendationAr}</h3>
                  </div>

                  <div
                    className={`p-3.5 rounded-2xl text-[13.5px] font-bold ${
                      finResult.dtiSafe ? 'bg-[var(--good-soft)] text-[var(--good)]' : 'bg-[var(--bad-soft)] text-[var(--bad)]'
                    }`}
                  >
                    نسبة الأقساط بعد القسط الجديد: <span className="num-ltr">{finResult.newDtiPct}%</span> (
                    {finResult.dtiSafe ? 'في النطاق الآمن ≤ 35%' : 'يتجاوز حد الأمان 35%'})
                  </div>

                  <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
                    <div className="p-4 rounded-2xl bg-[var(--bg)] border border-[var(--border)]">
                      <small className="block text-[12px] text-[var(--ink-muted)] mb-1">إجمالي مدفوع التقسيط</small>
                      <strong className="num-ltr text-xl font-extrabold whitespace-nowrap">
                        {finResult.totalInstallmentPaid.toLocaleString('en-US')} EGP
                      </strong>
                    </div>
                    <div className="p-4 rounded-2xl bg-[var(--accent-soft)] border border-[var(--accent)]">
                      <small className="block text-[12px] text-[var(--accent)] font-bold mb-1">صافي ميزة الفرصة البديلة</small>
                      <strong className="num-ltr text-xl font-extrabold text-[var(--ink)] whitespace-nowrap">
                        {finResult.netOpportunityAdvantage.toLocaleString('en-US')} EGP
                      </strong>
                    </div>
                  </div>
                </div>
              )}
            />
          )}

          {/* TAB 4: REAL ESTATE */}
          {dashTab === 'realestate' && (
            <StepCalculatorFlow
              key="realestate"
              title="شراء شقة vs الإيجار"
              ctaLabel="قارن البديلين"
              steps={[
                {
                  id: 're-price',
                  question: 'كم سعر الشقة الإجمالي؟',
                  value: re.price,
                  onChange: (v) => setRe({ ...re, price: v }),
                  min: 500000,
                  max: 15000000,
                  step: 100000,
                  unit: 'ج.م',
                  presets: [
                    { label: '1.5 مليون', value: 1500000 },
                    { label: '3.2 مليون', value: 3200000 },
                    { label: '5 مليون', value: 5000000 },
                    { label: '8 مليون', value: 8000000 },
                  ],
                },
                {
                  id: 're-down',
                  question: 'كم قيمة المقدم المتاح؟',
                  value: re.down,
                  onChange: (v) => setRe({ ...re, down: v }),
                  min: 100000,
                  max: Math.max(re.price, 3000000),
                  step: 50000,
                  unit: 'ج.م',
                  presets: [
                    { label: '300,000', value: 300000 },
                    { label: '640,000', value: 640000 },
                    { label: '1 مليون', value: 1000000 },
                    { label: '2 مليون', value: 2000000 },
                  ],
                },
                {
                  id: 're-mortgage',
                  question: 'كم قسط التمليك الشهري؟',
                  value: re.mortgage,
                  onChange: (v) => setRe({ ...re, mortgage: v }),
                  min: 5000,
                  max: 150000,
                  step: 1000,
                  unit: 'ج.م',
                  presets: [
                    { label: '15,000', value: 15000 },
                    { label: '32,000', value: 32000 },
                    { label: '50,000', value: 50000 },
                    { label: '80,000', value: 80000 },
                  ],
                },
                {
                  id: 're-rent',
                  question: 'كم الإيجار الشهري لشقة مكافئة؟',
                  value: re.rent,
                  onChange: (v) => setRe({ ...re, rent: v }),
                  min: 3000,
                  max: 80000,
                  step: 1000,
                  unit: 'ج.م',
                  presets: [
                    { label: '8,000', value: 8000 },
                    { label: '16,000', value: 16000 },
                    { label: '25,000', value: 25000 },
                    { label: '40,000', value: 40000 },
                  ],
                },
                {
                  id: 're-years',
                  question: 'على مدار كم سنة تقارن القرارين؟',
                  value: re.years,
                  onChange: (v) => setRe({ ...re, years: v }),
                  min: 3,
                  max: 20,
                  step: 1,
                  unit: 'سنة',
                  presets: [
                    { label: '5 سنوات', value: 5 },
                    { label: '8 سنوات', value: 8 },
                    { label: '10 سنوات', value: 10 },
                    { label: '15 سنة', value: 15 },
                  ],
                },
              ]}
              renderResult={() => (
                <div className="flex flex-col gap-4">
                  <div>
                    <span className="text-[12px] font-bold text-[var(--accent)] block mb-1">النتيجة التحليلية</span>
                    <h3 className="text-xl sm:text-2xl font-extrabold m-0">
                      {reResult.winner === 'buy'
                        ? 'الشراء والتمليك أنسب على هذه المدة'
                        : 'الإيجار + استثمار الفارق أعلى عائداً'}
                    </h3>
                  </div>

                  <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
                    <div
                      className={`p-4 rounded-2xl border ${
                        reResult.winner === 'buy'
                          ? 'bg-[var(--accent-soft)] border-[var(--accent)]'
                          : 'bg-[var(--bg)] border-[var(--border)]'
                      }`}
                    >
                      <small className="block text-[12px] text-[var(--ink-muted)] mb-1">قيمة العقار التقديرية</small>
                      <strong className="num-ltr text-xl font-extrabold whitespace-nowrap">
                        {reResult.buyEquityEgp.toLocaleString('en-US')} EGP
                      </strong>
                    </div>
                    <div
                      className={`p-4 rounded-2xl border ${
                        reResult.winner === 'rent'
                          ? 'bg-[var(--accent-soft)] border-[var(--accent)]'
                          : 'bg-[var(--bg)] border-[var(--border)]'
                      }`}
                    >
                      <small className="block text-[12px] text-[var(--ink-muted)] mb-1">محفظة المستأجر المستثمرة</small>
                      <strong className="num-ltr text-xl font-extrabold text-[var(--accent)] whitespace-nowrap">
                        {reResult.rentPortfolioEgp.toLocaleString('en-US')} EGP
                      </strong>
                    </div>
                  </div>
                </div>
              )}
            />
          )}

          {/* TAB 5: INFLATION */}
          {dashTab === 'inflation' && (
            <StepCalculatorFlow
              key="inflation"
              title="حاسبة الغلا والتضخم"
              badge={
                platformInflationPct != null ? (
                  <span className="text-[11.5px] font-bold px-2.5 py-0.5 rounded-full bg-[var(--accent-soft)] text-[var(--accent)]">
                    التضخم المعتمد: <span className="num-ltr">{platformInflationPct}%</span>
                  </span>
                ) : undefined
              }
              ctaLabel="اختبر القوة الشرائية"
              steps={[
                {
                  id: 'inf-amount',
                  question: 'كم المبلغ المراد اختباره؟',
                  value: inf.amount,
                  onChange: (v) => setInf({ ...inf, amount: v }),
                  min: 10000,
                  max: 2000000,
                  step: 10000,
                  unit: 'ج.م',
                  presets: [
                    { label: '50,000', value: 50000 },
                    { label: '100,000', value: 100000 },
                    { label: '250,000', value: 250000 },
                    { label: '500,000', value: 500000 },
                    { label: '1 مليون', value: 1000000 },
                  ],
                },
                {
                  id: 'inf-pct',
                  question: 'ما معدل التضخم السنوي المتوقع؟',
                  subtitle: 'مضبوط تلقائياً على معدل التضخم المعتمد في ميزان.',
                  value: inf.infPct,
                  onChange: (v) => setInf({ ...inf, infPct: v }),
                  min: 5,
                  max: 40,
                  step: 0.5,
                  unit: '%',
                  presets: [
                    { label: `${platformInflationPct ?? 13.9}% (المعتمد)`, value: platformInflationPct ?? 13.9 },
                    { label: '15%', value: 15 },
                    { label: '20%', value: 20 },
                    { label: '25%', value: 25 },
                  ],
                },
                {
                  id: 'inf-years',
                  question: 'خلال كم سنة؟',
                  value: inf.years,
                  onChange: (v) => setInf({ ...inf, years: v }),
                  min: 1,
                  max: 20,
                  step: 1,
                  unit: 'سنة',
                  presets: [
                    { label: 'سنة واحدة', value: 1 },
                    { label: '3 سنوات', value: 3 },
                    { label: '5 سنوات', value: 5 },
                    { label: '10 سنوات', value: 10 },
                  ],
                },
                {
                  id: 'inf-ret',
                  question: 'كم العائد الاستثماري السنوي المستهدف لحماية المبلغ؟',
                  value: inf.retPct,
                  onChange: (v) => setInf({ ...inf, retPct: v }),
                  min: 5,
                  max: 45,
                  step: 1,
                  unit: '%',
                  presets: [
                    { label: '20%', value: 20 },
                    { label: '26%', value: 26 },
                    { label: '30%', value: 30 },
                    { label: '35%', value: 35 },
                  ],
                },
              ]}
              renderResult={() => (
                <div className="flex flex-col gap-3.5">
                  <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
                    <div className="p-4 rounded-2xl bg-[var(--bad-soft)]">
                      <small className="block text-[12px] text-[var(--bad)] font-bold mb-1">
                        القوة الشرائية للكاش الراكد
                      </small>
                      <strong className="num-ltr text-2xl font-extrabold text-[var(--bad)] whitespace-nowrap">
                        {infResult.idlePurchasingPower.toLocaleString('en-US')} EGP
                      </strong>
                    </div>
                    <div className="p-4 rounded-2xl bg-[var(--good-soft)]">
                      <small className="block text-[12px] text-[var(--good)] font-bold mb-1">
                        القيمة الحقيقية بعد الاستثمار
                      </small>
                      <strong className="num-ltr text-2xl font-extrabold text-[var(--good)] whitespace-nowrap">
                        {infResult.investedReal.toLocaleString('en-US')} EGP
                      </strong>
                    </div>
                  </div>
                  <p className="text-[13px] text-[var(--ink-secondary)] m-0">
                    ترك <span className="num-ltr font-bold">{inf.amount.toLocaleString('en-US')} EGP</span> بدون استثمار
                    لمدة <span className="num-ltr font-bold">{inf.years}</span> سنوات يفقدها{' '}
                    <span className="num-ltr font-bold text-[var(--bad)]">
                      {Math.round((1 - infResult.idlePurchasingPower / Math.max(1, inf.amount)) * 100)}%
                    </span>{' '}
                    من قوتها الشرائية.
                  </p>
                </div>
              )}
            />
          )}

          {/* TAB 6: GOAL PLANNER */}
          {dashTab === 'goal' && (
            <StepCalculatorFlow
              key="goal"
              title="محاكي الأهداف المالية"
              badge={
                platformInflationPct != null ? (
                  <span className="text-[11.5px] font-bold px-2.5 py-0.5 rounded-full bg-[var(--accent-soft)] text-[var(--accent)]">
                    التضخم المعتمد: <span className="num-ltr">{platformInflationPct}%</span>
                  </span>
                ) : undefined
              }
              ctaLabel="احسب خطة الهدف"
              steps={[
                {
                  id: 'goal-target',
                  question: 'كم قيمة هدفك بأسعار اليوم؟',
                  subtitle: 'مثل شراء سيارة، شقة، أو تكلفة تعليم أو مشروع.',
                  value: goal.target,
                  onChange: (v) => setGoal({ ...goal, target: v }),
                  min: 50000,
                  max: 5000000,
                  step: 25000,
                  unit: 'ج.م',
                  presets: [
                    { label: '150,000', value: 150000 },
                    { label: '300,000', value: 300000 },
                    { label: '500,000', value: 500000 },
                    { label: '1 مليون', value: 1000000 },
                    { label: '2 مليون', value: 2000000 },
                  ],
                },
                {
                  id: 'goal-years',
                  question: 'خلال كم سنة تريد تحقيق هذا الهدف؟',
                  value: goal.years,
                  onChange: (v) => setGoal({ ...goal, years: v }),
                  min: 1,
                  max: 15,
                  step: 1,
                  unit: 'سنة',
                  presets: [
                    { label: 'سنة واحدة', value: 1 },
                    { label: '3 سنوات', value: 3 },
                    { label: '5 سنوات', value: 5 },
                    { label: '7 سنوات', value: 7 },
                    { label: '10 سنوات', value: 10 },
                  ],
                },
                {
                  id: 'goal-inf',
                  question: 'ما التضخم السنوي المتوقع خلال هذه المدة؟',
                  value: goal.infPct,
                  onChange: (v) => setGoal({ ...goal, infPct: v }),
                  min: 5,
                  max: 40,
                  step: 0.5,
                  unit: '%',
                  presets: [
                    { label: `${platformInflationPct ?? 13.9}% (المعتمد)`, value: platformInflationPct ?? 13.9 },
                    { label: '15%', value: 15 },
                    { label: '20%', value: 20 },
                    { label: '25%', value: 25 },
                  ],
                },
                {
                  id: 'goal-ret',
                  question: 'ما العائد السنوي المتوقع لمحفظتك الاستثمارية؟',
                  value: goal.retPct,
                  onChange: (v) => setGoal({ ...goal, retPct: v }),
                  min: 5,
                  max: 45,
                  step: 1,
                  unit: '%',
                  presets: [
                    { label: '20%', value: 20 },
                    { label: '24%', value: 24 },
                    { label: '28%', value: 28 },
                    { label: '32%', value: 32 },
                  ],
                },
              ]}
              renderResult={() => (
                <div className="flex flex-col gap-4">
                  <div className="p-4 rounded-2xl bg-[var(--bg)] border border-[var(--border)]">
                    <span className="text-[12.5px] font-bold text-[var(--ink-muted)] block mb-1">
                      تكلفة الهدف المعدّلة بالتضخم بعد {goal.years} سنوات
                    </span>
                    <div className="num-ltr text-2xl font-extrabold text-[var(--ink)]">
                      {goalResult.inflationAdjustedTarget.toLocaleString('en-US')} EGP
                    </div>
                  </div>
                  <div className="p-5 rounded-2xl bg-[var(--accent-soft)] border border-[var(--accent)]">
                    <span className="block text-[13px] font-bold text-[var(--accent)] mb-1">
                      الاستثمار الشهري المطلوب للوصول لهدفك
                    </span>
                    <div className="flex flex-wrap items-baseline gap-1.5">
                      <strong className="num-ltr text-2xl sm:text-3xl font-extrabold text-[var(--ink)]">
                        {goalResult.requiredMonthly.toLocaleString('en-US')} EGP
                      </strong>
                      <span className="text-[14px] font-bold text-[var(--ink-secondary)] whitespace-nowrap">/ شهر</span>
                    </div>
                  </div>
                </div>
              )}
            />
          )}
        </main>
        </div>
      )}

      {/* TOP 5 ALTERNATIVES MODAL */}
      {altsModalRec && (
        <div
          className="fixed inset-0 z-50 bg-black/60 backdrop-blur-xs flex items-center justify-center p-3 sm:p-5"
          onClick={() => setAltsModalRec(null)}
          role="dialog"
          aria-modal="true"
          aria-labelledby="alts-modal-title"
          dir="rtl"
        >
          <div
            className="w-full max-w-2xl max-h-[88vh] rounded-3xl bg-[var(--surface)] border border-[var(--border)] shadow-2xl flex flex-col overflow-hidden"
            onClick={(e) => e.stopPropagation()}
          >
            {/* Modal Header */}
            <div className="p-4 sm:p-5 border-b border-[var(--border)] flex items-start justify-between gap-3">
              <div className="min-w-0">
                <span className="text-[11.5px] font-bold text-[var(--accent)] block">
                  {plan.buckets.find((b) => b.key === altsModalRec.bucket)?.labelAr ?? altsModalRec.bucket}
                </span>
                <h3 id="alts-modal-title" className="text-[17px] sm:text-[18px] font-extrabold text-[var(--ink)] m-0 mt-0.5">
                  أعلى بدائل الصندوق المرشح بالتفاصيل
                </h3>
                <p className="text-[12px] text-[var(--ink-muted)] m-0 mt-1">
                  المرشح الأول:{' '}
                  <strong className="text-[var(--ink)]">
                    {resolveFundShortName({
                      slug: altsModalRec.fund.slug,
                      displayName: altsModalRec.fund.displayName,
                      nameAr: altsModalRec.fund.nameAr,
                    })}
                  </strong>
                </p>
              </div>
              <button
                type="button"
                onClick={() => setAltsModalRec(null)}
                aria-label="إغلاق"
                className="w-9 h-9 rounded-xl border border-[var(--border)] bg-[var(--bg)] hover:border-[var(--accent)] text-[var(--ink-muted)] hover:text-[var(--ink)] grid place-items-center shrink-0 cursor-pointer transition-colors"
              >
                <X className="w-4 h-4" />
              </button>
            </div>

            {/* Modal Body */}
            <div className="overflow-y-auto p-4 sm:p-5 flex flex-col gap-3">
              {(altsModalRec.alternatives && altsModalRec.alternatives.length > 0
                ? altsModalRec.alternatives
                : altsModalRec.alternative
                  ? [
                      {
                        rank: 2,
                        fund: altsModalRec.alternative,
                        ytdReturnPct: altsModalRec.altYtdReturnPct,
                      },
                    ]
                  : []
              ).map((alt) => {
                const itemLogo = resolveFundLogo({
                  slug: alt.fund.slug,
                  assetManagerName: alt.fund.assetManagerName ?? alt.fund.assetManagerNameAr,
                  assetManagerNameAr: alt.fund.assetManagerNameAr,
                  logoUrl: alt.fund.logoUrl ?? alt.fund.localLogoPath,
                });
                const itemTitle = resolveFundShortName({
                  slug: alt.fund.slug,
                  displayName: alt.fund.displayName,
                  nameAr: alt.fund.nameAr,
                });
                const itemYtd = alt.ytdReturnPct ?? alt.fund.return1Y;
                const mgrName = alt.fund.assetManagerName ?? alt.fund.assetManagerNameAr ?? '';

                return (
                  <Link
                    key={alt.fund.id}
                    href={`/markets/funds/${alt.fund.slug}`}
                    onClick={() => setAltsModalRec(null)}
                    className="no-underline text-inherit p-3.5 sm:p-4 rounded-2xl border border-[var(--border)] bg-[var(--bg)] hover:border-[var(--accent)] transition-colors flex flex-col gap-2.5 min-w-0 group"
                  >
                    <div className="flex items-start gap-3 min-w-0">
                      <span className="px-2 py-0.5 rounded-lg bg-[var(--surface)] border border-[var(--border)] text-[var(--ink)] font-extrabold text-[12px] num-ltr shrink-0 mt-0.5">
                        #{alt.rank}
                      </span>
                      <FundLogoBox
                        src={itemLogo}
                        title={itemTitle}
                        sizeClass="w-10 h-10 rounded-xl p-1"
                        textClass="text-[11px]"
                      />
                      <div className="min-w-0 flex-1">
                        <strong className="block text-[14.5px] text-[var(--ink)] group-hover:text-[var(--accent)] transition-colors leading-snug">
                          {itemTitle}
                        </strong>
                        {mgrName && (
                          <small className="block text-[12px] text-[var(--ink-muted)] truncate mt-0.5">
                            {mgrName}
                          </small>
                        )}
                      </div>
                      <ChevronLeft className="w-4 h-4 text-[var(--ink-muted)] group-hover:text-[var(--accent)] shrink-0 mt-1" />
                    </div>

                    <div className="flex flex-wrap gap-1.5 text-[11.5px]">
                      {itemYtd != null && (
                        <span className="px-2.5 py-1 rounded-lg bg-[var(--good-soft)] text-[var(--good)] font-bold">
                          العام الحالي:{' '}
                          <span className="num-ltr">
                            {itemYtd >= 0 ? `+${itemYtd.toFixed(1)}%` : `${itemYtd.toFixed(1)}%`}
                          </span>
                        </span>
                      )}
                      {alt.longTermReturnPct != null && alt.longTermLabelAr && (
                        <span className="px-2.5 py-1 rounded-lg bg-[var(--surface-subtle)] text-[var(--ink)] font-bold">
                          {alt.longTermLabelAr}:{' '}
                          <span className="num-ltr text-[var(--accent)]">
                            {alt.longTermReturnPct >= 0
                              ? `+${alt.longTermReturnPct.toFixed(1)}%`
                              : `${alt.longTermReturnPct.toFixed(1)}%`}
                          </span>
                        </span>
                      )}
                      {alt.isNewFund && (
                        <span className="px-2.5 py-1 rounded-lg bg-[var(--accent-soft)] text-[var(--accent)] font-bold">
                          صندوق حديث
                        </span>
                      )}
                      {alt.fund.isIslamic && (
                        <span className="px-2.5 py-1 rounded-lg bg-[var(--good-soft)] text-[var(--good)] font-bold">
                          متوافق مع الشريعة
                        </span>
                      )}
                    </div>

                    <div className="flex flex-wrap items-center gap-x-4 gap-y-1 text-[11.5px] text-[var(--ink-muted)]">
                      {alt.fund.currentPrice != null && (
                        <span>
                          سعر الوثيقة:{' '}
                          <strong className="num-ltr text-[var(--ink)]">
                            {alt.fund.currentPrice.toFixed(2)} EGP
                          </strong>
                        </span>
                      )}
                      {alt.fund.managementFee != null && (
                        <span>
                          رسوم الإدارة:{' '}
                          <strong className="num-ltr text-[var(--ink)]">
                            {alt.fund.managementFee.toFixed(2)}%
                          </strong>
                        </span>
                      )}
                      {alt.fund.minimumInvestment && (
                        <span>
                          الحد الأدنى:{' '}
                          <strong className="text-[var(--ink)]">
                            {alt.fund.minimumInvestment}
                          </strong>
                        </span>
                      )}
                      {alt.fund.totalScore != null && (
                        <span>
                          التقييم الكلي:{' '}
                          <strong className="num-ltr text-[var(--accent)]">
                            {alt.fund.totalScore.toFixed(1)}
                          </strong>
                        </span>
                      )}
                    </div>

                    {alt.shariahReviewNote && (
                      <div className="p-2.5 rounded-xl bg-[var(--warn-soft)] text-[var(--warn)] text-[11.5px] font-bold flex items-start gap-2">
                        <AlertTriangle className="w-3.5 h-3.5 shrink-0 mt-0.5" />
                        <span>{alt.shariahReviewNote}</span>
                      </div>
                    )}
                  </Link>
                );
              })}
            </div>
          </div>
        </div>
      )}
    </div>
  );
}
