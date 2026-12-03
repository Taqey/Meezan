'use client';

import React, { useState } from 'react';
import * as XLSX from 'xlsx';
import {
  Copy,
  Download,
  Layers,
  PieChart,
  Trash2,
  UploadCloud,
} from 'lucide-react';
import {
  optimizeConstantCorrelationModel,
  optimizeSingleIndexModel,
  parsePriceSeriesFromRows,
  pickSectorChampions,
  type OptimizationResult,
  type PriceSeries,
} from '@/lib/portfolio-optimizer';

const COLORS = ['#10b981', '#38bdf8', '#d4a14a', '#8b5cf6', '#f43f5e', '#14b8a6', '#f97316'];

async function readFileToSeries(file: File, sector?: string): Promise<PriceSeries> {
  const isCsv = file.name.toLowerCase().endsWith('.csv');
  const wb = isCsv
    ? XLSX.read(await file.text(), { type: 'string', raw: true })
    : XLSX.read(await file.arrayBuffer(), { type: 'array' });
  const sheet = wb.Sheets[wb.SheetNames[0]];
  const rows = XLSX.utils.sheet_to_json<Record<string, unknown>>(sheet, { defval: '' });
  const baseName = file.name.replace(/\.(csv|xlsx|xls)$/i, '');
  return parsePriceSeriesFromRows(baseName, rows, sector);
}

