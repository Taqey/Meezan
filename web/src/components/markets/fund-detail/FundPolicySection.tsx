'use client';

import React from 'react';
import type {
  AllocationScenarioSlice,
  AllocationScenarios,
  ParsedFundDescription,
} from '@/lib/fund-description';

interface FundPolicySectionProps {
  parsedDesc: ParsedFundDescription;
  scenarios: AllocationScenarios;
  activeSlices: AllocationScenarioSlice[];
  allocMode: 'normal' | 'defensive';
  onAllocModeChange: (mode: 'normal' | 'defensive') => void;
}

export function FundPolicySection({
  parsedDesc,
  scenarios,
  activeSlices,
  allocMode,
  onAllocModeChange,
}: FundPolicySectionProps) {
  const visibleSlices = activeSlices.filter((s) => s.pct > 0);
  const modeLabel = allocMode === 'defensive' && scenarios.isFlexible ? 'توزيع التقلبات' : 'الوضع الطبيعي';
  const liveBannerText = scenarios.isFlexible
    ? allocMode === 'defensive'
      ? `وضع تقلبات السوق مفعل الآن: ${visibleSlices.map((s) => `${s.label} ${s.pct}%`).join(' • ')}`
      : `الوضع الطبيعي مفعل الآن: ${visibleSlices.map((s) => `${s.label} ${s.pct}%`).join(' • ')}`
    : null;

  return (
    <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6 sm:p-8 shadow-sm flex flex-col gap-6">
      {parsedDesc.allocations.length > 0 && (
        <div>
          <div className="flex flex-wrap items-start justify-between gap-3 mb-3">
            <div>
              <h2 className="text-lg font-extrabold m-0 mb-1">حدود التوزيع الاستثماري</h2>
              <p className="text-[13px] text-[var(--ink-muted)] m-0">
                {scenarios.isFlexible && allocMode === 'defensive'
                  ? 'التوزيع الدفاعي المتوقع عند تقلبات السوق ضمن حدود نشرة الاكتتاب.'
                  : 'التوزيع المستهدف لأصول الصندوق وفق نشرة الاكتتاب والسياسة الاستثمارية.'}
              </p>
            </div>

            {scenarios.isFlexible && (
              <div className="inline-flex rounded-xl bg-[var(--surface-subtle)] p-1 gap-1 border border-[var(--border)]">
                <button
                  type="button"
                  onClick={() => onAllocModeChange('normal')}
                  className={`px-3 py-1.5 rounded-lg text-[12px] font-bold cursor-pointer border-0 transition-colors ${
                    allocMode === 'normal'
                      ? 'bg-[var(--accent)] text-[var(--accent-fg)] shadow-sm'
                      : 'bg-transparent text-[var(--ink-secondary)] hover:text-[var(--ink)]'
                  }`}
                >
                  الوضع الطبيعي
                </button>
                <button
                  type="button"
                  onClick={() => onAllocModeChange('defensive')}
                  className={`px-3 py-1.5 rounded-lg text-[12px] font-bold cursor-pointer border-0 transition-colors ${
                    allocMode === 'defensive'
                      ? 'bg-[var(--accent)] text-[var(--accent-fg)] shadow-sm'
                      : 'bg-transparent text-[var(--ink-secondary)] hover:text-[var(--ink)]'
                  }`}
                >
                  عند تقلبات السوق
                </button>
              </div>
            )}
          </div>

          {liveBannerText && (
            <div className="mb-4 px-4 py-2.5 rounded-2xl bg-[var(--accent-soft)] border border-[var(--border)] text-[12.5px] font-semibold text-[var(--ink-secondary)] leading-relaxed">
              {liveBannerText}
            </div>
          )}

          <div className="flex flex-wrap items-center gap-2 mb-3">
            {visibleSlices.map((slice, idx) => (
              <div
                key={`leg-${slice.label}-${idx}`}
                className="inline-flex items-center gap-2 px-3 py-1 rounded-full bg-[var(--bg)] border border-[var(--border)] text-[12px]"
              >
                <span className="w-2.5 h-2.5 rounded-full shrink-0" style={{ backgroundColor: slice.color }} />
                <span className="font-semibold text-[var(--ink-secondary)]">{slice.label}</span>
                <strong className="num-ltr font-extrabold text-[var(--ink)]">{slice.pct}%</strong>
              </div>
            ))}
          </div>

          <div className="flex h-3.5 rounded-full overflow-hidden bg-[var(--surface-subtle)] border border-[var(--border)]">
            {visibleSlices.map((slice, idx) => (
              <div
                key={`${slice.label}-${idx}`}
                style={{
                  width: `${slice.pct}%`,
                  backgroundColor: slice.color,
                }}
                className="h-full transition-all duration-500 border-e border-[var(--surface)]/80 last:border-e-0"
                title={`${slice.label}: ${slice.pct}% (${slice.officialLimit})`}
              />
            ))}
          </div>
          <div className="flex justify-between text-[11px] text-[var(--ink-muted)] num-ltr px-0.5 mt-1.5 mb-5">
            <span>0%</span>
            <span>25%</span>
            <span>50%</span>
            <span>75%</span>
            <span>100%</span>
          </div>

          <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-3">
            {visibleSlices.map((slice, idx) => (
              <div key={`${slice.label}-${idx}`} className="p-4 rounded-2xl bg-[var(--bg)] border border-[var(--border)] flex flex-col gap-2.5">
                <div className="flex items-center justify-between gap-2">
                  <div className="flex items-center gap-2 min-w-0">
                    <span className="w-2.5 h-2.5 rounded-full shrink-0" style={{ backgroundColor: slice.color }} />
                    <strong className="text-[13.5px] leading-snug">{slice.label}</strong>
                  </div>
                  <span className="num-ltr text-[13px] font-extrabold text-[var(--accent)] shrink-0">
                    {slice.pct}%
                  </span>
                </div>

                <div className="relative h-1.5 rounded-full bg-[var(--surface-subtle)] overflow-hidden">
                  <div
                    className="h-full rounded-full transition-all duration-500"
                    style={{
                      width: `${slice.pct}%`,
                      backgroundColor: slice.color,
                    }}
                  />
                </div>

                {slice.mergedDetails ? (
                  <div className="flex flex-col gap-1 text-[11.5px] text-[var(--ink-muted)]">
                    <span>{modeLabel}: <strong className="num-ltr text-[var(--ink)]">{slice.pct}%</strong> موزعة بين:</span>
                    {slice.mergedDetails.map((d, di) => (
                      <div key={di} className="flex items-center justify-between gap-2">
                        <span className="truncate">• {d.label}</span>
                        <strong className="num-ltr text-[var(--ink-secondary)] shrink-0">{d.officialLimit}</strong>
                      </div>
                    ))}
                  </div>
                ) : (
                  <>
                    <div className="flex items-center justify-between gap-2 text-[11.5px] text-[var(--ink-muted)]">
                      <span>{modeLabel}: <strong className="num-ltr text-[var(--ink)]">{slice.pct}%</strong></span>
                      <span>حد النشرة: <strong className="num-ltr text-[var(--ink-secondary)]">{slice.officialLimit}</strong></span>
                    </div>
                    {slice.note && <p className="text-[11.5px] text-[var(--ink-muted)] m-0">{slice.note}</p>}
                  </>
                )}
              </div>
            ))}
          </div>
        </div>
      )}

      {parsedDesc.introParagraphs.length > 0 && (
        <div className={parsedDesc.allocations.length > 0 ? 'pt-5 border-t border-[var(--border)]' : ''}>
          <h2 className="text-lg font-extrabold m-0 mb-2.5">نبذة عن الصندوق والسياسة الاستثمارية</h2>
          <div className="flex flex-col gap-2.5 text-[14.5px] text-[var(--ink-secondary)] leading-relaxed">
            {parsedDesc.introParagraphs.map((p, idx) => (
              <p key={idx} className="m-0">{p}</p>
            ))}
          </div>
        </div>
      )}

      {parsedDesc.otherBullets.length > 0 && (
        <div className="pt-5 border-t border-[var(--border)]">
          <h3 className="text-[15.5px] font-extrabold m-0 mb-2">ضوابط وتفاصيل إضافية</h3>
          <ul className="space-y-1.5 pr-5 text-[13.5px] text-[var(--ink-secondary)] m-0">
            {parsedDesc.otherBullets.map((b, i) => (
              <li key={i}>{b}</li>
            ))}
          </ul>
        </div>
      )}
    </div>
  );
}
