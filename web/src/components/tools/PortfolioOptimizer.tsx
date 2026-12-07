'use client';

import React, { useEffect, useMemo, useState } from 'react';
import { readSheet } from 'read-excel-file/browser';
import {
  Check,
  Copy,
  Download,
  Layers,
  PieChart,
  Search,
  Sparkles,
  Trash2,
  UploadCloud,
} from 'lucide-react';
import {
  buildSingleChampionResult,
  optimizeConstantCorrelationModel,
  optimizeSingleIndexModel,
  parsePriceSeriesFromRows,
  pickSectorChampions,
  type OptimizationResult,
  type PriceSeries,
} from '@/lib/portfolio-optimizer';
import { apiFetch } from '@/lib/api';

const RF_STORAGE_KEY = 'meezan_rf_settings';

const COLORS = ['#10b981', '#38bdf8', '#d4a14a', '#8b5cf6', '#f43f5e', '#14b8a6', '#f97316'];
const QUICK_PORTFOLIO_TICKERS = ['COMI', 'ADIB', 'TMGH', 'ABUK', 'SWDY', 'ETEL', 'EFID', 'CLHO', 'ALCN', 'HRHO'];

interface BuiltinHistoryPayload {
  updatedAt: string;
  fromDate: string;
  dates: string[];
  index: { code: string; name: string; pairs: Array<[number, number]> };
  stocks: Array<{ ticker: string; nameAr: string; sector: string; pairs: Array<[number, number]> }>;
}

interface CatalogStock {
  ticker: string;
  nameAr: string;
  sector: string;
  series: PriceSeries;
}

function parseCsvToRows(text: string): Record<string, unknown>[] {
  const clean = text.replace(/^\uFEFF/, '');
  const rows: string[][] = [];
  let row: string[] = [];
  let cell = '';
  let inQuotes = false;

  for (let i = 0; i < clean.length; i++) {
    const ch = clean[i];
    if (inQuotes) {
      if (ch === '"') {
        if (clean[i + 1] === '"') {
          cell += '"';
          i++;
        } else {
          inQuotes = false;
        }
      } else {
        cell += ch;
      }
    } else if (ch === '"') {
      inQuotes = true;
    } else if (ch === ',') {
      row.push(cell);
      cell = '';
    } else if (ch === '\r' || ch === '\n') {
      if (ch === '\r' && clean[i + 1] === '\n') i++;
      row.push(cell);
      cell = '';
      if (row.some((v) => v.trim() !== '')) rows.push(row);
      row = [];
    } else {
      cell += ch;
    }
  }
  if (cell.length > 0 || row.length > 0) {
    row.push(cell);
    if (row.some((v) => v.trim() !== '')) rows.push(row);
  }
  if (rows.length < 2) return [];
  const headers = rows[0].map((h) => h.trim());
  return rows.slice(1).map((vals) => {
    const obj: Record<string, unknown> = {};
    for (let j = 0; j < headers.length; j++) {
      if (headers[j]) obj[headers[j]] = vals[j] ?? '';
    }
    return obj;
  });
}

async function readFileToSeries(file: File, sector?: string): Promise<PriceSeries> {
  const isCsv = file.name.toLowerCase().endsWith('.csv');
  let rows: Record<string, unknown>[];
  if (isCsv) {
    rows = parseCsvToRows(await file.text());
  } else {
    const matrix = await readSheet(file);
    if (matrix.length < 2) {
      rows = [];
    } else {
      const headers = matrix[0].map((h) => String(h ?? '').trim());
      rows = matrix.slice(1).map((vals) => {
        const obj: Record<string, unknown> = {};
        for (let j = 0; j < headers.length; j++) {
          if (!headers[j]) continue;
          const v = vals[j];
          obj[headers[j]] =
            v instanceof Date ? v.toISOString().slice(0, 10) : v ?? '';
        }
        return obj;
      });
    }
  }
  const baseName = file.name
    .replace(/\.(csv|xlsx|xls)$/i, '')
    .replace(/^بيانات تاريخية\s*-\s*/i, '')
    .trim();
  return parsePriceSeriesFromRows(baseName, rows, sector);
}

