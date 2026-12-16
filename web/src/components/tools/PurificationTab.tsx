'use client';

import React, { useState } from 'react';
import { Check, Minus } from 'lucide-react';
import {
  FAISAL_SUB_ROW,
  PURIFICATION_APPROACHES,
  computePurificationByApproach,
  type PurificationApproachId,
} from '@/lib/shariah-data';

export function PurificationTab() {
  const [approach, setApproach] = useState<PurificationApproachId>('dividends-only');
  const [shares, setShares] = useState(1000);
  const [dividend, setDividend] = useState(2.5);
  const [capitalGain, setCapitalGain] = useState(0);
  const [impurePct, setImpurePct] = useState(2.4);
  const [annualImpurePerShare, setAnnualImpurePerShare] = useState(0.15);
  const [holdingDays, setHoldingDays] = useState(365);

  const result = computePurificationByApproach({
    approach,
    shares,
    dividendPerShare: dividend,
    capitalGain,
    impurePct,
    annualImpurePerShare,
    holdingDays,
  });

  const activeApproachMeta =
    PURIFICATION_APPROACHES.find((a) => a.id === approach) ?? PURIFICATION_APPROACHES[0];

  return (
        <div className="flex flex-col gap-6">
          {/* Approach Selector */}
          <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-5">
            <div className="flex flex-wrap items-center justify-between gap-3 mb-3">
              <div>
                <h2 className="text-[15px] font-extrabold m-0">اختر منهج حساب التطهير</h2>
                <p className="text-[12.5px] text-[var(--ink-muted)] m-0 mt-0.5">
                  {activeApproachMeta.summaryAr}
                </p>
              </div>
              <div className="inline-flex flex-wrap gap-1.5 p-1 rounded-2xl bg-[var(--bg)] border border-[var(--border)]">
                {PURIFICATION_APPROACHES.map((item) => (
                  <button
                    key={item.id}
                    type="button"
                    onClick={() => setApproach(item.id)}
                    className={`px-3.5 py-1.5 rounded-xl text-[12.5px] font-bold cursor-pointer ${
                      approach === item.id
                        ? 'bg-[var(--accent)] text-[var(--accent-fg)]'
                        : 'text-[var(--ink-secondary)]'
                    }`}
                  >
                    {item.shortLabel}
                  </button>
                ))}
              </div>
            </div>
          </div>

          {/* Calculator Grid */}
          <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
            <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6 flex flex-col gap-4">
              <h2 className="text-lg font-extrabold m-0">بيانات التوزيع أو الحيازة</h2>

              <div>
                <label className="block text-[13px] font-bold mb-1">عدد الأسهم / الوثائق</label>
                <input
                  type="number"
                  min={0}
                  value={shares}
                  onChange={(e) => setShares(Number(e.target.value || 0))}
                  className="num-ltr w-full px-3.5 py-2.5 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)] font-bold"
                />
              </div>

              {approach !== 'ownership' ? (
                <>
                  <div>
                    <label className="block text-[13px] font-bold mb-1">التوزيع النقدي للسهم (ج.م)</label>
                    <input
                      type="number"
                      min={0}
                      step="0.1"
                      value={dividend}
                      onChange={(e) => setDividend(Number(e.target.value || 0))}
                      className="num-ltr w-full px-3.5 py-2.5 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)] font-bold"
                    />
                  </div>

                  {approach === 'received-profits' && (
                    <div>
                      <label className="block text-[13px] font-bold mb-1">الربح الرأسمالي المحقق عند البيع (ج.م)</label>
                      <input
                        type="number"
                        min={0}
                        step="50"
                        value={capitalGain}
                        onChange={(e) => setCapitalGain(Number(e.target.value || 0))}
                        className="num-ltr w-full px-3.5 py-2.5 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)] font-bold"
                      />
                    </div>
                  )}

                  <div>
                    <label className="block text-[13px] font-bold mb-1">نسبة التطهير / الإيراد المختلط (%)</label>
                    <input
                      type="number"
                      min={0}
                      max={100}
                      step="0.1"
                      value={impurePct}
                      onChange={(e) => setImpurePct(Number(e.target.value || 0))}
                      className="num-ltr w-full px-3.5 py-2.5 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)] font-bold"
                    />
                  </div>
                </>
              ) : (
                <>
                  <div>
                    <label className="block text-[13px] font-bold mb-1">نصيب السهم السنوي من الإيراد المحظور (ج.م)</label>
                    <input
                      type="number"
                      min={0}
                      step="0.01"
                      value={annualImpurePerShare}
                      onChange={(e) => setAnnualImpurePerShare(Number(e.target.value || 0))}
                      className="num-ltr w-full px-3.5 py-2.5 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)] font-bold"
                    />
                  </div>
                  <div>
                    <label className="block text-[13px] font-bold mb-1">عدد أيام الحيازة خلال السنة (1 – 365)</label>
                    <input
                      type="number"
                      min={1}
                      max={365}
                      value={holdingDays}
                      onChange={(e) => setHoldingDays(Number(e.target.value || 0))}
                      className="num-ltr w-full px-3.5 py-2.5 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)] font-bold"
                    />
                  </div>
                </>
              )}
            </div>

            <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6 flex flex-col justify-center">
              <span className="text-[13px] font-bold text-[var(--accent)]">المبلغ الواجب إخراجه للتطهير</span>
              <div className="num-ltr text-4xl font-extrabold text-[var(--accent)] my-2">
                {result.purificationAmount.toLocaleString('en-US', { minimumFractionDigits: 2 })} EGP
              </div>
              <p className="text-[12.5px] text-[var(--ink-muted)] m-0 mb-3">
                المعادلة: {result.formulaLabel}
              </p>

              {approach !== 'ownership' ? (
                <div className="mt-2 pt-4 border-t border-[var(--border)] flex flex-col gap-2 text-[14px]">
                  <div className="flex justify-between">
                    <span>إجمالي التوزيعات النقدية</span>
                    <strong className="num-ltr">{result.grossDividends.toLocaleString('en-US', { minimumFractionDigits: 2 })} EGP</strong>
                  </div>
                  {approach === 'received-profits' && (
                    <div className="flex justify-between">
                      <span>الوعاء الخاضع للتطهير (توزيعات + ربح رأسمالي)</span>
                      <strong className="num-ltr">{result.totalBase.toLocaleString('en-US', { minimumFractionDigits: 2 })} EGP</strong>
                    </div>
                  )}
                  <div className="flex justify-between">
                    <span>الصافي الحلال لك</span>
                    <strong className="num-ltr text-[var(--good)]">{result.netHalal.toLocaleString('en-US', { minimumFractionDigits: 2 })} EGP</strong>
                  </div>
                </div>
              ) : (
                <div className="mt-2 pt-4 border-t border-[var(--border)] text-[13px] text-[var(--ink-secondary)]">
                  يُخرج هذا المبلغ عن فترة حيازة <strong className="num-ltr">{Math.min(365, Math.max(0, holdingDays))}</strong> يوماً لعدد <strong className="num-ltr">{shares.toLocaleString('en-US')}</strong> سهم بغض النظر عن الربح أو الخسارة.
                </div>
              )}
            </div>
          </div>

          {/* Purification Approaches Comparison Table */}
          <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6">
            <h2 className="text-lg font-extrabold m-0 mb-1">مقارنة مناهج التطهير المعتمدة</h2>
            <p className="text-[13px] text-[var(--ink-muted)] m-0 mb-4">
              اضغط على أي منهج لتطبيقه مباشرة في الحاسبة أعلاه.
            </p>
            <div className="overflow-x-auto">
              <table className="w-full border-collapse text-[13.5px]">
                <thead>
                  <tr className="bg-[var(--surface-subtle)] border-b border-[var(--border)] text-[12px] text-[var(--ink-muted)]">
                    <th className="py-3 px-4 text-start">المنهج</th>
                    <th className="py-3 px-4 text-start">الجهات المعتمدة</th>
                    <th className="py-3 px-4 text-center">يشمل التوزيعات</th>
                    <th className="py-3 px-4 text-center">يشمل الربح الرأسمالي</th>
                    <th className="py-3 px-4 text-start">المعادلة</th>
                  </tr>
                </thead>
                <tbody>
                  {PURIFICATION_APPROACHES.map((row) => (
                    <tr
                      key={row.id}
                      onClick={() => setApproach(row.id)}
                      className={`border-b border-[var(--border)] cursor-pointer transition-colors ${
                        approach === row.id ? 'bg-[var(--accent-soft)]' : 'hover:bg-[var(--bg)]'
                      }`}
                    >
                      <td className="py-3 px-4 font-extrabold">{row.titleAr}</td>
                      <td className="py-3 px-4 text-[var(--ink-secondary)]">{row.bodies.join(' · ')}</td>
                      <td className="py-3 px-4 text-center">
                        {row.includesDividends ? (
                          <Check className="w-4 h-4 text-[var(--good)] inline" />
                        ) : (
                          <Minus className="w-4 h-4 text-[var(--ink-muted)] inline" />
                        )}
                      </td>
                      <td className="py-3 px-4 text-center">
                        {row.includesCapitalGain ? (
                          <Check className="w-4 h-4 text-[var(--good)] inline" />
                        ) : (
                          <Minus className="w-4 h-4 text-[var(--ink-muted)] inline" />
                        )}
                      </td>
                      <td className="py-3 px-4 text-[12.5px] text-[var(--ink-secondary)]">{row.formulaAr}</td>
                    </tr>
                  ))}
                  <tr className="border-b-0 bg-[var(--bg)]/60">
                    <td className="py-3 px-4 font-extrabold">{FAISAL_SUB_ROW.titleAr}</td>
                    <td className="py-3 px-4 text-[var(--ink-secondary)]">{FAISAL_SUB_ROW.bodies.join(' · ')}</td>
                    <td className="py-3 px-4 text-center">
                      <Check className="w-4 h-4 text-[var(--good)] inline" />
                    </td>
                    <td className="py-3 px-4 text-center">
                      <Check className="w-4 h-4 text-[var(--good)] inline" />
                    </td>
                    <td className="py-3 px-4 text-[12.5px] text-[var(--ink-secondary)]">{FAISAL_SUB_ROW.formulaAr}</td>
                  </tr>
                </tbody>
              </table>
            </div>
          </div>
        </div>
  );
}
