'use client';

import React, { useState } from 'react';
import { AnimatePresence, motion } from 'framer-motion';
import { ArrowLeft, ArrowRight, CheckCircle2, RotateCcw } from 'lucide-react';
import { SmartNumberPicker, type NumberPreset } from '@/components/SmartNumberPicker';

export interface CalculatorStep {
  id: string;
  question: string;
  subtitle?: string;
  value: number;
  onChange: (n: number) => void;
  min: number;
  max: number;
  step: number;
  unit: string;
  presets: ReadonlyArray<NumberPreset>;
}

export interface StepCalculatorFlowProps {
  title: string;
  badge?: React.ReactNode;
  steps: ReadonlyArray<CalculatorStep>;
  ctaLabel?: string;
  renderResult: (actions: { editStep: (index: number) => void; restart: () => void }) => React.ReactNode;
}

export function StepCalculatorFlow({
  title,
  badge,
  steps,
  ctaLabel = 'احسب النتيجة',
  renderResult,
}: StepCalculatorFlowProps) {
  const [stepIdx, setStepIdx] = useState(0);
  const [showResult, setShowResult] = useState(false);

  const safeIdx = Math.min(stepIdx, Math.max(0, steps.length - 1));
  const current = steps[safeIdx];

  const editStep = (index: number) => {
    setStepIdx(Math.max(0, Math.min(steps.length - 1, index)));
    setShowResult(false);
  };

  const restart = () => {
    setStepIdx(0);
    setShowResult(false);
  };

  if (showResult) {
    return (
      <motion.div
        initial={{ opacity: 0, y: 12 }}
        animate={{ opacity: 1, y: 0 }}
        transition={{ duration: 0.24 }}
        className="max-w-2xl mx-auto rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-5 sm:p-8 shadow-sm min-w-0 flex flex-col gap-5"
      >
        <div className="flex flex-wrap items-center justify-between gap-3 pb-4 border-b border-[var(--border)]">
          <div className="flex flex-wrap items-center gap-2 min-w-0">
            <h2 className="text-lg sm:text-xl font-extrabold m-0">{title}</h2>
            {badge}
          </div>
          <button
            type="button"
            onClick={restart}
            className="inline-flex items-center gap-1.5 px-3.5 py-1.5 rounded-full border border-[var(--border-strong)] bg-[var(--bg)] text-[12.5px] font-bold text-[var(--ink)] hover:border-[var(--accent)] hover:text-[var(--accent)] cursor-pointer transition-colors"
          >
            <RotateCcw className="w-3.5 h-3.5" />
            <span>حسبة جديدة</span>
          </button>
        </div>

        <div className="min-w-0">{renderResult({ editStep, restart })}</div>

        {/* Interactive Summary Chips for instant single-step edits */}
        <div className="pt-4 border-t border-[var(--border)] min-w-0">
          <span className="block text-[11.5px] font-bold text-[var(--ink-muted)] mb-2">
            مدخلاتك (اضغط على أي بند لتعديله مباشرة):
          </span>
          <div className="flex flex-wrap gap-2">
            {steps.map((s, idx) => (
              <button
                key={s.id}
                type="button"
                onClick={() => editStep(idx)}
                className="inline-flex items-center gap-1.5 px-3 py-1.5 rounded-xl border border-[var(--border)] bg-[var(--bg)] hover:border-[var(--accent)] text-[12px] cursor-pointer transition-colors"
              >
                <span className="text-[var(--ink-secondary)]">{s.question}:</span>
                <strong className="num-ltr text-[var(--ink)]">
                  {s.value.toLocaleString('en-US')} {s.unit}
                </strong>
              </button>
            ))}
          </div>
        </div>
      </motion.div>
    );
  }

  return (
    <div className="max-w-2xl mx-auto rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-5 sm:p-8 shadow-sm min-w-0">
      <div className="flex flex-wrap items-center justify-between gap-2 mb-5">
        <div className="flex flex-wrap items-center gap-2 min-w-0">
          <h2 className="text-base sm:text-lg font-extrabold m-0">{title}</h2>
          {badge}
        </div>
        <span className="text-[12.5px] font-bold text-[var(--accent)] shrink-0">
          السؤال {safeIdx + 1} من {steps.length}
        </span>
      </div>

      <div className="h-2 rounded-full bg-[var(--surface-subtle)] overflow-hidden mb-6">
        <motion.div
          className="h-full bg-[var(--accent)] rounded-full"
          initial={false}
          animate={{ width: `${((safeIdx + 1) / steps.length) * 100}%` }}
          transition={{ duration: 0.25, ease: [0.2, 0.8, 0.2, 1] }}
        />
      </div>

      {current && (
        <AnimatePresence mode="wait">
          <motion.div
            key={current.id}
            initial={{ opacity: 0, y: 10 }}
            animate={{ opacity: 1, y: 0 }}
            exit={{ opacity: 0, y: -8 }}
            transition={{ duration: 0.18 }}
            className="min-w-0"
          >
            <h3 className="text-xl sm:text-2xl font-extrabold mb-1.5">{current.question}</h3>
            {current.subtitle && (
              <p className="text-[13.5px] text-[var(--ink-secondary)] mb-5 mt-0">{current.subtitle}</p>
            )}

            <SmartNumberPicker
              variant="wizard"
              value={current.value}
              onChange={current.onChange}
              min={current.min}
              max={current.max}
              step={current.step}
              unit={current.unit}
              presets={current.presets}
            />
          </motion.div>
        </AnimatePresence>
      )}

      <div className="mt-7 pt-5 border-t border-[var(--border)] flex items-center justify-between gap-3">
        <button
          type="button"
          disabled={safeIdx === 0}
          onClick={() => setStepIdx((i) => Math.max(0, i - 1))}
          className="inline-flex items-center gap-1.5 px-4 py-2.5 rounded-full border border-[var(--border-strong)] font-bold text-[13.5px] disabled:opacity-40 cursor-pointer"
        >
          <ArrowRight className="w-4 h-4" />
          <span>السابق</span>
        </button>

        {safeIdx < steps.length - 1 ? (
          <button
            type="button"
            onClick={() => setStepIdx((i) => Math.min(steps.length - 1, i + 1))}
            className="inline-flex items-center gap-1.5 px-6 py-2.5 rounded-full bg-[var(--accent)] text-[var(--accent-fg)] font-bold text-[14px] cursor-pointer"
          >
            <span>التالي</span>
            <ArrowLeft className="w-4 h-4" />
          </button>
        ) : (
          <button
            type="button"
            onClick={() => setShowResult(true)}
            className="inline-flex items-center gap-2 px-6 py-2.5 rounded-full bg-[var(--accent)] text-[var(--accent-fg)] font-bold text-[14px] cursor-pointer"
          >
            <CheckCircle2 className="w-4 h-4" />
            <span>{ctaLabel}</span>
          </button>
        )}
      </div>
    </div>
  );
}
