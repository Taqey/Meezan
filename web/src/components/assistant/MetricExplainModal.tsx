'use client';

import React, { useEffect } from 'react';
import Link from 'next/link';
import { BookOpen, Calculator, ExternalLink, Sparkles, X } from 'lucide-react';
import type { MetricExplanation } from '@/components/assistant/types';

interface MetricExplainModalProps {
  explanation: MetricExplanation | null;
  onClose: () => void;
}

export function MetricExplainModal({ explanation, onClose }: MetricExplainModalProps) {
  useEffect(() => {
    if (!explanation) return;
    const onKeyDown = (e: KeyboardEvent) => {
      if (e.key === 'Escape') onClose();
    };
    window.addEventListener('keydown', onKeyDown);
    return () => window.removeEventListener('keydown', onKeyDown);
  }, [explanation, onClose]);

  if (!explanation) return null;

  return (
    <div
      className="no-print fixed inset-0 z-50 bg-black/60 backdrop-blur-[2px] flex items-end sm:items-center justify-center p-0 sm:p-4"
      role="dialog"
      aria-modal="true"
      aria-labelledby="metric-explain-title"
      onClick={onClose}
    >
      <div
        className="w-full sm:max-w-xl max-h-[90vh] overflow-y-auto rounded-t-3xl sm:rounded-3xl bg-[var(--surface)] border border-[var(--border)] shadow-2xl p-5 sm:p-6 flex flex-col gap-4"
        onClick={(e) => e.stopPropagation()}
      >
        <div className="flex items-start justify-between gap-3 pb-3 border-b border-[var(--border)]">
          <div className="min-w-0">
            <span className="text-[11.5px] font-bold text-[var(--accent)] inline-flex items-center gap-1 mb-1">
              <Calculator className="w-3.5 h-3.5" />
              <span>كيف تم حساب هذا الرقم؟</span>
            </span>
            <h3 id="metric-explain-title" className="text-lg font-extrabold m-0 text-[var(--ink)]">
              {explanation.titleAr}
            </h3>
            <span className="num-ltr inline-block mt-1.5 px-2.5 py-0.5 rounded-full bg-[var(--accent-soft)] text-[var(--accent)] text-[12.5px] font-extrabold">
              {explanation.valueDisplay}
            </span>
          </div>

          <button
            type="button"
            onClick={onClose}
            aria-label="إغلاق النافذة"
            className="w-9 h-9 rounded-full border border-[var(--border)] bg-[var(--bg)] grid place-items-center cursor-pointer hover:border-[var(--accent)] shrink-0"
          >
            <X className="w-4 h-4" />
          </button>
        </div>

        <div className="p-3.5 rounded-2xl bg-[var(--bg)] border border-[var(--border)]">
          <strong className="block text-[12.5px] text-[var(--ink)] mb-1">لماذا هذا الرقم مهم؟</strong>
          <p className="text-[13px] text-[var(--ink-secondary)] leading-relaxed m-0">
            {explanation.whyItMattersAr}
          </p>
        </div>

        <div className="p-3.5 rounded-2xl bg-[var(--surface-subtle)] border border-[var(--border)]">
          <strong className="text-[12.5px] text-[var(--ink)] mb-1 flex items-center gap-1.5">
            <Sparkles className="w-3.5 h-3.5 text-[var(--accent)]" />
            <span>المعادلة والمنهجية</span>
          </strong>
          <p className="text-[13px] font-bold text-[var(--accent)] m-0 leading-relaxed">
            {explanation.formulaAr}
          </p>
        </div>

        <div className="p-3.5 rounded-2xl bg-[var(--accent-soft)]/50 border border-[var(--accent)]/30">
          <strong className="block text-[12.5px] text-[var(--ink)] mb-1">حسابك الشخصي بالأرقام</strong>
          <p className="text-[13px] text-[var(--ink)] leading-relaxed m-0">
            {explanation.userCalculationAr}
          </p>
        </div>

        <div className="pt-1">
          <strong className="text-[12.5px] text-[var(--ink-secondary)] mb-2 flex items-center gap-1.5">
            <BookOpen className="w-3.5 h-3.5 text-[var(--accent)]" />
            <span>المصادر والمراجع العلمية للتحقق</span>
          </strong>
          <div className="flex flex-wrap gap-2">
            {explanation.references.map((ref) =>
              ref.external ? (
                <a
                  key={ref.url}
                  href={ref.url}
                  target="_blank"
                  rel="noopener noreferrer"
                  className="no-underline inline-flex items-center gap-1.5 px-3 py-1.5 rounded-xl bg-[var(--bg)] border border-[var(--border)] hover:border-[var(--accent)] text-[12px] font-bold text-[var(--ink)] transition-colors"
                >
                  <span>{ref.label}</span>
                  <ExternalLink className="w-3.5 h-3.5 text-[var(--accent)]" />
                </a>
              ) : (
                <Link
                  key={ref.url}
                  href={ref.url}
                  onClick={onClose}
                  className="no-underline inline-flex items-center gap-1.5 px-3 py-1.5 rounded-xl bg-[var(--bg)] border border-[var(--border)] hover:border-[var(--accent)] text-[12px] font-bold text-[var(--accent)] transition-colors"
                >
                  <span>{ref.label}</span>
                </Link>
              )
            )}
          </div>
        </div>
      </div>
    </div>
  );
}
