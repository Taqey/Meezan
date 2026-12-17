'use client';

import { Copy, Download } from 'lucide-react';
import type { OptimizationResult } from '@/lib/portfolio-optimizer';

const COLORS = ['#10b981', '#38bdf8', '#d4a14a', '#8b5cf6', '#f43f5e', '#14b8a6', '#f97316'];

interface OptimizerResultsViewProps {
  result: OptimizationResult;
  modelType: 'SIM' | 'CCM';
  budgetEgp: number;
  copied: boolean;
  onSwitchModel: (model: 'SIM' | 'CCM') => void;
  onCopySummary: () => void;
  onExportCsv: () => void;
}

export function OptimizerResultsView({
  result,
  modelType,
  budgetEgp,
  copied,
  onSwitchModel,
  onCopySummary,
  onExportCsv,
}: OptimizerResultsViewProps) {
  return (
    <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6 shadow-sm">
      <div className="flex flex-wrap items-center justify-between gap-4 mb-5">
        <div>
          <h2 className="text-xl font-extrabold m-0">
            توزيع المحفظة المثلى ({result.model === 'SIM' ? 'المؤشر المنفرد SIM' : 'الارتباط الثابت CCM'})
          </h2>
          <span className="text-[12.5px] text-[var(--ink-muted)]">
            محسوبة على <strong className="num-ltr">{result.observations}</strong> فترة مشتركة
          </span>
        </div>

        <div className="flex flex-wrap items-center gap-2">
          <div className="inline-flex p-1 rounded-full bg-[var(--bg)] border border-[var(--border)]">
            {(['SIM', 'CCM'] as const).map((m) => (
              <button
                key={m}
                type="button"
                onClick={() => onSwitchModel(m)}
                className={`px-3.5 py-1 rounded-full text-[12px] font-bold cursor-pointer ${
                  modelType === m ? 'bg-[var(--accent)] text-[var(--accent-fg)]' : 'text-[var(--ink-secondary)]'
                }`}
              >
                {m === 'SIM' ? 'المؤشر المنفرد (SIM)' : 'الارتباط الثابت (CCM)'}
              </button>
            ))}
          </div>

          <button type="button" onClick={onCopySummary} className="inline-flex items-center gap-1.5 px-3.5 py-2 rounded-full border border-[var(--border-strong)] text-[12.5px] font-bold cursor-pointer">
            <Copy className="w-3.5 h-3.5" />
            <span>{copied ? 'تم النسخ ✓' : 'نسخ النسب'}</span>
          </button>
          <button type="button" onClick={onExportCsv} className="inline-flex items-center gap-1.5 px-3.5 py-2 rounded-full bg-[var(--accent)] text-[var(--accent-fg)] text-[12.5px] font-bold cursor-pointer">
            <Download className="w-3.5 h-3.5" />
            <span>تصدير CSV</span>
          </button>
        </div>
      </div>

      <div className="grid grid-cols-3 gap-3 mb-5">
        <div className="p-3.5 rounded-2xl bg-[var(--bg)] border border-[var(--border)]">
          <span className="block text-[11.5px] text-[var(--ink-muted)]">العائد السنوي المتوقع</span>
          <strong className="num-ltr text-lg font-extrabold text-[var(--good)]">{result.portfolioReturnPct}%</strong>
        </div>
        <div className="p-3.5 rounded-2xl bg-[var(--bg)] border border-[var(--border)]">
          <span className="block text-[11.5px] text-[var(--ink-muted)]">المخاطرة السنوية (σ)</span>
          <strong className="num-ltr text-lg font-extrabold">{result.portfolioVolatilityPct}%</strong>
        </div>
        <div className="p-3.5 rounded-2xl bg-[var(--bg)] border border-[var(--border)]">
          <span className="block text-[11.5px] text-[var(--ink-muted)]">نسبة شارب (Sharpe)</span>
          <strong className="num-ltr text-lg font-extrabold text-[var(--accent)]">{result.portfolioSharpe}</strong>
        </div>
      </div>

      <div className="flex h-3.5 rounded-full overflow-hidden gap-0.5 bg-[var(--surface-subtle)] mb-5">
        {result.assets
          .filter((a) => a.weightPct > 0)
          .map((a, idx) => (
            <div
              key={a.name}
              style={{ flexGrow: a.weightPct, backgroundColor: COLORS[idx % COLORS.length] }}
              title={`${a.name}: ${a.weightPct}%`}
            />
          ))}
      </div>

      <div className="overflow-x-auto">
        <table className="w-full border-collapse text-[13.5px]">
          <thead>
            <tr className="bg-[var(--surface-subtle)] border-b border-[var(--border)] text-[12px] text-[var(--ink-muted)]">
              <th className="py-3 px-4 text-start">السهم</th>
              <th className="py-3 px-4 text-start">الوزن %</th>
              <th className="py-3 px-4 text-start">المبلغ بالجنيه</th>
              <th className="py-3 px-4 text-start">العائد السنوي</th>
              <th className="py-3 px-4 text-start">بيتا β</th>
              <th className="py-3 px-4 text-start">شارب</th>
            </tr>
          </thead>
          <tbody>
            {result.assets.map((a) => (
              <tr key={a.name} className="border-b border-[var(--border)] last:border-b-0">
                <td className="py-3 px-4 font-extrabold">{a.name}</td>
                <td className="py-3 px-4 num-ltr font-extrabold text-[var(--accent)]">{a.weightPct}%</td>
                <td className="py-3 px-4 num-ltr font-bold">
                  {Math.round((budgetEgp * a.weightPct) / 100).toLocaleString('en-US')} EGP
                </td>
                <td className="py-3 px-4 num-ltr">{a.annualReturnPct}%</td>
                <td className="py-3 px-4 num-ltr">{a.beta ?? '—'}</td>
                <td className="py-3 px-4 num-ltr font-bold">{a.sharpe}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </div>
  );
}
