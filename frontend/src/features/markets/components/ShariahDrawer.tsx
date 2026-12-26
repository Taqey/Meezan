'use client';

import React from 'react';
import { X } from 'lucide-react';
import type { ShariahReportDto } from '@meezan/core/contracts/market/ShariahReportDto';
import type { ShariahState } from '@meezan/core/contracts/market/ShariahState';
import { Num } from '@/components/ui/Num';
import { Spinner } from '@/components/ui/Spinner';
import { formatPrice } from '../lib/formatMarketNumber';

export interface ShariahDrawerProps {
  open: boolean;
  onClose: () => void;
  stockName: string;
  ticker: string;
  state: ShariahState;
  hasBoard?: boolean;
  report: ShariahReportDto | null;
  loading: boolean;
}

const STATE_LABEL: Record<ShariahState, string> = {
  compliant: 'متوافق مع الضوابط الشرعية',
  nonCompliant: 'غير متوافق شرعياً',
  unknown: 'لا يوجد حكم شرعي كافٍ',
};

const STANDARD_NAME: Record<string, string> = {
  egx33: 'مؤشر EGX 33',
  dfm: 'معيار سوق دبي DFM',
  aaoifi: 'معيار AAOIFI',
  sp: 'معيار S&P الشريعة',
  klsi: 'معيار KLSI',
  scholars: 'اجتهادات فردية',
};