export function PortfolioOptimizer() {
  const [mode, setMode] = useState<'stocks' | 'sectors'>('stocks');
  const [modelType, setModelType] = useState<'SIM' | 'CCM'>('SIM');
  const [stocks, setStocks] = useState<PriceSeries[]>([]);
  const [indexSeries, setIndexSeries] = useState<PriceSeries | null>(null);
  const [rfPct, setRfPct] = useState(25);
  const [budgetEgp, setBudgetEgp] = useState(100000);
  const [result, setResult] = useState<OptimizationResult | null>(null);
  const [error, setError] = useState('');
  const [copied, setCopied] = useState(false);

  const onStocksUpload = async (files: FileList | null) => {
    if (!files?.length) return;
    setError('');
    try {
      const parsed: PriceSeries[] = [];
      let skipped = 0;
      for (const f of Array.from(files)) {
        const s = await readFileToSeries(f, 'عام');
        if (s.points.length >= 3) parsed.push(s);
        else skipped++;
      }
      if (parsed.length === 0 && skipped > 0) {
        setError('تعذر قراءة بيانات الأسهم: تأكد أن الملفات تحتوي على 3 جلسات صالحة على الأقل.');
        return;
      }
      if (skipped > 0) {
        setError(`تم تخطي ${skipped} ملف لاحتوائه على أقل من 3 جلسات صالحة.`);
      }
      setStocks((prev) => {
        const names = new Set(prev.map((x) => x.name));
        return [...prev, ...parsed.filter((p) => !names.has(p.name))];
      });
    } catch {
      setError('تعذر قراءة أحد ملفات الأسهم. تأكد من وجود عمودي التاريخ وسعر الإغلاق.');
    }
  };

  const onIndexUpload = async (files: FileList | null) => {
    if (!files?.length) return;
    setError('');
    try {
      const s = await readFileToSeries(files[0]);
      if (s.points.length < 3) {
        setError('ملف المؤشر يحتوي على أقل من 3 جلسات صالحة.');
        return;
      }
      setIndexSeries(s);
    } catch {
      setError('تعذر قراءة ملف المؤشر.');
    }
  };

  const updateStockSector = (name: string, sector: string) => {
    setStocks((prev) => prev.map((s) => (s.name === name ? { ...s, sector } : s)));
  };

  const removeStock = (name: string) => {
    setStocks((prev) => prev.filter((s) => s.name !== name));
  };

  const runOptimization = () => {
    setError('');
    setResult(null);
    try {
      const pool = mode === 'sectors' ? pickSectorChampions(stocks, rfPct) : stocks;
      if (modelType === 'SIM') {
        if (!indexSeries) {
          setError('نموذج المؤشر المنفرد (SIM) يتطلب رفع ملف مؤشر السوق (مثل EGX30)، أو اختر نموذج الارتباط الثابت (CCM).');
          return;
        }
        setResult(optimizeSingleIndexModel(pool, indexSeries, rfPct));
      } else {
        setResult(optimizeConstantCorrelationModel(pool, rfPct));
      }
    } catch (err) {
      setError(err instanceof Error ? err.message : 'تعذر حساب المحفظة.');
    }
  };

  const exportCsv = () => {
    if (!result) return;
    const header = 'Asset,Sector,WeightPct,AmountEGP,AnnualReturnPct,VolatilityPct,Beta,Sharpe';
    const lines = result.assets.map((a) =>
      [
        a.name,
        a.sector || '',
        a.weightPct,
        Math.round((budgetEgp * a.weightPct) / 100),
        a.annualReturnPct,
        a.annualVolatilityPct,
        a.beta ?? '',
        a.sharpe,
      ].join(',')
    );
    const blob = new Blob([`\uFEFF${header}\n${lines.join('\n')}`], { type: 'text/csv;charset=utf-8;' });
    const url = URL.createObjectURL(blob);
    const a = document.createElement('a');
    a.href = url;
    a.download = `meezan-portfolio-${result.model}.csv`;
    a.click();
    URL.revokeObjectURL(url);
  };

  const copySummary = async () => {
    if (!result) return;
    const text = result.assets
      .filter((a) => a.weightPct > 0)
      .map((a) => `${a.name}: ${a.weightPct}% (${Math.round((budgetEgp * a.weightPct) / 100).toLocaleString('en-US')} EGP)`)
      .join('\n');
    await navigator.clipboard.writeText(text);
    setCopied(true);
    setTimeout(() => setCopied(false), 1800);
  };

  return (
    <div className="flex flex-col gap-6">
      {/* Mode + Model Controls */}
      <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6">
        <div className="flex flex-wrap items-center justify-between gap-4 mb-5">
          <div className="flex flex-wrap gap-2">
            <button
              type="button"
              onClick={() => setMode('stocks')}
              className={`inline-flex items-center gap-1.5 px-4 py-2 rounded-full text-[13px] font-bold border cursor-pointer ${
                mode === 'stocks'
                  ? 'bg-[var(--accent)] text-[var(--accent-fg)] border-[var(--accent)]'
                  : 'bg-[var(--bg)] border-[var(--border)] text-[var(--ink-secondary)]'
              }`}
            >
              <PieChart className="w-4 h-4" />
              <span>أفضل أسهم للمحفظة</span>
            </button>
            <button
              type="button"
              onClick={() => setMode('sectors')}
              className={`inline-flex items-center gap-1.5 px-4 py-2 rounded-full text-[13px] font-bold border cursor-pointer ${
                mode === 'sectors'
                  ? 'bg-[var(--accent)] text-[var(--accent-fg)] border-[var(--accent)]'
                  : 'bg-[var(--bg)] border-[var(--border)] text-[var(--ink-secondary)]'
              }`}
            >
              <Layers className="w-4 h-4" />
              <span>اختيار الأفضل لكل قطاع</span>
            </button>
          </div>

          <div className="inline-flex p-1 rounded-full bg-[var(--bg)] border border-[var(--border)]">
            {(['SIM', 'CCM'] as const).map((m) => (
              <button
                key={m}
                type="button"
                onClick={() => setModelType(m)}
                className={`px-3.5 py-1 rounded-full text-[12px] font-bold cursor-pointer ${
                  modelType === m ? 'bg-[var(--accent)] text-[var(--accent-fg)]' : 'text-[var(--ink-secondary)]'
                }`}
              >
                {m === 'SIM' ? 'المؤشر المنفرد (SIM)' : 'الارتباط الثابت (CCM)'}
              </button>
            ))}
          </div>
        </div>

        {/* Upload Dropzones */}
        <div className="grid grid-cols-1 md:grid-cols-2 gap-4 mb-5">
          <label className="p-6 rounded-2xl border border-dashed border-[var(--border-strong)] bg-[var(--bg)] flex flex-col items-center text-center gap-2 cursor-pointer hover:border-[var(--accent)]">
            <UploadCloud className="w-7 h-7 text-[var(--accent)]" />
            <strong className="text-[14px]">ارفع ملفات الأسهم التاريخية (CSV / Excel)</strong>
            <span className="text-[12px] text-[var(--ink-muted)]">ملف لكل سهم يحتوي على التاريخ وسعر الإغلاق</span>
            <input type="file" multiple accept=".csv,.xlsx,.xls" onChange={(e) => onStocksUpload(e.target.files)} className="sr-only" />
          </label>

          <label className="p-6 rounded-2xl border border-dashed border-[var(--border-strong)] bg-[var(--bg)] flex flex-col items-center text-center gap-2 cursor-pointer hover:border-[var(--accent)]">
            <UploadCloud className="w-7 h-7 text-[var(--gold)]" />
            <strong className="text-[14px]">
              {indexSeries ? `المؤشر: ${indexSeries.name} (${indexSeries.points.length} جلسة)` : 'ارفع ملف مؤشر السوق (EGX30) لنموذج SIM'}
            </strong>
            <span className="text-[12px] text-[var(--ink-muted)]">اختياري لنموذج CCM ومطلوب لنموذج SIM</span>
            <input type="file" accept=".csv,.xlsx,.xls" onChange={(e) => onIndexUpload(e.target.files)} className="sr-only" />
          </label>
        </div>

        {/* Uploaded Stocks List */}
        {stocks.length > 0 && (
          <div className="flex flex-wrap gap-2 mb-5">
            {stocks.map((s) => (
              <div key={s.name} className="inline-flex items-center gap-2 px-3 py-1.5 rounded-xl bg-[var(--bg)] border border-[var(--border)] text-[12.5px]">
                <strong className="num-ltr">{s.name}</strong>
                <span className="text-[var(--ink-muted)] num-ltr">({s.points.length})</span>
                {mode === 'sectors' && (
                  <input
                    value={s.sector || ''}
                    onChange={(e) => updateStockSector(s.name, e.target.value)}
                    placeholder="القطاع"
                    className="w-20 px-1.5 py-0.5 rounded border border-[var(--border)] bg-[var(--surface)] text-[11.5px]"
                  />
                )}
                <button type="button" onClick={() => removeStock(s.name)} className="text-[var(--bad)] cursor-pointer" aria-label="إزالة">
                  <Trash2 className="w-3.5 h-3.5" />
                </button>
              </div>
            ))}
          </div>
        )}

        {/* Parameters */}
        <div className="grid grid-cols-1 sm:grid-cols-2 gap-4 mb-5">
          <div>
            <label className="block text-[12.5px] font-bold mb-1">العائد الخالي من المخاطر (% سنوياً — مثل أذون الخزانة)</label>
            <input type="number" step="0.5" value={rfPct} onChange={(e) => setRfPct(Number(e.target.value || 0))} className="num-ltr w-full px-3.5 py-2.5 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)] font-bold" />
          </div>
          <div>
            <label className="block text-[12.5px] font-bold mb-1">إجمالي مبلغ المحفظة (ج.م)</label>
            <input type="number" min={0} step={1000} value={budgetEgp} onChange={(e) => setBudgetEgp(Number(e.target.value || 0))} className="num-ltr w-full px-3.5 py-2.5 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)] font-bold" />
          </div>
        </div>

        {error && (
          <div className="mb-4 px-4 py-3 rounded-xl bg-[var(--bad-soft)] text-[var(--bad)] text-[13.5px] font-bold">
            {error}
          </div>
        )}

        <button
          type="button"
          disabled={stocks.length < 2}
          onClick={runOptimization}
          className="px-6 py-3 rounded-full bg-[var(--accent)] text-[var(--accent-fg)] font-bold text-[14.5px] disabled:opacity-45 cursor-pointer"
        >
          حساب الأوزان المثلى للمحفظة
        </button>
      </div>

      {/* Results */}
      {result && (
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

            <div className="flex flex-wrap gap-2">
              <button type="button" onClick={copySummary} className="inline-flex items-center gap-1.5 px-3.5 py-2 rounded-full border border-[var(--border-strong)] text-[12.5px] font-bold cursor-pointer">
                <Copy className="w-3.5 h-3.5" />
                <span>{copied ? 'تم النسخ ✓' : 'نسخ النسب'}</span>
              </button>
              <button type="button" onClick={exportCsv} className="inline-flex items-center gap-1.5 px-3.5 py-2 rounded-full bg-[var(--accent)] text-[var(--accent-fg)] text-[12.5px] font-bold cursor-pointer">
                <Download className="w-3.5 h-3.5" />
                <span>تصدير CSV</span>
              </button>
            </div>
          </div>

          {/* KPI Strip */}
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

          {/* Allocation Number-Line */}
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
                    <td className="py-3 px-4 num-ltr font-extrabold">{a.name}</td>
                    <td className="py-3 px-4 num-ltr font-extrabold text-[var(--accent)]">{a.weightPct}%</td>
                    <td className="py-3 px-4 num-ltr font-bold">
                      {Math.round((budgetEgp * a.weightPct) / 100).toLocaleString('en-US')} EGP
                    </td>
                    <td className="py-3 px-4 num-ltr">{a.annualReturnPct}%</td>
                    <td className="py-3 px-4 num-ltr">{a.beta ?? '—'}</td>
                    <td className="py-3 px-4 num-ltr">{a.sharpe}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </div>
      )}
    </div>
  );
}