export function PortfolioOptimizer() {
  const [mode, setMode] = useState<'stocks' | 'sectors'>('stocks');
  const [modelType, setModelType] = useState<'SIM' | 'CCM'>('SIM');

  const [catalog, setCatalog] = useState<CatalogStock[]>([]);
  const [selectedTickers, setSelectedTickers] = useState<string[]>([]);
  const [customStocks, setCustomStocks] = useState<PriceSeries[]>([]);
  const [indexSeries, setIndexSeries] = useState<PriceSeries | null>(null);
  const [datasetMeta, setDatasetMeta] = useState<{ updatedAt: string; fromDate: string } | null>(null);
  const [loadingData, setLoadingData] = useState(true);

  const [search, setSearch] = useState('');
  const [activeSector, setActiveSector] = useState('الكل');
  const [showCustomUpload, setShowCustomUpload] = useState(false);

  const [rfNetPct, setRfNetPct] = useState(20);
  const [rfGrossPct, setRfGrossPct] = useState(25);
  const [budgetEgp, setBudgetEgp] = useState(100000);
  const [result, setResult] = useState<OptimizationResult | null>(null);
  const [infoNote, setInfoNote] = useState('');
  const [error, setError] = useState('');
  const [copied, setCopied] = useState(false);

  useEffect(() => {
    try {
      const cached = localStorage.getItem(RF_STORAGE_KEY);
      if (cached) {
        const parsed = JSON.parse(cached) as { net?: number; gross?: number };
        if (typeof parsed.net === 'number' && parsed.net > 0) setRfNetPct(parsed.net);
        if (typeof parsed.gross === 'number' && parsed.gross > 0) setRfGrossPct(parsed.gross);
      }
    } catch {
      // ignore
    }
    apiFetch<Record<string, string>>('/api/settings/public')
      .then((s) => {
        const net = Number(s?.PUBLIC_RISK_FREE_RATE_NET);
        const gross = Number(s?.PUBLIC_RISK_FREE_RATE_GROSS);
        if (Number.isFinite(net) && net > 0) setRfNetPct(net);
        if (Number.isFinite(gross) && gross > 0) setRfGrossPct(gross);
      })
      .catch(() => {});
  }, []);

  useEffect(() => {
    let cancelled = false;
    (async () => {
      try {
        const res = await fetch('/data/egx-history.json');
        if (!res.ok) throw new Error('تعذر تحميل بيانات السوق التاريخية.');
        const data: BuiltinHistoryPayload = await res.json();
        if (cancelled) return;

        const hydratePoints = (pairs: Array<[number, number]>) =>
          pairs.map(([idx, close]) => ({ date: data.dates[idx], close }));

        setIndexSeries({
          name: data.index.name,
          sector: 'Index',
          points: hydratePoints(data.index.pairs),
        });

        const hydratedCatalog: CatalogStock[] = data.stocks.map((s) => ({
          ticker: s.ticker,
          nameAr: s.nameAr,
          sector: s.sector,
          series: {
            name: `${s.ticker} — ${s.nameAr}`,
            sector: s.sector,
            points: hydratePoints(s.pairs),
          },
        }));

        setCatalog(hydratedCatalog);
        setDatasetMeta({ updatedAt: data.updatedAt, fromDate: data.fromDate });
        setSelectedTickers(
          QUICK_PORTFOLIO_TICKERS.filter((t) => hydratedCatalog.some((c) => c.ticker === t))
        );
      } catch (err) {
        if (!cancelled) {
          setError(err instanceof Error ? err.message : 'تعذر تحميل قاعدة البيانات التاريخية.');
        }
      } finally {
        if (!cancelled) setLoadingData(false);
      }
    })();
    return () => {
      cancelled = true;
    };
  }, []);

  const sectors = useMemo(
    () => ['الكل', ...Array.from(new Set(catalog.map((c) => c.sector)))],
    [catalog]
  );

  const filteredCatalog = useMemo(() => {
    const q = search.trim().toLowerCase();
    return catalog.filter((s) => {
      const matchSector = activeSector === 'الكل' || s.sector === activeSector;
      const matchQuery =
        !q || s.ticker.toLowerCase().includes(q) || s.nameAr.toLowerCase().includes(q);
      return matchSector && matchQuery;
    });
  }, [catalog, search, activeSector]);

  const activePool = useMemo(() => {
    const selectedSet = new Set(selectedTickers);
    const builtInSelected = catalog.filter((c) => selectedSet.has(c.ticker)).map((c) => c.series);
    return [...builtInSelected, ...customStocks];
  }, [catalog, selectedTickers, customStocks]);

  const toggleTicker = (ticker: string) => {
    setSelectedTickers((prev) =>
      prev.includes(ticker) ? prev.filter((t) => t !== ticker) : [...prev, ticker]
    );
  };

  const selectAllFiltered = () => {
    setSelectedTickers((prev) => {
      const set = new Set(prev);
      for (const s of filteredCatalog) set.add(s.ticker);
      return Array.from(set);
    });
  };

  const clearSelection = () => {
    setSelectedTickers([]);
    setCustomStocks([]);
    setResult(null);
  };

  const applyQuickPreset = () => {
    setSelectedTickers(
      QUICK_PORTFOLIO_TICKERS.filter((t) => catalog.some((c) => c.ticker === t))
    );
  };

  const onStocksUpload = async (files: FileList | null) => {
    if (!files?.length) return;
    setError('');
    try {
      const parsed: PriceSeries[] = [];
      let skipped = 0;
      for (const f of Array.from(files)) {
        const s = await readFileToSeries(f, 'مخصص');
        if (s.points.length >= 3) parsed.push(s);
        else skipped++;
      }
      if (parsed.length === 0 && skipped > 0) {
        setError('تعذر قراءة بيانات الأسهم المرفوعة: تأكد أن الملف يحتوي على 3 جلسات صالحة على الأقل.');
        return;
      }
      if (skipped > 0) {
        setError(`تم تخطي ${skipped} ملف لاحتوائه على أقل من 3 جلسات صالحة.`);
      }
      setCustomStocks((prev) => {
        const names = new Set(prev.map((x) => x.name));
        return [...prev, ...parsed.filter((p) => !names.has(p.name))];
      });
    } catch {
      setError('تعذر قراءة أحد ملفات الأسهم. تأكد من وجود عمودي التاريخ وسعر الإغلاق.');
    }
  };

  const updateCustomSector = (name: string, sector: string) => {
    setCustomStocks((prev) => prev.map((s) => (s.name === name ? { ...s, sector } : s)));
  };

  const removeCustomStock = (name: string) => {
    setCustomStocks((prev) => prev.filter((s) => s.name !== name));
  };

  const computeWithModel = (targetModel: 'SIM' | 'CCM') => {
    setError('');
    setInfoNote('');
    try {
      const pool = mode === 'sectors' ? pickSectorChampions(activePool, rfNetPct) : activePool;
      if (mode === 'sectors' && pool.length === 1) {
        setResult(buildSingleChampionResult(pool[0], indexSeries, rfNetPct, targetModel));
        setInfoNote(
          'كل الأسهم المحددة تنتمي لقطاع واحد، لذا تم اختيار السهم الأقوى في هذا القطاع (وزن 100%). لتوزيع الأوزان بين عدة أسهم، أضف أسهماً من قطاع آخر أو اختر وضع "أفضل أسهم للمحفظة".'
        );
        return;
      }
      if (targetModel === 'SIM') {
        if (!indexSeries) {
          setError('بيانات مؤشر EGX 100 غير جاهزة بعد.');
          return;
        }
        setResult(optimizeSingleIndexModel(pool, indexSeries, rfNetPct));
      } else {
        setResult(optimizeConstantCorrelationModel(pool, rfNetPct));
      }
    } catch (err) {
      setResult(null);
      setError(err instanceof Error ? err.message : 'تعذر حساب المحفظة.');
    }
  };

  const handleModelSwitch = (nextModel: 'SIM' | 'CCM') => {
    setModelType(nextModel);
    if (result) {
      computeWithModel(nextModel);
    }
  };

  const exportCsv = () => {
    if (!result) return;
    const header = 'Asset,Sector,WeightPct,AmountEGP,AnnualReturnPct,VolatilityPct,Beta,Sharpe';
    const lines = result.assets.map((a) =>
      [
        `"${a.name}"`,
        `"${a.sector || ''}"`,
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
      {/* Configuration Card */}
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

          <div className="inline-flex items-center gap-2 px-3.5 py-1.5 rounded-full bg-[var(--bg)] border border-[var(--border)] text-[12px]">
            <span className="w-2 h-2 rounded-full bg-[var(--good)]" />
            <span className="text-[var(--ink-secondary)] font-bold">
              المؤشر المرجعي: {indexSeries ? `${indexSeries.name} (${indexSeries.points.length} جلسة)` : 'EGX 100 متساوي الأوزان'}
            </span>
            {datasetMeta && (
              <span className="text-[var(--ink-muted)] num-ltr hidden sm:inline">
                · {datasetMeta.fromDate} → {datasetMeta.updatedAt}
              </span>
            )}
          </div>
        </div>

        {/* Built-in EGX Stocks Picker */}
        <div className="mb-5">
          <div className="flex flex-wrap items-center justify-between gap-3 mb-3">
            <div>
              <strong className="text-[14.5px] block">
                اختر أسهم البورصة المصرية ({activePool.length} محدد من {catalog.length} سهم متاح)
              </strong>
              <span className="text-[12px] text-[var(--ink-muted)]">
                بيانات يومية محملة تلقائياً من 2020/01/01 — لا حاجة لرفع ملفات
              </span>
            </div>

            <div className="flex flex-wrap gap-2">
              <button
                type="button"
                onClick={applyQuickPreset}
                className="inline-flex items-center gap-1 px-3 py-1.5 rounded-full bg-[var(--bg)] border border-[var(--border-strong)] text-[12px] font-bold cursor-pointer hover:border-[var(--accent)]"
              >
                <Sparkles className="w-3.5 h-3.5 text-[var(--gold)]" />
                <span>محفظة متنوعة سريعة</span>
              </button>
              <button
                type="button"
                onClick={selectAllFiltered}
                className="px-3 py-1.5 rounded-full bg-[var(--bg)] border border-[var(--border)] text-[12px] font-bold cursor-pointer"
              >
                تحديد المعروض ({filteredCatalog.length})
              </button>
              <button
                type="button"
                onClick={clearSelection}
                className="px-3 py-1.5 rounded-full bg-[var(--bg)] border border-[var(--border)] text-[12px] font-bold text-[var(--bad)] cursor-pointer"
              >
                مسح التحديد
              </button>
            </div>
          </div>

          {/* Search + Sector Filter */}
          <div className="flex flex-col gap-2.5 mb-3">
            <div className="relative">
              <Search className="w-4 h-4 text-[var(--ink-muted)] absolute top-1/2 -translate-y-1/2 start-3.5 pointer-events-none" />
              <input
                type="text"
                value={search}
                onChange={(e) => setSearch(e.target.value)}
                placeholder="ابحث بكود السهم (مثل COMI) أو اسم الشركة..."
                className="w-full ps-10 pe-4 py-2.5 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)] text-[13.5px]"
              />
            </div>

            <div className="flex flex-wrap gap-1.5">
              {sectors.map((sec) => (
                <button
                  key={sec}
                  type="button"
                  onClick={() => setActiveSector(sec)}
                  className={`px-3 py-1 rounded-full text-[11.5px] font-bold border cursor-pointer ${
                    activeSector === sec
                      ? 'bg-[var(--accent)] text-[var(--accent-fg)] border-[var(--accent)]'
                      : 'bg-[var(--bg)] border-[var(--border)] text-[var(--ink-secondary)]'
                  }`}
                >
                  {sec}
                </button>
              ))}
            </div>
          </div>

          {/* Selectable Grid */}
          {loadingData ? (
            <div className="p-6 rounded-2xl bg-[var(--bg)] border border-[var(--border)] text-center text-[13px] text-[var(--ink-muted)]">
              جارٍ تحميل قاعدة بيانات الأسهم التاريخية (2020 → اليوم)...
            </div>
          ) : (
            <div className="max-h-72 overflow-y-auto p-3 rounded-2xl bg-[var(--bg)] border border-[var(--border)] grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-2">
              {filteredCatalog.map((s) => {
                const selected = selectedTickers.includes(s.ticker);
                return (
                  <button
                    key={s.ticker}
                    type="button"
                    onClick={() => toggleTicker(s.ticker)}
                    className={`flex items-center justify-between gap-2 px-3 py-2 rounded-xl border text-start cursor-pointer transition-colors ${
                      selected
                        ? 'bg-[var(--surface)] border-[var(--accent)]'
                        : 'bg-transparent border-[var(--border)] hover:border-[var(--border-strong)]'
                    }`}
                  >
                    <div className="min-w-0">
                      <div className="flex items-center gap-1.5">
                        <strong className="num-ltr text-[12.5px]">{s.ticker}</strong>
                        <span className="text-[10.5px] px-1.5 py-0.5 rounded bg-[var(--surface-subtle)] text-[var(--ink-muted)]">
                          {s.sector}
                        </span>
                      </div>
                      <span className="block text-[11.5px] text-[var(--ink-secondary)] truncate">
                        {s.nameAr}
                      </span>
                    </div>
                    <span
                      className={`w-5 h-5 rounded-md shrink-0 flex items-center justify-center border ${
                        selected
                          ? 'bg-[var(--accent)] border-[var(--accent)] text-[var(--accent-fg)]'
                          : 'border-[var(--border-strong)]'
                      }`}
                    >
                      {selected && <Check className="w-3.5 h-3.5" />}
                    </span>
                  </button>
                );
              })}
            </div>
          )}

          {/* Optional Custom Upload */}
          <div className="mt-3">
            <button
              type="button"
              onClick={() => setShowCustomUpload((v) => !v)}
              className="inline-flex items-center gap-1.5 text-[12px] font-bold text-[var(--accent)] cursor-pointer"
            >
              <UploadCloud className="w-3.5 h-3.5" />
              <span>{showCustomUpload ? 'إخفاء رفع الملفات الإضافية' : 'رفع ملفات CSV / Excel إضافية (اختياري)'}</span>
            </button>

            {showCustomUpload && (
              <div className="mt-2 p-4 rounded-2xl border border-dashed border-[var(--border-strong)] bg-[var(--bg)] flex flex-col gap-3">
                <label className="flex items-center justify-center gap-2 text-[13px] font-bold cursor-pointer text-[var(--ink-secondary)]">
                  <UploadCloud className="w-4 h-4 text-[var(--accent)]" />
                  <span>اختر ملفات أسهم إضافية (CSV / XLSX)</span>
                  <input type="file" multiple accept=".csv,.xlsx" onChange={(e) => onStocksUpload(e.target.files)} className="sr-only" />
                </label>

                {customStocks.length > 0 && (
                  <div className="flex flex-wrap gap-2">
                    {customStocks.map((s) => (
                      <div key={s.name} className="inline-flex items-center gap-2 px-3 py-1 rounded-xl bg-[var(--surface)] border border-[var(--border)] text-[12px]">
                        <strong className="num-ltr">{s.name}</strong>
                        <span className="text-[var(--ink-muted)] num-ltr">({s.points.length})</span>
                        {mode === 'sectors' && (
                          <input
                            value={s.sector || ''}
                            onChange={(e) => updateCustomSector(s.name, e.target.value)}
                            placeholder="القطاع"
                            className="w-20 px-1.5 py-0.5 rounded border border-[var(--border)] bg-[var(--bg)] text-[11.5px]"
                          />
                        )}
                        <button type="button" onClick={() => removeCustomStock(s.name)} className="text-[var(--bad)] cursor-pointer" aria-label="إزالة">
                          <Trash2 className="w-3.5 h-3.5" />
                        </button>
                      </div>
                    ))}
                  </div>
                )}
              </div>
            )}
          </div>
        </div>

        {/* Parameters */}
        <div className="grid grid-cols-1 sm:grid-cols-2 gap-4 mb-5">
          <div className="px-4 py-3 rounded-xl border border-[var(--border)] bg-[var(--bg)] flex flex-col justify-center">
            <span className="text-[12px] text-[var(--ink-muted)] font-bold">
              العائد الخالي من المخاطر (مُدار من الإدارة — أذون الخزانة)
            </span>
            <div className="flex flex-wrap items-center gap-2 mt-1">
              <strong className="num-ltr text-[15px] font-extrabold text-[var(--accent)]">
                {rfNetPct}% صافي بعد الضريبة
              </strong>
              <span className="text-[var(--ink-muted)] text-[12px] num-ltr">
                ({rfGrossPct}% قبل الضريبة)
              </span>
            </div>
          </div>
          <div>
            <label className="block text-[12.5px] font-bold mb-1">إجمالي مبلغ المحفظة (ج.م)</label>
            <input type="number" min={0} step={1000} value={budgetEgp} onChange={(e) => setBudgetEgp(Number(e.target.value || 0))} className="num-ltr w-full px-3.5 py-2.5 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)] font-bold" />
          </div>
        </div>

        {infoNote && (
          <div className="mb-4 px-4 py-3 rounded-xl bg-[var(--accent-soft)] text-[var(--accent)] text-[13px] font-bold">
            {infoNote}
          </div>
        )}

        {error && (
          <div className="mb-4 px-4 py-3 rounded-xl bg-[var(--bad-soft)] text-[var(--bad)] text-[13.5px] font-bold">
            {error}
          </div>
        )}

        <button
          type="button"
          disabled={activePool.length < 2 || loadingData}
          onClick={() => computeWithModel(modelType)}
          className="px-6 py-3 rounded-full bg-[var(--accent)] text-[var(--accent-fg)] font-bold text-[14.5px] disabled:opacity-45 cursor-pointer"
        >
          حساب الأوزان المثلى للمحفظة ({activePool.length} سهم)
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

            <div className="flex flex-wrap items-center gap-2">
              <div className="inline-flex p-1 rounded-full bg-[var(--bg)] border border-[var(--border)]">
                {(['SIM', 'CCM'] as const).map((m) => (
                  <button
                    key={m}
                    type="button"
                    onClick={() => handleModelSwitch(m)}
                    className={`px-3.5 py-1 rounded-full text-[12px] font-bold cursor-pointer ${
                      modelType === m ? 'bg-[var(--accent)] text-[var(--accent-fg)]' : 'text-[var(--ink-secondary)]'
                    }`}
                  >
                    {m === 'SIM' ? 'المؤشر المنفرد (SIM)' : 'الارتباط الثابت (CCM)'}
                  </button>
                ))}
              </div>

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
      )}
    </div>
  );
}