export function ShariahDrawer({
  open,
  onClose,
  stockName,
  ticker,
  state,
  hasBoard,
  report,
  loading,
}: ShariahDrawerProps) {
  if (!open) return null;

  return (
    <div
      className="fixed inset-0 z-50 flex items-end justify-center bg-[#06150F]/55 sm:items-center sm:p-4"
      role="dialog"
      aria-modal="true"
      aria-label={`التقرير الشرعي لسهم ${stockName}`}
      onClick={onClose}
    >
      <div
        className="max-h-[88vh] w-full max-w-2xl overflow-y-auto rounded-t-[32px] bg-white p-6 sm:rounded-[32px] sm:p-8"
        onClick={(e) => e.stopPropagation()}
      >
        <div className="flex items-start justify-between gap-4 border-b border-[#C4D3CB]/70 pb-4">
          <div>
            <p className="text-[13px] font-semibold text-[#0A6B4C]">التقرير الشرعي</p>
            <h2 className="mt-1 font-heading text-[22px] font-semibold text-[#06150F]">
              {stockName} (<Num>{ticker}</Num>)
            </h2>
          </div>
          <button
            type="button"
            onClick={onClose}
            aria-label="إغلاق التقرير الشرعي"
            className="inline-flex h-11 w-11 items-center justify-center rounded-full bg-[#EFF5F1] text-[#06150F] hover:bg-[#E2ECE6]"
          >
            <X size={20} />
          </button>
        </div>

        <div className="mt-5 space-y-6">
          <div
            className={`rounded-[22px] p-5 ${
              state === 'compliant'
                ? 'bg-[#E6F7F0] text-[#06281E]'
                : state === 'nonCompliant'
                  ? 'bg-[#FFEBE8] text-[#7F1D1D]'
                  : 'bg-[#EFF5F1] text-[#06150F]'
            }`}
          >
            <p className="font-heading text-[18px] font-semibold">{STATE_LABEL[state]}</p>
            {hasBoard || report?.hasBoard ? (
              <p className="mt-2 text-[15px] leading-relaxed">
                هذه المؤسسة لديها هيئة رقابة شرعية مستقلة خاصة بها، لذا تُصنّف متوافقة دون الحاجة
                لفحص نسب الميزانية التقليدية.
              </p>
            ) : report?.decidedBy && report.decidedBy.length > 0 ? (
              <p className="mt-2 text-[14px]">
                بناءً على: <span className="font-semibold">{report.decidedBy.join(' · ')}</span>
              </p>
            ) : null}
          </div>

          {!hasBoard && loading && (
            <div className="flex items-center justify-center gap-3 py-8">
              <Spinner size={24} />
              <span className="text-[15px] text-[#06150F]/70">جاري تحميل تفاصيل المصادر...</span>
            </div>
          )}

          {!hasBoard && !loading && report && !report.hasBoard && (
            <>
              {(report.prohibitedIncome !== undefined || report.interestDebt !== undefined) && (
                <div className="grid gap-3 sm:grid-cols-2">
                  <div className="rounded-[20px] bg-[#EFF5F1] p-4">
                    <span className="block text-[13px] text-[#06150F]/65">
                      نسبة الإيرادات غير المتوافقة
                    </span>
                    <Num className="mt-1 block font-heading text-[22px] font-semibold text-[#06150F]">
                      {report.prohibitedIncome !== undefined
                        ? `${formatPrice(report.prohibitedIncome, 2)}%`
                        : '—'}
                    </Num>
                  </div>
                  <div className="rounded-[20px] bg-[#EFF5F1] p-4">
                    <span className="block text-[13px] text-[#06150F]/65">
                      نسبة الديون الربوية
                    </span>
                    <Num className="mt-1 block font-heading text-[22px] font-semibold text-[#06150F]">
                      {report.interestDebt !== undefined
                        ? `${formatPrice(report.interestDebt, 2)}%`
                        : '—'}
                    </Num>
                  </div>
                </div>
              )}

              {report.standards.length > 0 && (
                <div>
                  <h3 className="mb-3 font-heading text-[16px] font-semibold text-[#06150F]">
                    المعايير الشرعية العالمية والمحلية
                  </h3>
                  <div className="divide-y divide-[#C4D3CB]/60 overflow-hidden rounded-[20px] border border-[#C4D3CB]/80">
                    {report.standards.map((std) => (
                      <div
                        key={std.key}
                        className="flex items-center justify-between gap-3 px-4 py-3 text-[15px]"
                      >
                        <div>
                          <p className="font-semibold text-[#06150F]">
                            {STANDARD_NAME[std.key.toLowerCase()] ?? std.key}
                          </p>
                          {(std.maxIncome !== undefined || std.maxDebt !== undefined) && (
                            <p className="text-[12px] text-[#06150F]/55">
                              الحد الأقصى: إيراد <Num>{std.maxIncome ?? '—'}%</Num> · ديون{' '}
                              <Num>{std.maxDebt ?? '—'}%</Num>
                            </p>
                          )}
                        </div>
                        <span
                          className={`rounded-full px-3 py-1 text-[13px] font-semibold ${
                            std.result === 'pass'
                              ? 'bg-[#E6F7F0] text-[#0A6B4C]'
                              : std.result === 'fail'
                                ? 'bg-[#FFEBE8] text-[#D93829]'
                                : 'bg-[#EFF5F1] text-[#06150F]/60'
                          }`}
                        >
                          {std.result === 'pass'
                            ? 'متوافق'
                            : std.result === 'fail'
                              ? 'غير متوافق'
                              : 'بيانات غير مكتملة'}
                        </span>
                      </div>
                    ))}
                  </div>
                </div>
              )}

              {report.opinions.length > 0 && (
                <div>
                  <h3 className="mb-3 font-heading text-[16px] font-semibold text-[#06150F]">
                    آراء المصادر الموثوقة
                  </h3>
                  <ul className="space-y-2.5">
                    {report.opinions.map((op, idx) => (
                      <li
                        key={`${op.source}-${idx}`}
                        className="rounded-[18px] border border-[#C4D3CB]/70 bg-[#EFF5F1]/50 px-4 py-3"
                      >
                        <div className="flex items-center justify-between gap-2">
                          <span className="font-semibold text-[#06150F]">{op.source}</span>
                          <span className="text-[13px] font-semibold text-[#0A6B4C]">
                            {op.state === 'compliant'
                              ? 'متوافق'
                              : op.state === 'nonCompliant'
                                ? 'غير متوافق'
                                : op.state === 'mixed'
                                  ? 'مختلط'
                                  : 'غير محدد'}
                          </span>
                        </div>
                        {op.note && (
                          <p className="mt-1 text-[13px] text-[#06150F]/70">{op.note}</p>
                        )}
                      </li>
                    ))}
                  </ul>
                </div>
              )}
            </>
          )}

          <p className="text-[13px] leading-relaxed text-[#06150F]/60">
            هذه البيانات لأغراض التحليل والفرز فقط وليست فتوى شرعية شخصية أو توصية استثمارية.
          </p>
        </div>
      </div>
    </div>
  );
}
