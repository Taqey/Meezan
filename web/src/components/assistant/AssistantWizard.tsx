'use client';

import React from 'react';
import Link from 'next/link';
import { AnimatePresence, motion } from 'framer-motion';
import { ArrowLeft, ArrowRight, CheckCircle2, ChevronLeft } from 'lucide-react';
import { BrandMark } from '@/components/BrandMark';
import { SmartNumberPicker } from '@/components/SmartNumberPicker';
import type { FinancialInput } from '@/lib/finance-engine';
import {
  BEHAVIORAL_QUESTIONS,
  QUESTION_META,
  type BehavioralKey,
  type QuestionId,
} from '@/components/assistant/wizard-questions';

interface AssistantWizardProps {
  input: FinancialInput;
  onChangeInput: (next: FinancialInput) => void;
  activeQuestions: QuestionId[];
  safeStep: number;
  essentialPresets: Array<{ label: string; value: number; sublabel?: string }>;
  onPrev: () => void;
  onNext: () => void;
  onAdvanceWithDelay: () => void;
  onComplete: () => void;
}

const BEHAVIORAL_KEYS: ReadonlySet<QuestionId> = new Set<BehavioralKey>([
  'q1',
  'q2',
  'q3',
  'q4',
  'q5',
  'q6',
  'q7',
]);

export function AssistantWizard({
  input,
  onChangeInput,
  activeQuestions,
  safeStep,
  essentialPresets,
  onPrev,
  onNext,
  onAdvanceWithDelay,
  onComplete,
}: AssistantWizardProps) {
  const currentQuestionId = activeQuestions[safeStep];
  const currentMeta = QUESTION_META[currentQuestionId];

  return (
    <>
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

      <div className="flex-1 flex items-center justify-center p-4 sm:p-8 pb-24 lg:pb-10">
        <div className="w-full max-w-2xl rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-5 sm:p-10 shadow-lg min-w-0">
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
                  onChange={(v) => onChangeInput({ ...input, monthlyIncome: v })}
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
                  onChange={(v) => onChangeInput({ ...input, monthlyEssentials: v })}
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
                  onChange={(v) => onChangeInput({ ...input, monthlyWants: v })}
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
                  onChange={(v) => onChangeInput({ ...input, age: v })}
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
                  onChange={(v) => onChangeInput({ ...input, monthlyInstallments: v })}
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
                  onChange={(v) => onChangeInput({ ...input, highInterestDebt: v })}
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
                  onChange={(v) => onChangeInput({ ...input, debtAprPct: v })}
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
                  onChange={(v) => onChangeInput({ ...input, cashSavings: v })}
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
                      onChangeInput({ ...input, dependents: true });
                      onAdvanceWithDelay();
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
                      onChangeInput({ ...input, dependents: false });
                      onAdvanceWithDelay();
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
                        onChangeInput({ ...input, incomeStability: st.id });
                        onAdvanceWithDelay();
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
                      onChangeInput({ ...input, experienceMode: 'hands_off' });
                      onAdvanceWithDelay();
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
                      onChangeInput({ ...input, experienceMode: 'self_directed' });
                      onAdvanceWithDelay();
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

              {BEHAVIORAL_KEYS.has(currentQuestionId) && (
                <div className="grid grid-cols-1 gap-3">
                  {BEHAVIORAL_QUESTIONS[currentQuestionId as BehavioralKey].options.map((opt) => {
                    const bIdx = BEHAVIORAL_QUESTIONS[currentQuestionId as BehavioralKey].index;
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
                          onChangeInput({ ...input, behavioralScores: nextScores });
                          onAdvanceWithDelay();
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
                        onChangeInput({ ...input, liquidityRisk: lq.id });
                        onAdvanceWithDelay();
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
                        onChangeInput({ ...input, horizon: h.id });
                        onAdvanceWithDelay();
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
                        onChangeInput({ ...input, goldPreference: g.id });
                        onAdvanceWithDelay();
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
                    onClick={() => onChangeInput({ ...input, halalOnly: true })}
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
                    onClick={() => onChangeInput({ ...input, halalOnly: false })}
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
              onClick={onPrev}
              className="inline-flex items-center gap-1.5 px-4 py-2.5 rounded-full border border-[var(--border-strong)] font-bold text-[13.5px] disabled:opacity-40 cursor-pointer"
            >
              <ArrowRight className="w-4 h-4" />
              <span>السابق</span>
            </button>

            {safeStep < activeQuestions.length - 1 ? (
              <button
                type="button"
                onClick={onNext}
                className="inline-flex items-center gap-1.5 px-6 py-2.5 rounded-full bg-[var(--accent)] text-[var(--accent-fg)] font-bold text-[14px] cursor-pointer"
              >
                <span>التالي</span>
                <ArrowLeft className="w-4 h-4" />
              </button>
            ) : (
              <button
                type="button"
                onClick={onComplete}
                className="inline-flex items-center gap-2 px-6 py-2.5 rounded-full bg-[var(--accent)] text-[var(--accent-fg)] font-bold text-[14px] cursor-pointer"
              >
                <CheckCircle2 className="w-4 h-4" />
                <span>اعرض خطتي وافتح الأدوات</span>
              </button>
            )}
          </div>
        </div>
      </div>
    </>
  );
}
