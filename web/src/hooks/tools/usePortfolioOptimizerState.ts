import { useCallback, useEffect, useMemo, useState } from 'react';
import {
  buildSingleChampionResult,
  optimizeConstantCorrelationModel,
  optimizeSingleIndexModel,
  pickSectorChampions,
  type OptimizationResult,
  type PriceSeries,
} from '@/lib/portfolio-optimizer';
import {
  loadBuiltinEgxHistory,
  QUICK_PORTFOLIO_TICKERS,
  readFileToSeries,
  type CatalogStock,
} from '@/lib/portfolio-data-loader';
import { apiFetch } from '@/lib/api';

const RF_STORAGE_KEY = 'meezan_rf_settings';

export function usePortfolioOptimizerState() {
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
    void Promise.resolve().then(() => {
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
    });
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
        const loaded = await loadBuiltinEgxHistory();
        if (cancelled) return;
        setIndexSeries(loaded.indexSeries);
        setCatalog(loaded.catalog);
        setDatasetMeta(loaded.meta);
        setSelectedTickers(
          QUICK_PORTFOLIO_TICKERS.filter((t) => loaded.catalog.some((c) => c.ticker === t))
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

  const toggleTicker = useCallback((ticker: string) => {
    setSelectedTickers((prev) =>
      prev.includes(ticker) ? prev.filter((t) => t !== ticker) : [...prev, ticker]
    );
  }, []);

  const selectAllFiltered = useCallback(() => {
    setSelectedTickers((prev) => {
      const set = new Set(prev);
      for (const s of filteredCatalog) set.add(s.ticker);
      return Array.from(set);
    });
  }, [filteredCatalog]);

  const clearSelection = useCallback(() => {
    setSelectedTickers([]);
    setCustomStocks([]);
    setResult(null);
  }, []);

  const applyQuickPreset = useCallback(() => {
    setSelectedTickers(
      QUICK_PORTFOLIO_TICKERS.filter((t) => catalog.some((c) => c.ticker === t))
    );
  }, [catalog]);

  const onStocksUpload = useCallback(async (files: FileList | null) => {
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
  }, []);

  const updateCustomSector = useCallback((name: string, sector: string) => {
    setCustomStocks((prev) => prev.map((s) => (s.name === name ? { ...s, sector } : s)));
  }, []);

  const removeCustomStock = useCallback((name: string) => {
    setCustomStocks((prev) => prev.filter((s) => s.name !== name));
  }, []);

  const computeWithModel = useCallback(
    (targetModel: 'SIM' | 'CCM') => {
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
    },
    [mode, activePool, rfNetPct, indexSeries]
  );

  const handleModelSwitch = useCallback(
    (nextModel: 'SIM' | 'CCM') => {
      setModelType(nextModel);
      if (result) {
        computeWithModel(nextModel);
      }
    },
    [result, computeWithModel]
  );

  const exportCsv = useCallback(() => {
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
  }, [result, budgetEgp]);

  const copySummary = useCallback(async () => {
    if (!result) return;
    const text = result.assets
      .filter((a) => a.weightPct > 0)
      .map((a) => `${a.name}: ${a.weightPct}% (${Math.round((budgetEgp * a.weightPct) / 100).toLocaleString('en-US')} EGP)`)
      .join('\n');
    await navigator.clipboard.writeText(text);
    setCopied(true);
    setTimeout(() => setCopied(false), 1800);
  }, [result, budgetEgp]);

  return {
    mode,
    setMode,
    modelType,
    catalog,
    selectedTickers,
    customStocks,
    indexSeries,
    datasetMeta,
    loadingData,
    search,
    setSearch,
    activeSector,
    setActiveSector,
    showCustomUpload,
    setShowCustomUpload,
    rfNetPct,
    rfGrossPct,
    budgetEgp,
    setBudgetEgp,
    result,
    infoNote,
    error,
    copied,
    sectors,
    filteredCatalog,
    activePool,
    toggleTicker,
    selectAllFiltered,
    clearSelection,
    applyQuickPreset,
    onStocksUpload,
    updateCustomSector,
    removeCustomStock,
    computeWithModel,
    handleModelSwitch,
    exportCsv,
    copySummary,
  };
}
