'use client';

import React from 'react';
import Link from 'next/link';
import { ShieldCheck } from 'lucide-react';
import { SHARIAH_STANDARDS } from '@/lib/shariah-data';
import {
  SOURCE_LABELS_AR,
  statusLabelAr,
  type ShariahMetricsData,
  type ShariahOpinionItem,
} from '@/lib/stock-pivot';

interface StockShariahPanelProps {
  isShariahBoardFrozen: boolean;
  isActivityHaram: boolean;
  activityTypeLabel: string | null | undefined;
  isExplicitNonCompliant: boolean;
  opinions: ShariahOpinionItem[];
  metrics: ShariahMetricsData | null | undefined;
  haramRevenuePct: number | null | undefined;
  debtRatioPct: number | null | undefined;
}

export function StockShariahPanel({
  isShariahBoardFrozen,
  isActivityHaram,
  activityTypeLabel,
  isExplicitNonCompliant,
  opinions,
  metrics,
  haramRevenuePct,
  debtRatioPct,
}: StockShariahPanelProps) {
  return (
    <div className="p-4 border-t border-[var(--border)] bg-[var(--surface)]/60 flex flex-col gap-3.5 text-[12.5px]">
      {isShariahBoardFrozen ? (
        <div className="p-3.5 rounded-xl bg-[var(--good-soft)] border border-[var(--good)]/30 text-[var(--good)]">
          <strong className="block text-[13px] mb-1">يوجد لجنة شرعية</strong>
          <span>السهم متوافق شرعياً لوجود هيئة/لجنة رقابة شرعية معتمدة لدى المؤسسة.</span>
        </div>
      ) : isActivityHaram ? (
        <div className="p-3.5 rounded-xl bg-[var(--bad-soft)] border border-[var(--bad)]/30 text-[var(--bad)]">
          <strong className="block text-[13px] mb-1">سبب عدم التوافق: النشاط الأساسي غير متوافق شرعياً</strong>
          <span>نوع النشاط: {activityTypeLabel}</span>
        </div>
      ) : (
        <>
          {isExplicitNonCompliant && (
            <div className="p-3 rounded-xl bg-[var(--bad-soft)] border border-[var(--bad)]/30 text-[var(--bad)] font-bold">
              سبب عدم التوافق: تجاوز في حدود المعايير المالية الشرعية
            </div>
          )}

          {opinions.length > 0 && (
            <div>
              <div className="flex items-center gap-1.5 font-extrabold mb-2 text-[var(--ink)]">
                <ShieldCheck className="w-4 h-4 text-[var(--accent)]" />
                <span>آراء الجهات الشرعية</span>
              </div>
              <div className="flex flex-col gap-1.5">
                {opinions.map((op, i) => {
                  const st = statusLabelAr(op.status);
                  const srcName = SOURCE_LABELS_AR[op.sourceKeyName || ''] || op.sourceKeyName;
                  const badgeCls =
                    st.tone === 'good'
                      ? 'bg-[var(--good-soft)] text-[var(--good)]'
                      : st.tone === 'bad'
                        ? 'bg-[var(--bad-soft)] text-[var(--bad)]'
                        : st.tone === 'warn'
                          ? 'bg-[var(--gold)]/15 text-[var(--gold)]'
                          : 'bg-[var(--surface-subtle)] text-[var(--ink-muted)]';

                  return (
                    <div key={op.id ?? i} className="p-2.5 rounded-lg bg-[var(--bg)] border border-[var(--border)]">
                      <div className="flex items-center justify-between gap-2">
                        <strong className="text-[12.5px]">{srcName}</strong>
                        <span className={`px-2 py-0.5 rounded-full text-[11px] font-bold ${badgeCls}`}>
                          {st.text}
                        </span>
                      </div>
                      {op.note && (
                        <p className="text-[11.5px] text-[var(--ink-muted)] m-0 mt-1">{op.note}</p>
                      )}
                    </div>
                  );
                })}
              </div>
            </div>
          )}

          {metrics && (
            <div>
              <strong className="block mb-2 text-[var(--ink)]">النسب والمؤشرات الشرعية الكمية وتقييم الهيئات الـ 5</strong>
              <div className="grid grid-cols-2 gap-2 mb-2.5">
                <div className="p-2 rounded-lg bg-[var(--bg)] border border-[var(--border)] flex justify-between">
                  <span className="text-[var(--ink-muted)]">الإيرادات المحرمة</span>
                  <strong className="num-ltr">
                    {haramRevenuePct != null ? `${haramRevenuePct.toFixed(2)}%` : '—'}
                  </strong>
                </div>
                <div className="p-2 rounded-lg bg-[var(--bg)] border border-[var(--border)] flex justify-between">
                  <span className="text-[var(--ink-muted)]">الديون الربوية</span>
                  <strong className="num-ltr">
                    {debtRatioPct != null ? `${debtRatioPct.toFixed(2)}%` : '—'}
                  </strong>
                </div>
              </div>
              {(haramRevenuePct != null || debtRatioPct != null) && (
                <div className="flex flex-wrap gap-1.5">
                  {SHARIAH_STANDARDS.map((std) => {
                    const revOk = haramRevenuePct == null || haramRevenuePct <= std.prohibitedRevenueMax;
                    const debtOk = debtRatioPct == null || debtRatioPct <= std.debtMax;
                    const passed = revOk && debtOk;
                    return (
                      <span
                        key={std.id}
                        className={`px-2 py-0.5 rounded-full text-[11px] font-bold ${
                          passed
                            ? 'bg-[var(--good-soft)] text-[var(--good)]'
                            : 'bg-[var(--bad-soft)] text-[var(--bad)]'
                        }`}
                      >
                        {std.nameEn}: {passed ? 'متوافق' : 'تجاوز الحد'}
                      </span>
                    );
                  })}
                </div>
              )}
            </div>
          )}
        </>
      )}

      <Link href="/tools" className="text-[12px] font-bold text-[var(--accent)] no-underline hover:underline">
        فتح حاسبة التطهير وجدول المعايير الشرعية ←
      </Link>
    </div>
  );
}
