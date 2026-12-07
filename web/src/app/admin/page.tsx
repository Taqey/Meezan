'use client';

import React, { useCallback, useEffect, useMemo, useState } from 'react';
import Link from 'next/link';
import {
  Activity,
  AlertTriangle,
  BookOpen,
  CheckCircle2,
  Clock,
  Database,
  Layers,
  LogOut,
  PiggyBank,
  Play,
  RefreshCw,
  Save,
  SlidersHorizontal,
  Trash2,
  Upload,
} from 'lucide-react';
import { useAuth } from '@/context/AuthContext';
import { apiFetch, clearApiGetCache } from '@/lib/api';
import { BrandMark } from '@/components/BrandMark';
import { SearchInput } from '@/components/MarketControls';
import { TablePageSkeleton } from '@/components/PageSkeleton';

type AdminTab = 'ops' | 'stocks' | 'funds' | 'settings' | 'learn';
type ScraperProvider = 'TradingView' | 'Mubasher' | 'Starta' | 'Auto';

interface StockSearchItem {
  id: number;
  ticker: string;
  nameAr?: string;
  nameEn?: string;
  isActive?: boolean;
  sectorId?: number | null;
}

interface FundSearchItem {
  id: number;
  nameAr: string;
  nameEn?: string;
  descriptionAr?: string;
  isIslamic?: boolean;
  isFeatured?: boolean;
  managementFee?: number | null;
}

interface SystemSettingItem {
  id?: number;
  key: string;
  value: string;
  description?: string | null;
  updatedAt?: string;
}

interface LearnRow {
  id: number;
  slug: string;
  trackTitleAr: string;
  titleAr: string;
}

interface ScrapeJobLive {
  processedCount?: number;
  totalStocks?: number;
  succeededCount?: number;
  failedCount?: number;
  percentComplete?: number;
  currentStockTicker?: string | null;
  elapsedSeconds?: number;
  estimatedSecondsRemaining?: number | null;
}

interface ScrapeJobEntry {
  jobKey: string;
  status: string;
  live?: ScrapeJobLive | null;
  finishedAt?: string | null;
  errorReason?: string | null;
}

interface ScrapeStatusResponse {
  status: string;
  live?: ScrapeJobLive | null;
  lastRun?: {
    runAt?: string;
    finishedAt?: string;
    durationSeconds?: number;
    totalStocks?: number;
    succeededStocks?: number;
    failedStocks?: number;
    triggeredBy?: string;
    hadErrors?: boolean;
  } | null;
  jobs?: Record<string, ScrapeJobEntry>;
}

interface FundSyncRunItem {
  id: number;
  runAt: string;
  finishedAt?: string | null;
  status: number;
  totalFunds: number;
  updatedFunds: number;
  failedFunds: number;
  skippedFunds: number;
  errorSummary?: string | null;
  triggeredBy?: string | null;
  mode?: string | null;
  durationSeconds?: number | null;
}

interface ActivityLogItem {
  id: string;
  time: string;
  title: string;
  detail: string;
  tone: 'ok' | 'err' | 'info';
}

const SCRAPER_PROVIDERS: ReadonlyArray<{
  id: ScraperProvider;
  label: string;
  hint: string;
}> = [
  { id: 'TradingView', label: 'TradingView (موصى به)', hint: 'سريع ومباشر بدون حظر — يدعم الأسعار وOHLC' },
  { id: 'Mubasher', label: 'مباشر (Mubasher)', hint: 'مباشر للأسهم والمستويات الفنية' },
  { id: 'Starta', label: 'ستارتا (Starta)', hint: 'موقع ستارتا للشركات' },
  { id: 'Auto', label: 'تلقائي (Auto Fallback)', hint: 'TradingView ← Mubasher ← Starta' },
];

function formatDateTime(iso?: string | null): string {
  if (!iso) return '—';
  const d = new Date(iso);
  if (Number.isNaN(d.getTime())) return '—';
  return d.toLocaleString('ar-EG', {
    month: 'short',
    day: 'numeric',
    hour: '2-digit',
    minute: '2-digit',
  });
}

function formatSyncStatus(status: number, failed: number, errorSummary?: string | null) {
  if (errorSummary || status === 3) {
    return { label: 'خطأ', cls: 'bg-[var(--bad-soft)] text-[var(--bad)]' };
  }
  if (failed > 0 || status === 2) {
    return { label: 'مكتمل بتحذيرات', cls: 'bg-[var(--warn-soft)] text-[var(--warn)]' };
  }
  if (status === 1) {
    return { label: 'يعمل الآن', cls: 'bg-[var(--accent-soft)] text-[var(--accent)]' };
  }
  return { label: 'سليم', cls: 'bg-[var(--good-soft)] text-[var(--good)]' };
}

export default function AdminPage() {
  const { user, loading, isAdmin, logout } = useAuth();
  const [tab, setTab] = useState<AdminTab>('ops');
  const [statusMsg, setStatusMsg] = useState<{ text: string; tone: 'ok' | 'err' } | null>(null);

  // Dashboard Telemetry
  const [overviewCounts, setOverviewCounts] = useState({ stocks: 0, funds: 0, indices: 0 });
  const [scrapeStatus, setScrapeStatus] = useState<ScrapeStatusResponse | null>(null);
  const [jobSettings, setJobSettings] = useState<Record<string, boolean>>({});
  const [fundSyncEnabled, setFundSyncEnabled] = useState<boolean>(true);
  const [fundSyncLatest, setFundSyncLatest] = useState<FundSyncRunItem | null>(null);
  const [fundSyncHistory, setFundSyncHistory] = useState<FundSyncRunItem[]>([]);
  const [activeProvider, setActiveProvider] = useState<ScraperProvider>('TradingView');
  const [busyOp, setBusyOp] = useState<string | null>(null);
  const [logs, setLogs] = useState<ActivityLogItem[]>([]);

  // Stocks Editor
  const [stockQ, setStockQ] = useState('');
  const [stockResults, setStockResults] = useState<StockSearchItem[]>([]);
  const [selectedStock, setSelectedStock] = useState<StockSearchItem | null>(null);
  const [marketPatch, setMarketPatch] = useState({
    closingPrice: '',
    fairValue: '',
    peRatio: '',
    pbRatio: '',
    eps: '',
  });
  const [bulkPegJson, setBulkPegJson] = useState(
    '[\n  { "ticker": "COMI", "earningsGrowthRate": 22.5, "epsGrowthRate": 24.0 }\n]'
  );

  // Funds Editor
  const [fundQ, setFundQ] = useState('');
  const [fundResults, setFundResults] = useState<FundSearchItem[]>([]);
  const [selectedFund, setSelectedFund] = useState<FundSearchItem | null>(null);

  // Settings Editor
  const [settings, setSettings] = useState<SystemSettingItem[]>([]);
  const [settingDrafts, setSettingDrafts] = useState<Record<string, string>>({});
  const [newSetting, setNewSetting] = useState({ key: '', value: '', description: '' });
  const [inflationRate, setInflationRate] = useState('13.9');
  const [rfNet, setRfNet] = useState('20.0');
  const [rfGross, setRfGross] = useState('25.0');

  // Learn Editor
  const [learnRows, setLearnRows] = useState<LearnRow[]>([]);
  const [newLesson, setNewLesson] = useState({
    slug: '',
    trackKey: 'basics',
    trackTitleAr: 'المسار 1: أساسيات الفلوس في مصر',
    trackOrder: 1,
    lessonOrder: 2,
    titleAr: '',
    summaryAr: '',
    contentMarkdown: '',
  });

  const appendLog = useCallback((title: string, detail: string, tone: 'ok' | 'err' | 'info' = 'info') => {
    const time = new Date().toLocaleTimeString('ar-EG', {
      hour: '2-digit',
      minute: '2-digit',
      second: '2-digit',
    });
    setLogs((prev) => [{ id: `${Date.now()}-${Math.random()}`, time, title, detail, tone }, ...prev.slice(0, 29)]);
  }, []);

  const notify = useCallback(
    (text: string, tone: 'ok' | 'err' = 'ok', logTitle?: string) => {
      setStatusMsg({ text, tone });
      if (logTitle) appendLog(logTitle, text, tone);
    },
    [appendLog]
  );

  const loadSettings = useCallback(async () => {
    try {
      const rows = await apiFetch<SystemSettingItem[]>('/api/admin/settings', { auth: true });
      setSettings(rows);
      const drafts: Record<string, string> = {};
      for (const r of rows) drafts[r.key] = r.value;
      setSettingDrafts(drafts);

      const inf =
        rows.find((r) => r.key === 'ASSISTANT_INFLATION_RATE')?.value ??
        rows.find((r) => r.key === 'التضخم')?.value;
      if (inf) setInflationRate(inf);
      const net = rows.find((r) => r.key === 'PUBLIC_RISK_FREE_RATE_NET')?.value;
      const gross = rows.find((r) => r.key === 'PUBLIC_RISK_FREE_RATE_GROSS')?.value;
      if (net) setRfNet(net);
      if (gross) setRfGross(gross);
      const prov = rows.find((r) => r.key === 'SCRAPER_STOCKS_PROVIDER')?.value;
      if (prov === 'TradingView' || prov === 'Mubasher' || prov === 'Starta' || prov === 'Auto') {
        setActiveProvider(prov);
      }
    } catch {
      // ignore
    }
  }, []);

  const loadTelemetry = useCallback(async () => {
    const [ov, scr, jSet, fSet, fLat, fHist] = await Promise.all([
      apiFetch<{ totalStocks?: number; totalFunds?: number; totalIndices?: number }>('/api/public/overview').catch(() => null),
      apiFetch<ScrapeStatusResponse>('/api/scraping/status', { auth: true }).catch(() => null),
      apiFetch<Record<string, boolean>>('/api/job-settings', { auth: true }).catch(() => null),
      apiFetch<{ enabled?: boolean }>('/api/admin/funds/sync/settings', { auth: true }).catch(() => null),
      apiFetch<FundSyncRunItem>('/api/admin/funds/sync/latest', { auth: true }).catch(() => null),
      apiFetch<{ items?: FundSyncRunItem[] }>('/api/admin/funds/sync/history?page=1&pageSize=10', { auth: true }).catch(() => null),
    ]);
    if (ov) {
      setOverviewCounts({
        stocks: ov.totalStocks ?? 0,
        funds: ov.totalFunds ?? 0,
        indices: ov.totalIndices ?? 0,
      });
    }
    if (scr) setScrapeStatus(scr);
    if (jSet) setJobSettings(jSet);
    if (fSet && typeof fSet.enabled === 'boolean') setFundSyncEnabled(fSet.enabled);
    if (fLat) setFundSyncLatest(fLat);
    if (fHist?.items) setFundSyncHistory(fHist.items);
  }, []);

  useEffect(() => {
    if (!isAdmin) return;
    void loadTelemetry();
    void loadSettings();
  }, [isAdmin, loadTelemetry, loadSettings]);

  useEffect(() => {
    if (!isAdmin) return;
    if (tab === 'learn' && learnRows.length === 0) {
      apiFetch<LearnRow[]>('/api/admin/learn', { auth: true })
        .then(setLearnRows)
        .catch(() => {});
    }
  }, [tab, isAdmin, learnRows.length]);

  const isScrapeActionBusy =
    busyOp === 'run-LiveDaily' ||
    busyOp === 'run-SlowQuarterly' ||
    busyOp === 'run-MarketSnapshots';

  const anyScrapeRunning = useMemo(() => {
    if (isScrapeActionBusy) return true;
    if (!scrapeStatus) return false;
    if (scrapeStatus.status === 'Running') return true;
    return Object.values(scrapeStatus.jobs ?? {}).some((j) => j.status === 'Running');
  }, [scrapeStatus, isScrapeActionBusy]);

  useEffect(() => {
    if (!isAdmin || !anyScrapeRunning) return;
    const poll = () => {
      void apiFetch<ScrapeStatusResponse>('/api/scraping/status', { auth: true })
        .then((scr) => setScrapeStatus(scr))
        .catch(() => {});
    };
    poll();
    const timer = setInterval(poll, 1500);
    return () => clearInterval(timer);
  }, [isAdmin, anyScrapeRunning]);

  if (loading) {
    return <TablePageSkeleton />;
  }

  if (!user || !isAdmin) {
    return (
      <div className="min-h-screen grid place-items-center bg-[var(--bg)] p-6">
        <div className="max-w-md w-full rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-8 text-center shadow-sm">
          <h1 className="text-xl font-extrabold mb-2">منطقة الإدارة المحمية</h1>
          <p className="text-[14px] text-[var(--ink-secondary)] mb-5">
            هذه اللوحة مخصصة لحسابات الإدارة (<span className="num-ltr">Role: Admin</span>) فقط.
          </p>
          <Link
            href="/login"
            className="inline-block px-6 py-2.5 rounded-full bg-[var(--accent)] text-[var(--accent-fg)] font-bold no-underline"
          >
            تسجيل الدخول بحساب الإدارة
          </Link>
        </div>
      </div>
    );
  }

  const switchScraperProvider = async (provider: ScraperProvider) => {
    setBusyOp(`provider-${provider}`);
    try {
      await apiFetch('/api/admin/settings', {
        method: 'PUT',
        auth: true,
        body: JSON.stringify({
          key: 'SCRAPER_STOCKS_PROVIDER',
          value: provider,
          description: 'مصدر سحب بيانات الأسهم النشط (TradingView / Mubasher / Starta / Auto)',
        }),
      });
      setActiveProvider(provider);
      await loadSettings();
      notify(`تم تبديل مزود سحب الأسهم إلى ${provider} بنجاح.`, 'ok', 'تبديل السكرابر');
    } catch (err) {
      notify(err instanceof Error ? err.message : 'تعذر تبديل المزود.', 'err', 'تبديل السكرابر');
    } finally {
      setBusyOp(null);
    }
  };

  const toggleJobSchedule = async (jobKey: string) => {
    const next = !(jobSettings[jobKey] ?? true);
    setBusyOp(`toggle-${jobKey}`);
    try {
      await apiFetch(`/api/job-settings/${encodeURIComponent(jobKey)}`, {
        method: 'PUT',
        auth: true,
        body: JSON.stringify({ enabled: next }),
      });
      setJobSettings((prev) => ({ ...prev, [jobKey]: next }));
      notify(
        `${next ? 'تم تفعيل' : 'تم إيقاف'} جدولة ${jobKey} بنجاح.`,
        'ok',
        `جدولة ${jobKey}`
      );
    } catch (err) {
      notify(err instanceof Error ? err.message : 'تعذر تعديل الجدولة.', 'err', `جدولة ${jobKey}`);
    } finally {
      setBusyOp(null);
    }
  };

  const toggleFundSyncSchedule = async () => {
    const next = !fundSyncEnabled;
    setBusyOp('toggle-FundSync');
    try {
      await apiFetch('/api/admin/funds/sync/settings', {
        method: 'PATCH',
        auth: true,
        body: JSON.stringify({ enabled: next }),
      });
      setFundSyncEnabled(next);
      notify(`${next ? 'تم تفعيل' : 'تم إيقاف'} مزامنة الصناديق التلقائية.`, 'ok', 'جدولة FundSync');
    } catch (err) {
      notify(err instanceof Error ? err.message : 'تعذر تعديل مزامنة الصناديق.', 'err', 'جدولة FundSync');
    } finally {
      setBusyOp(null);
    }
  };

  const runOp = async (key: string, path: string, label: string) => {
    setBusyOp(key);
    appendLog(label, `بدأ التنفيذ (${path})...`, 'info');
    try {
      const res = await apiFetch<Record<string, unknown>>(path, { method: 'POST', auth: true, body: '{}' });
      const summary =
        res && typeof res === 'object' && 'totalStocks' in res
          ? `تم تحديث ${Number(res.succeeded ?? 0)} من ${Number(res.totalStocks ?? 0)} سهم${Number(res.failed ?? 0) > 0 ? ` (فشل ${Number(res.failed)})` : ''}.`
          : 'تم بنجاح';
      notify(`تم تنفيذ "${label}" بنجاح — ${summary}`, 'ok', label);
      clearApiGetCache();
      await loadTelemetry();
    } catch (err) {
      notify(err instanceof Error ? err.message : `تعذر تنفيذ ${label}.`, 'err', label);
    } finally {
      setBusyOp(null);
    }
  };

  const searchStocks = async () => {
    const res = await apiFetch<StockSearchItem[]>(
      `/api/admin/stocks-management/search?q=${encodeURIComponent(stockQ)}`,
      { auth: true }
    );
    setStockResults(res || []);
  };

  const saveStockFull = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedStock) return;
    setBusyOp('save-stock');
    try {
      await apiFetch(`/api/admin/stocks-management/${selectedStock.id}`, {
        method: 'PATCH',
        auth: true,
        body: JSON.stringify({
          ticker: selectedStock.ticker,
          nameAr: selectedStock.nameAr,
          nameEn: selectedStock.nameEn,
          isActive: selectedStock.isActive,
        }),
      });
      const body: Record<string, number> = {};
      if (marketPatch.closingPrice) body.closingPrice = Number(marketPatch.closingPrice);
      if (marketPatch.fairValue) body.fairValue = Number(marketPatch.fairValue);
      if (marketPatch.peRatio) body.peRatio = Number(marketPatch.peRatio);
      if (marketPatch.pbRatio) body.pbRatio = Number(marketPatch.pbRatio);
      if (marketPatch.eps) body.eps = Number(marketPatch.eps);
      if (Object.keys(body).length > 0) {
        await apiFetch(`/api/admin/market-data/${encodeURIComponent(selectedStock.ticker)}`, {
          method: 'PATCH',
          auth: true,
          body: JSON.stringify(body),
        });
      }
      notify(`تم حفظ تعديلات السهم ${selectedStock.ticker} بنجاح.`, 'ok', 'تعديل سهم');
    } catch (err) {
      notify(err instanceof Error ? err.message : 'تعذر الحفظ.', 'err', 'تعديل سهم');
    } finally {
      setBusyOp(null);
    }
  };

  const importGrowthPeg = async () => {
    setBusyOp('peg-import');
    try {
      const parsed = JSON.parse(bulkPegJson);
      const res = await apiFetch<{ updated: number }>('/api/admin/stocks-management/growth-peg/import', {
        method: 'POST',
        auth: true,
        body: JSON.stringify(parsed),
      });
      notify(`تم تحديث النمو و PEG Ratio لـ ${res.updated} سهم بنجاح.`, 'ok', 'استيراد PEG');
    } catch (err) {
      notify(err instanceof Error ? err.message : 'تأكد من صحة صيغة JSON.', 'err', 'استيراد PEG');
    } finally {
      setBusyOp(null);
    }
  };

  const syncGrowthPegFromSws = async () => {
    setBusyOp('peg-sws');
    try {
      const res = await apiFetch<{ updated: number; fetched: number }>(
        '/api/admin/stocks-management/growth-peg/sync',
        { method: 'POST', auth: true }
      );
      notify(`تم سحب ${res.fetched} سهم وتحديث Growth & PEG لـ ${res.updated} سهم.`, 'ok', 'مزامنة SWS');
    } catch (err) {
      notify(err instanceof Error ? err.message : 'تعذر المزامنة من Simply Wall St.', 'err', 'مزامنة SWS');
    } finally {
      setBusyOp(null);
    }
  };

  const searchFunds = async () => {
    const res = await apiFetch<{ items?: FundSearchItem[] }>(
      `/api/admin/funds/funds?search=${encodeURIComponent(fundQ)}&page=1&pageSize=20`,
      { auth: true }
    );
    setFundResults(res?.items || []);
  };

  const saveFund = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedFund) return;
    setBusyOp('save-fund');
    try {
      await apiFetch(`/api/admin/funds/funds/${selectedFund.id}`, {
        method: 'PATCH',
        auth: true,
        body: JSON.stringify({
          nameAr: selectedFund.nameAr,
          nameEn: selectedFund.nameEn,
          descriptionAr: selectedFund.descriptionAr,
          isIslamic: selectedFund.isIslamic,
          isFeatured: selectedFund.isFeatured,
          managementFee: selectedFund.managementFee,
        }),
      });
      notify(`تم حفظ تعديلات الصندوق "${selectedFund.nameAr}".`, 'ok', 'تعديل صندوق');
    } catch (err) {
      notify(err instanceof Error ? err.message : 'تعذر حفظ الصندوق.', 'err', 'تعديل صندوق');
    } finally {
      setBusyOp(null);
    }
  };

  const upsertSettingValue = async (key: string, value: string, description?: string | null) => {
    setBusyOp(`setting-${key}`);
    try {
      await apiFetch('/api/admin/settings', {
        method: 'PUT',
        auth: true,
        body: JSON.stringify({ key, value, description }),
      });
      await loadSettings();
      notify(`تم حفظ الإعداد ${key} = ${value}`, 'ok', 'تحديث ثابت');
    } catch (err) {
      notify(err instanceof Error ? err.message : 'تعذر الحفظ.', 'err', 'تحديث ثابت');
    } finally {
      setBusyOp(null);
    }
  };

  const deleteSetting = async (key: string) => {
    setBusyOp(`del-${key}`);
    try {
      await apiFetch(`/api/admin/settings/${encodeURIComponent(key)}`, {
        method: 'DELETE',
        auth: true,
      });
      await loadSettings();
      notify(`تم حذف الثابت ${key}.`, 'ok', 'حذف ثابت');
    } catch (err) {
      notify(err instanceof Error ? err.message : 'تعذر الحذف.', 'err', 'حذف ثابت');
    } finally {
      setBusyOp(null);
    }
  };

  const saveEconomicConstants = async (e: React.FormEvent) => {
    e.preventDefault();
    setBusyOp('save-econ');
    try {
      await Promise.all([
        apiFetch('/api/admin/settings', {
          method: 'PUT',
          auth: true,
          body: JSON.stringify({
            key: 'التضخم',
            value: inflationRate,
            description: 'معدل التضخم السنوي المعتمد في المساعد الاقتصادي (%)',
          }),
        }),
        apiFetch('/api/admin/settings', {
          method: 'PUT',
          auth: true,
          body: JSON.stringify({
            key: 'ASSISTANT_INFLATION_RATE',
            value: inflationRate,
            description: 'معدل التضخم السنوي المعتمد في المساعد الاقتصادي (%)',
          }),
        }),
        apiFetch('/api/admin/settings', {
          method: 'PUT',
          auth: true,
          body: JSON.stringify({
            key: 'PUBLIC_RISK_FREE_RATE_NET',
            value: rfNet,
            description: 'العائد الخالي من المخاطر صافي بعد الضريبة (أذون الخزانة)',
          }),
        }),
        apiFetch('/api/admin/settings', {
          method: 'PUT',
          auth: true,
          body: JSON.stringify({
            key: 'PUBLIC_RISK_FREE_RATE_GROSS',
            value: rfGross,
            description: 'العائد الخالي من المخاطر قبل الضريبة (أذون الخزانة)',
          }),
        }),
      ]);
      localStorage.setItem(
        'meezan_rf_settings',
        JSON.stringify({ net: Number(rfNet) || 20, gross: Number(rfGross) || 25 })
      );
      await loadSettings();
      notify(
        `تم تحديث الثوابت الاقتصادية (التضخم ${inflationRate}% · أذون صافي ${rfNet}% · إجمالي ${rfGross}%).`,
        'ok',
        'الثوابت الاقتصادية'
      );
    } catch (err) {
      notify(err instanceof Error ? err.message : 'تعذر حفظ الثوابت.', 'err', 'الثوابت الاقتصادية');
    } finally {
      setBusyOp(null);
    }
  };

  const saveNewSetting = async (e: React.FormEvent) => {
    e.preventDefault();
    await upsertSettingValue(newSetting.key, newSetting.value, newSetting.description);
    setNewSetting({ key: '', value: '', description: '' });
  };

  const createLesson = async (e: React.FormEvent) => {
    e.preventDefault();
    setBusyOp('create-lesson');
    try {
      await apiFetch('/api/admin/learn', {
        method: 'POST',
        auth: true,
        body: JSON.stringify({ ...newLesson, isPublished: true }),
      });
      const list = await apiFetch<LearnRow[]>('/api/admin/learn', { auth: true });
      setLearnRows(list);
      notify('تمت إضافة الدرس بنجاح.', 'ok', 'الأكاديمية');
    } catch (err) {
      notify(err instanceof Error ? err.message : 'تعذر إضافة الدرس.', 'err', 'الأكاديمية');
    } finally {
      setBusyOp(null);
    }
  };

  const liveDailyJob = scrapeStatus?.jobs?.LiveDaily;
  const slowQuarterlyJob = scrapeStatus?.jobs?.SlowQuarterly;
  const snapshotsJob = scrapeStatus?.jobs?.MarketSnapshots;
  const lastScrape = scrapeStatus?.lastRun;

  return (
    <div className="min-h-screen flex flex-col lg:flex-row bg-[var(--bg)] text-[var(--ink)]">
      {/* Executive Sidebar */}
      <aside className="lg:w-72 shrink-0 bg-[#0b1320] text-[#e2e8f0] p-5 flex flex-col justify-between border-b lg:border-b-0 lg:border-l border-white/10">
        <div>
          <div className="pb-4 mb-4 border-b border-white/10 flex items-center justify-between lg:block">
            <BrandMark />
            <span className="inline-block text-[11px] text-[#34d399] font-extrabold lg:mt-2 px-2.5 py-0.5 rounded-full bg-[#10b981]/15">
              مركز العمليات والتحكم
            </span>
          </div>

          <nav className="grid grid-cols-2 sm:grid-cols-3 lg:grid-cols-1 gap-1.5">
            {(
              [
                { id: 'ops', label: 'العمليات والسكرابرز', icon: Activity },
                { id: 'stocks', label: 'إدارة الأسهم + PEG', icon: Layers },
                { id: 'funds', label: 'إدارة الصناديق', icon: PiggyBank },
                { id: 'settings', label: 'الثوابت والإعدادات', icon: SlidersHorizontal },
                { id: 'learn', label: 'دروس الأكاديمية', icon: BookOpen },
              ] as const
            ).map((item) => {
              const Icon = item.icon;
              const active = tab === item.id;
              return (
                <button
                  key={item.id}
                  type="button"
                  onClick={() => setTab(item.id)}
                  className={`flex items-center gap-2.5 px-3 py-2.5 rounded-xl text-[13px] font-bold text-start cursor-pointer transition-colors ${
                    active ? 'bg-[#10b981]/20 text-[#34d399]' : 'text-[#cbd5e1] hover:bg-white/[0.06]'
                  }`}
                >
                  <Icon className="w-4 h-4 shrink-0" />
                  <span className="truncate">{item.label}</span>
                </button>
              );
            })}
          </nav>
        </div>

        <div className="pt-4 mt-4 border-t border-white/10 flex flex-row lg:flex-col items-center lg:items-stretch justify-between gap-2">
          <Link href="/" className="px-3 py-2 rounded-xl text-[12.5px] text-[#94a3b8] no-underline hover:text-white">
            العودة للموقع العام
          </Link>
          <button
            type="button"
            onClick={logout}
            className="flex items-center gap-2 px-3 py-2 rounded-xl text-[12.5px] text-[#f87171] hover:bg-red-500/10 cursor-pointer"
          >
            <LogOut className="w-4 h-4" />
            <span>تسجيل الخروج</span>
          </button>
        </div>
      </aside>

      {/* Main Command Workspace */}
      <main className="flex-1 min-w-0 p-4 sm:p-7 max-w-6xl">
        {/* Top Live KPIs */}
        <div className="grid grid-cols-2 lg:grid-cols-4 gap-3 mb-5">
          <div className="rounded-2xl bg-[var(--surface)] border border-[var(--border)] p-4">
            <span className="block text-[11.5px] font-bold text-[var(--ink-muted)]">تغطية السوق</span>
            <strong className="num-ltr text-lg font-extrabold block mt-1">
              {overviewCounts.stocks} سهم · {overviewCounts.funds} صندوق
            </strong>
            <span className="text-[11px] text-[var(--ink-muted)]">{overviewCounts.indices} مؤشرات رئيسية</span>
          </div>

          <div className="rounded-2xl bg-[var(--surface)] border border-[var(--border)] p-4">
            <div className="flex items-center justify-between gap-2">
              <span className="text-[11.5px] font-bold text-[var(--ink-muted)]">آخر سحب للأسهم</span>
              <span
                className={`px-2 py-0.5 rounded-full text-[10.5px] font-bold ${
                  anyScrapeRunning
                    ? 'bg-[var(--accent-soft)] text-[var(--accent)]'
                    : lastScrape?.hadErrors
                    ? 'bg-[var(--warn-soft)] text-[var(--warn)]'
                    : 'bg-[var(--good-soft)] text-[var(--good)]'
                }`}
              >
                {anyScrapeRunning ? 'يعمل الآن' : lastScrape?.hadErrors ? 'به أخطاء' : 'مستقر'}
              </span>
            </div>
            <strong className="num-ltr text-lg font-extrabold block mt-1">
              {lastScrape ? `${lastScrape.succeededStocks ?? 0}/${lastScrape.totalStocks ?? 0}` : '—'}
            </strong>
            <span className="text-[11px] text-[var(--ink-muted)]">
              {formatDateTime(lastScrape?.finishedAt ?? lastScrape?.runAt)}
            </span>
          </div>

          <div className="rounded-2xl bg-[var(--surface)] border border-[var(--border)] p-4">
            <div className="flex items-center justify-between gap-2">
              <span className="text-[11.5px] font-bold text-[var(--ink-muted)]">مزامنة الصناديق</span>
              {fundSyncLatest ? (
                <span
                  className={`px-2 py-0.5 rounded-full text-[10.5px] font-bold ${
                    formatSyncStatus(fundSyncLatest.status, fundSyncLatest.failedFunds, fundSyncLatest.errorSummary).cls
                  }`}
                >
                  {formatSyncStatus(fundSyncLatest.status, fundSyncLatest.failedFunds, fundSyncLatest.errorSummary).label}
                </span>
              ) : null}
            </div>
            <strong className="num-ltr text-lg font-extrabold block mt-1">
              {fundSyncLatest ? `${fundSyncLatest.updatedFunds} محدث` : '—'}
            </strong>
            <span className="text-[11px] text-[var(--ink-muted)] truncate block">
              {fundSyncLatest ? formatDateTime(fundSyncLatest.runAt) : 'لا يوجد سجل'}
            </span>
          </div>

          <div className="rounded-2xl bg-[var(--surface)] border border-[var(--border)] p-4">
            <span className="block text-[11.5px] font-bold text-[var(--ink-muted)]">المزود النشط · التضخم</span>
            <strong className="num-ltr text-lg font-extrabold text-[var(--accent)] block mt-1">
              {activeProvider} · {inflationRate}%
            </strong>
            <span className="text-[11px] text-[var(--ink-muted)]">قابل للتبديل الفوري</span>
          </div>
        </div>

        {statusMsg && (
          <div
            className={`mb-5 px-4 py-3 rounded-2xl border font-bold text-[13px] flex items-center justify-between gap-2 ${
              statusMsg.tone === 'err'
                ? 'bg-[var(--bad-soft)] border-[var(--bad)] text-[var(--bad)]'
                : 'bg-[var(--accent-soft)] border-[var(--accent)] text-[var(--accent)]'
            }`}
          >
            <span>{statusMsg.text}</span>
            <button
              type="button"
              onClick={() => setStatusMsg(null)}
              className="text-[12px] underline cursor-pointer shrink-0"
            >
              إغلاق
            </button>
          </div>
        )}

        {/* TAB 1: OPERATIONS & SCRAPER SWITCHER & LOGS */}
        {tab === 'ops' && (
          <div className="flex flex-col gap-5">
            {/* Switchable Scraper Provider */}
            <section className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-5 sm:p-6">
              <div className="flex flex-wrap items-center justify-between gap-2 mb-3">
                <div>
                  <h1 className="text-lg font-extrabold m-0">مزود سحب بيانات الأسهم (Scraper Provider)</h1>
                  <p className="text-[12.5px] text-[var(--ink-muted)] m-0 mt-0.5">
                    بدّل بين المصادر المخزنة في السيرفر فوراً بدون إعادة رفع الكود.
                  </p>
                </div>
                <button
                  type="button"
                  onClick={() => void loadTelemetry()}
                  className="inline-flex items-center gap-1.5 px-3 py-1.5 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)] text-[12px] font-bold cursor-pointer hover:border-[var(--accent)]"
                >
                  <RefreshCw className="w-3.5 h-3.5" />
                  <span>تحديث الحالة</span>
                </button>
              </div>
              <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-2.5">
                {SCRAPER_PROVIDERS.map((p) => {
                  const selected = activeProvider === p.id;
                  return (
                    <button
                      key={p.id}
                      type="button"
                      disabled={busyOp === `provider-${p.id}`}
                      onClick={() => void switchScraperProvider(p.id)}
                      className={`p-3.5 rounded-2xl border text-start cursor-pointer transition-all ${
                        selected
                          ? 'bg-[var(--accent-soft)] border-[var(--accent)] shadow-sm'
                          : 'bg-[var(--bg)] border-[var(--border)] hover:border-[var(--border-strong)]'
                      }`}
                    >
                      <div className="flex items-center justify-between gap-1.5 mb-1">
                        <strong className="text-[13px] text-[var(--ink)]">{p.label}</strong>
                        {selected && <CheckCircle2 className="w-4 h-4 text-[var(--accent)] shrink-0" />}
                      </div>
                      <span className="block text-[11px] text-[var(--ink-muted)] leading-snug">{p.hint}</span>
                    </button>
                  );
                })}
              </div>
            </section>

            {/* Background Jobs Grid */}
            <section className="grid grid-cols-1 md:grid-cols-2 gap-4">
              <JobControlCard
                title="سحب الأسهم اليومي (LiveDaily)"
                jobKey="LiveDaily"
                enabled={jobSettings.LiveDaily ?? true}
                statusText={liveDailyJob?.status === 'Running' || busyOp === 'run-LiveDaily' ? 'يعمل الآن' : 'مجدول يومياً'}
                isRunning={liveDailyJob?.status === 'Running' || busyOp === 'run-LiveDaily'}
                live={liveDailyJob?.live ?? scrapeStatus?.live}
                lastMeta={
                  lastScrape
                    ? `${formatDateTime(lastScrape.finishedAt ?? lastScrape.runAt)} · نجح ${lastScrape.succeededStocks ?? 0} / فشل ${lastScrape.failedStocks ?? 0} (${lastScrape.durationSeconds ?? 0}ث)`
                    : 'لم يسجل تشغيل بعد'
                }
                errorReason={liveDailyJob?.errorReason}
                busy={busyOp === 'run-LiveDaily' || busyOp === 'toggle-LiveDaily'}
                onToggle={() => void toggleJobSchedule('LiveDaily')}
                onRun={() => void runOp('run-LiveDaily', '/api/scraping/run?bucket=LiveDaily', 'سحب الأسهم اليومي')}
              />

              <JobControlCard
                title="البيانات المالية الربع سنوية (SlowQuarterly)"
                jobKey="SlowQuarterly"
                enabled={jobSettings.SlowQuarterly ?? true}
                statusText={slowQuarterlyJob?.status === 'Running' || busyOp === 'run-SlowQuarterly' ? 'يعمل الآن' : 'مجدول ربع سنوياً'}
                isRunning={slowQuarterlyJob?.status === 'Running' || busyOp === 'run-SlowQuarterly'}
                live={slowQuarterlyJob?.live}
                lastMeta={slowQuarterlyJob?.finishedAt ? formatDateTime(slowQuarterlyJob.finishedAt) : 'جاهز للتشغيل'}
                errorReason={slowQuarterlyJob?.errorReason}
                busy={busyOp === 'run-SlowQuarterly' || busyOp === 'toggle-SlowQuarterly'}
                onToggle={() => void toggleJobSchedule('SlowQuarterly')}
                onRun={() => void runOp('run-SlowQuarterly', '/api/scraping/run?bucket=SlowQuarterly', 'البيانات الربع سنوية')}
              />

              <JobControlCard
                title="لقطات المؤشرات (MarketSnapshots)"
                jobKey="MarketSnapshots"
                enabled={jobSettings.MarketSnapshots ?? true}
                statusText={snapshotsJob?.status === 'Running' || busyOp === 'run-MarketSnapshots' ? 'يعمل الآن' : 'مجدول يومياً'}
                isRunning={snapshotsJob?.status === 'Running' || busyOp === 'run-MarketSnapshots'}
                live={snapshotsJob?.live}
                lastMeta={snapshotsJob?.finishedAt ? formatDateTime(snapshotsJob.finishedAt) : 'EGX30 / EGX70 / EGX100 / TAMAYUZ'}
                errorReason={snapshotsJob?.errorReason}
                busy={busyOp === 'run-MarketSnapshots' || busyOp === 'toggle-MarketSnapshots'}
                onToggle={() => void toggleJobSchedule('MarketSnapshots')}
                onRun={() => void runOp('run-MarketSnapshots', '/api/market-snapshots/refresh', 'تحديث المؤشرات')}
              />

              <JobControlCard
                title="مزامنة الصناديق (FundSync)"
                jobKey="FundSync"
                enabled={fundSyncEnabled}
                statusText={
                  fundSyncLatest?.status === 1 || busyOp === 'run-FundSync'
                    ? 'يعمل الآن'
                    : fundSyncLatest?.errorSummary
                      ? 'آخر تشغيل به خطأ'
                      : 'مجدول يومياً'
                }
                isRunning={fundSyncLatest?.status === 1 || busyOp === 'run-FundSync'}
                lastMeta={
                  fundSyncLatest
                    ? `${formatDateTime(fundSyncLatest.runAt)} · محدث ${fundSyncLatest.updatedFunds} / فاشل ${fundSyncLatest.failedFunds}`
                    : 'لا يوجد سجل'
                }
                errorReason={fundSyncLatest?.errorSummary}
                busy={busyOp === 'run-FundSync' || busyOp === 'toggle-FundSync'}
                onToggle={() => void toggleFundSyncSchedule()}
                onRun={() => void runOp('run-FundSync', '/api/admin/funds/sync/prices', 'مزامنة أسعار الصناديق')}
              />
            </section>

            {/* Secondary Quick Ops */}
            <section className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-5">
              <h2 className="text-[15px] font-extrabold mb-3">أدوات صيانة إضافية</h2>
              <div className="flex flex-wrap gap-2.5">
                <button
                  type="button"
                  disabled={busyOp !== null}
                  onClick={() => void runOp('shariah-recalc', '/api/shariah/recompute-verdicts', 'إعادة حساب الأحكام الشرعية')}
                  className="px-4 py-2 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)] text-[13px] font-bold cursor-pointer hover:border-[var(--accent)]"
                >
                  إعادة حساب الأحكام الشرعية
                </button>
                <button
                  type="button"
                  disabled={busyOp !== null}
                  onClick={() => void runOp('funds-full', '/api/admin/funds/sync/run', 'مزامنة الصناديق الشاملة')}
                  className="px-4 py-2 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)] text-[13px] font-bold cursor-pointer hover:border-[var(--accent)]"
                >
                  مزامنة الصناديق الشاملة
                </button>
                <button
                  type="button"
                  disabled={busyOp !== null}
                  onClick={() => void runOp('funds-new', '/api/admin/funds/sync/check-new', 'فحص الصناديق الجديدة')}
                  className="px-4 py-2 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)] text-[13px] font-bold cursor-pointer hover:border-[var(--accent)]"
                >
                  فحص الصناديق الجديدة
                </button>
              </div>
            </section>

            {/* Sync History + Live Session Logs */}
            <div className="grid grid-cols-1 lg:grid-cols-2 gap-5">
              <section className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-5 min-w-0">
                <h2 className="text-[15px] font-extrabold mb-3 flex items-center gap-2">
                  <Clock className="w-4 h-4 text-[var(--accent)]" />
                  <span>سجل مزامنة الصناديق (Sync History)</span>
                </h2>
                <div className="overflow-x-auto">
                  <table className="w-full border-collapse text-[12px]">
                    <thead>
                      <tr className="border-b border-[var(--border)] text-[var(--ink-muted)]">
                        <th className="py-2 px-2 text-start">الوقت</th>
                        <th className="py-2 px-2 text-start">المصدر</th>
                        <th className="py-2 px-2 text-start">النتيجة</th>
                        <th className="py-2 px-2 text-start">ملاحظات</th>
                      </tr>
                    </thead>
                    <tbody>
                      {fundSyncHistory.length === 0 ? (
                        <tr>
                          <td colSpan={4} className="py-6 text-center text-[var(--ink-muted)]">
                            لا توجد سجلات مزامنة متاحة.
                          </td>
                        </tr>
                      ) : (
                        fundSyncHistory.map((h) => {
                          const badge = formatSyncStatus(h.status, h.failedFunds, h.errorSummary);
                          return (
                            <tr key={h.id} className="border-b border-[var(--border)] last:border-b-0">
                              <td className="py-2 px-2 whitespace-nowrap">{formatDateTime(h.runAt)}</td>
                              <td className="py-2 px-2 num-ltr">{h.triggeredBy || '—'}</td>
                              <td className="py-2 px-2">
                                <span className={`px-2 py-0.5 rounded-full text-[10.5px] font-bold ${badge.cls}`}>
                                  {badge.label}
                                </span>
                              </td>
                              <td className="py-2 px-2 max-w-[190px] truncate text-[var(--ink-muted)]" title={h.errorSummary || ''}>
                                {h.errorSummary || `${h.updatedFunds} محدث`}
                              </td>
                            </tr>
                          );
                        })
                      )}
                    </tbody>
                  </table>
                </div>
              </section>

              <section className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-5 min-w-0">
                <div className="flex items-center justify-between gap-2 mb-3">
                  <h2 className="text-[15px] font-extrabold m-0 flex items-center gap-2">
                    <Database className="w-4 h-4 text-[var(--accent)]" />
                    <span>سجل العمليات المباشر (Activity Logs)</span>
                  </h2>
                  {logs.length > 0 && (
                    <button
                      type="button"
                      onClick={() => setLogs([])}
                      className="text-[11.5px] font-bold text-[var(--ink-muted)] hover:text-[var(--bad)] cursor-pointer"
                    >
                      مسح السجل
                    </button>
                  )}
                </div>
                <div className="flex flex-col gap-2 max-h-72 overflow-y-auto">
                  {logs.length === 0 ? (
                    <p className="text-[12.5px] text-[var(--ink-muted)] py-6 text-center m-0">
                      أي عملية تشغيل أو تعديل تنفذها ستظهر هنا فوراً بالتوقيت والنتيجة.
                    </p>
                  ) : (
                    logs.map((log) => (
                      <div
                        key={log.id}
                        className="p-2.5 rounded-xl bg-[var(--bg)] border border-[var(--border)] text-[12px]"
                      >
                        <div className="flex items-center justify-between gap-2 mb-0.5">
                          <strong
                            className={
                              log.tone === 'err'
                                ? 'text-[var(--bad)]'
                                : log.tone === 'ok'
                                ? 'text-[var(--good)]'
                                : 'text-[var(--ink)]'
                            }
                          >
                            {log.title}
                          </strong>
                          <span className="num-ltr text-[11px] text-[var(--ink-muted)]">{log.time}</span>
                        </div>
                        <p className="m-0 text-[11.5px] text-[var(--ink-secondary)] break-words">{log.detail}</p>
                      </div>
                    ))
                  )}
                </div>
              </section>
            </div>
          </div>
        )}

        {/* TAB 2: STOCKS */}
        {tab === 'stocks' && (
          <div className="flex flex-col gap-5">
            <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6">
              <h1 className="text-xl font-extrabold mb-4">البحث وتعديل أي سهم بالكامل</h1>
              <div className="flex flex-wrap gap-2 mb-4">
                <SearchInput
                  value={stockQ}
                  onChange={setStockQ}
                  placeholder="ابحث برمز السهم أو اسمه (مثال: COMI)..."
                  className="flex-1 min-w-[200px]"
                />
                <button
                  type="button"
                  onClick={() => void searchStocks()}
                  className="px-5 py-2 rounded-xl bg-[var(--accent)] text-[var(--accent-fg)] font-bold cursor-pointer"
                >
                  بحث
                </button>
              </div>

              {stockResults.length > 0 && (
                <div className="flex flex-wrap gap-2 mb-4">
                  {stockResults.map((s) => (
                    <button
                      key={s.id}
                      type="button"
                      onClick={() => setSelectedStock(s)}
                      className={`px-3 py-1.5 rounded-xl border text-[12.5px] font-bold cursor-pointer ${
                        selectedStock?.id === s.id
                          ? 'border-[var(--accent)] bg-[var(--accent-soft)]'
                          : 'border-[var(--border)] bg-[var(--bg)]'
                      }`}
                    >
                      <span className="num-ltr">{s.ticker}</span> — {s.nameAr}
                    </button>
                  ))}
                </div>
              )}

              {selectedStock && (
                <form onSubmit={saveStockFull} className="grid grid-cols-1 sm:grid-cols-2 gap-3 pt-4 border-t border-[var(--border)]">
                  <input value={selectedStock.ticker} onChange={(e) => setSelectedStock({ ...selectedStock, ticker: e.target.value })} placeholder="Ticker" className="num-ltr px-3 py-2 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)]" />
                  <input value={selectedStock.nameAr || ''} onChange={(e) => setSelectedStock({ ...selectedStock, nameAr: e.target.value })} placeholder="الاسم بالعربي" className="px-3 py-2 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)]" />
                  <input value={selectedStock.nameEn || ''} onChange={(e) => setSelectedStock({ ...selectedStock, nameEn: e.target.value })} placeholder="الاسم بالإنجليزي" className="num-ltr px-3 py-2 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)]" />
                  <input value={marketPatch.closingPrice} onChange={(e) => setMarketPatch({ ...marketPatch, closingPrice: e.target.value })} placeholder="سعر الإغلاق" className="num-ltr px-3 py-2 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)]" />
                  <input value={marketPatch.fairValue} onChange={(e) => setMarketPatch({ ...marketPatch, fairValue: e.target.value })} placeholder="القيمة العادلة" className="num-ltr px-3 py-2 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)]" />
                  <input value={marketPatch.peRatio} onChange={(e) => setMarketPatch({ ...marketPatch, peRatio: e.target.value })} placeholder="P/E Ratio" className="num-ltr px-3 py-2 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)]" />
                  <input value={marketPatch.pbRatio} onChange={(e) => setMarketPatch({ ...marketPatch, pbRatio: e.target.value })} placeholder="P/B Ratio" className="num-ltr px-3 py-2 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)]" />
                  <input value={marketPatch.eps} onChange={(e) => setMarketPatch({ ...marketPatch, eps: e.target.value })} placeholder="EPS (ربحية السهم)" className="num-ltr px-3 py-2 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)]" />
                  <button type="submit" disabled={busyOp === 'save-stock'} className="sm:col-span-2 py-2.5 rounded-full bg-[var(--accent)] text-[var(--accent-fg)] font-bold inline-flex items-center justify-center gap-1.5 cursor-pointer">
                    <Save className="w-4 h-4" />
                    <span>حفظ كل تعديلات السهم</span>
                  </button>
                </form>
              )}
            </div>

            <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6">
              <h2 className="text-lg font-extrabold mb-2">استيراد بيانات النمو و PEG Ratio دفعة واحدة</h2>
              <textarea
                rows={4}
                value={bulkPegJson}
                onChange={(e) => setBulkPegJson(e.target.value)}
                className="num-ltr w-full p-3 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)] text-[13px] mb-3"
              />
              <div className="flex flex-wrap gap-2.5">
                <button type="button" onClick={() => void importGrowthPeg()} className="px-5 py-2.5 rounded-full bg-[var(--accent)] text-[var(--accent-fg)] font-bold inline-flex items-center gap-1.5 cursor-pointer">
                  <Upload className="w-4 h-4" />
                  <span>استيراد وحساب PEG تلقائياً</span>
                </button>
                <button type="button" onClick={() => void syncGrowthPegFromSws()} className="px-5 py-2.5 rounded-full border border-[var(--border-strong)] bg-[var(--bg)] font-bold inline-flex items-center gap-1.5 cursor-pointer hover:border-[var(--accent)]">
                  <RefreshCw className="w-4 h-4 text-[var(--accent)]" />
                  <span>مزامنة تلقائية من Simply Wall St</span>
                </button>
              </div>
            </div>
          </div>
        )}

        {/* TAB 3: FUNDS */}
        {tab === 'funds' && (
          <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6">
            <h1 className="text-xl font-extrabold mb-4">إدارة الصناديق الاستثمارية</h1>
            <div className="flex flex-wrap gap-2 mb-4">
              <SearchInput
                value={fundQ}
                onChange={setFundQ}
                placeholder="ابحث عن صندوق بالاسم..."
                className="flex-1 min-w-[200px]"
              />
              <button type="button" onClick={() => void searchFunds()} className="px-5 py-2 rounded-xl bg-[var(--accent)] text-[var(--accent-fg)] font-bold cursor-pointer">
                بحث
              </button>
            </div>
            {fundResults.length > 0 && (
              <div className="flex flex-wrap gap-2 mb-4">
                {fundResults.map((f) => (
                  <button
                    key={f.id}
                    type="button"
                    onClick={() => setSelectedFund(f)}
                    className={`px-3 py-1.5 rounded-xl border text-[12.5px] font-bold cursor-pointer ${
                      selectedFund?.id === f.id
                        ? 'border-[var(--accent)] bg-[var(--accent-soft)]'
                        : 'border-[var(--border)] bg-[var(--bg)]'
                    }`}
                  >
                    {f.nameAr}
                  </button>
                ))}
              </div>
            )}
            {selectedFund && (
              <form onSubmit={saveFund} className="grid grid-cols-1 sm:grid-cols-2 gap-3 pt-4 border-t border-[var(--border)]">
                <input value={selectedFund.nameAr} onChange={(e) => setSelectedFund({ ...selectedFund, nameAr: e.target.value })} placeholder="اسم الصندوق بالعربي" className="px-3 py-2 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)]" />
                <input value={selectedFund.nameEn || ''} onChange={(e) => setSelectedFund({ ...selectedFund, nameEn: e.target.value })} placeholder="اسم الصندوق بالإنجليزي" className="num-ltr px-3 py-2 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)]" />
                <input
                  type="number"
                  step="0.01"
                  value={selectedFund.managementFee ?? ''}
                  onChange={(e) =>
                    setSelectedFund({
                      ...selectedFund,
                      managementFee: e.target.value === '' ? null : Number(e.target.value),
                    })
                  }
                  placeholder="المصاريف الإدارية (%)"
                  className="num-ltr px-3 py-2 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)]"
                />
                <div className="flex flex-wrap items-center gap-4 px-2">
                  <label className="flex items-center gap-2 text-[13.5px] font-bold cursor-pointer">
                    <input type="checkbox" checked={Boolean(selectedFund.isIslamic)} onChange={(e) => setSelectedFund({ ...selectedFund, isIslamic: e.target.checked })} />
                    <span>متوافق شرعياً</span>
                  </label>
                  <label className="flex items-center gap-2 text-[13.5px] font-bold cursor-pointer">
                    <input type="checkbox" checked={Boolean(selectedFund.isFeatured)} onChange={(e) => setSelectedFund({ ...selectedFund, isFeatured: e.target.checked })} />
                    <span>صندوق مميز</span>
                  </label>
                </div>
                <textarea rows={3} value={selectedFund.descriptionAr || ''} onChange={(e) => setSelectedFund({ ...selectedFund, descriptionAr: e.target.value })} placeholder="الوصف" className="sm:col-span-2 px-3 py-2 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)]" />
                <button type="submit" disabled={busyOp === 'save-fund'} className="sm:col-span-2 py-2.5 rounded-full bg-[var(--accent)] text-[var(--accent-fg)] font-bold cursor-pointer">
                  حفظ تعديلات الصندوق
                </button>
              </form>
            )}
          </div>
        )}

        {/* TAB 4: ECONOMIC CONSTANTS & SETTINGS */}
        {tab === 'settings' && (
          <div className="flex flex-col gap-5">
            <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6">
              <h1 className="text-xl font-extrabold mb-1">الثوابت الاقتصادية (المساعد الاقتصادي ومحسن المحفظة)</h1>
              <p className="text-[13px] text-[var(--ink-muted)] mb-4">
                التضخم يُستخدم تلقائياً في حاسبة الغلا والأهداف في المساعد الاقتصادي، والعائد الخالي من المخاطر في أداة تكوين المحفظة.
              </p>
              <form onSubmit={saveEconomicConstants} className="grid grid-cols-1 sm:grid-cols-4 gap-3 items-end">
                <div>
                  <label className="block text-[12px] font-bold mb-1">معدل التضخم السنوي (%)</label>
                  <input required type="number" step="0.1" value={inflationRate} onChange={(e) => setInflationRate(e.target.value)} className="num-ltr w-full px-3 py-2 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)] font-bold" />
                </div>
                <div>
                  <label className="block text-[12px] font-bold mb-1">العائد الصافي بعد الضريبة (%)</label>
                  <input required type="number" step="0.1" value={rfNet} onChange={(e) => setRfNet(e.target.value)} className="num-ltr w-full px-3 py-2 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)] font-bold" />
                </div>
                <div>
                  <label className="block text-[12px] font-bold mb-1">العائد الإجمالي قبل الضريبة (%)</label>
                  <input required type="number" step="0.1" value={rfGross} onChange={(e) => setRfGross(e.target.value)} className="num-ltr w-full px-3 py-2 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)] font-bold" />
                </div>
                <button type="submit" disabled={busyOp === 'save-econ'} className="py-2.5 px-4 rounded-xl bg-[var(--accent)] text-[var(--accent-fg)] font-bold cursor-pointer">
                  حفظ الثوابت
                </button>
              </form>
            </div>

            <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6">
              <h2 className="text-lg font-extrabold mb-4">كل إعدادات النظام (تعديل مباشر / إضافة / حذف)</h2>
              <form onSubmit={saveNewSetting} className="grid grid-cols-1 sm:grid-cols-4 gap-2.5 mb-5">
                <input required value={newSetting.key} onChange={(e) => setNewSetting({ ...newSetting, key: e.target.value })} placeholder="المفتاح (مثل: ASSISTANT_INFLATION_RATE)" className="num-ltr px-3 py-2 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)] text-[13px]" />
                <input required value={newSetting.value} onChange={(e) => setNewSetting({ ...newSetting, value: e.target.value })} placeholder="القيمة" className="num-ltr px-3 py-2 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)] text-[13px]" />
                <input value={newSetting.description} onChange={(e) => setNewSetting({ ...newSetting, description: e.target.value })} placeholder="وصف اختياري" className="px-3 py-2 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)] text-[13px]" />
                <button type="submit" className="py-2 rounded-xl bg-[var(--accent)] text-[var(--accent-fg)] font-bold cursor-pointer">إضافة / حفظ</button>
              </form>

              <div className="flex flex-col gap-2">
                {settings.map((s) => (
                  <div key={s.key} className="p-3 rounded-xl bg-[var(--bg)] border border-[var(--border)] flex flex-wrap items-center gap-2.5">
                    <div className="min-w-[180px] flex-1">
                      <strong className="num-ltr block text-[13px]">{s.key}</strong>
                      {s.description && <small className="text-[11px] text-[var(--ink-muted)]">{s.description}</small>}
                    </div>
                    <input
                      value={settingDrafts[s.key] ?? s.value}
                      onChange={(e) => setSettingDrafts((prev) => ({ ...prev, [s.key]: e.target.value }))}
                      className="num-ltr w-44 px-3 py-1.5 rounded-lg border border-[var(--border-strong)] bg-[var(--surface)] text-[13px] font-bold"
                    />
                    <button
                      type="button"
                      onClick={() => void upsertSettingValue(s.key, settingDrafts[s.key] ?? s.value, s.description)}
                      className="px-3 py-1.5 rounded-lg bg-[var(--accent)] text-[var(--accent-fg)] text-[12px] font-bold cursor-pointer inline-flex items-center gap-1"
                    >
                      <Save className="w-3.5 h-3.5" />
                      <span>حفظ</span>
                    </button>
                    <button
                      type="button"
                      onClick={() => void deleteSetting(s.key)}
                      aria-label={`حذف ${s.key}`}
                      className="p-1.5 rounded-lg text-[var(--bad)] hover:bg-[var(--bad-soft)] cursor-pointer"
                    >
                      <Trash2 className="w-4 h-4" />
                    </button>
                  </div>
                ))}
              </div>
            </div>
          </div>
        )}

        {/* TAB 5: LEARN */}
        {tab === 'learn' && (
          <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6">
            <h1 className="text-xl font-extrabold mb-4">إدارة دروس الأكاديمية</h1>
            <form onSubmit={createLesson} className="grid grid-cols-1 sm:grid-cols-2 gap-3 mb-6">
              <input required value={newLesson.slug} onChange={(e) => setNewLesson({ ...newLesson, slug: e.target.value })} placeholder="slug (مثال: cash-flow-lesson)" className="num-ltr px-3 py-2 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)]" />
              <input required value={newLesson.titleAr} onChange={(e) => setNewLesson({ ...newLesson, titleAr: e.target.value })} placeholder="عنوان الدرس" className="px-3 py-2 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)]" />
              <input required value={newLesson.summaryAr} onChange={(e) => setNewLesson({ ...newLesson, summaryAr: e.target.value })} placeholder="ملخص الدرس" className="sm:col-span-2 px-3 py-2 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)]" />
              <textarea required rows={3} value={newLesson.contentMarkdown} onChange={(e) => setNewLesson({ ...newLesson, contentMarkdown: e.target.value })} placeholder="نقاط الدرس (سطر لكل نقطة)" className="sm:col-span-2 px-3 py-2 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)]" />
              <button type="submit" disabled={busyOp === 'create-lesson'} className="sm:col-span-2 py-2.5 rounded-full bg-[var(--accent)] text-[var(--accent-fg)] font-bold cursor-pointer">
                إضافة درس جديد
              </button>
            </form>
            <div className="flex flex-col gap-2">
              {learnRows.map((l) => (
                <div key={l.id} className="p-3 rounded-xl bg-[var(--bg)] border border-[var(--border)] flex justify-between">
                  <strong>{l.titleAr}</strong>
                  <span className="num-ltr text-[12px] text-[var(--ink-muted)]">{l.slug}</span>
                </div>
              ))}
            </div>
          </div>
        )}
      </main>
    </div>
  );
}

function JobControlCard({
  title,
  jobKey,
  enabled,
  statusText,
  isRunning,
  live,
  lastMeta,
  errorReason,
  busy,
  onToggle,
  onRun,
}: {
  title: string;
  jobKey: string;
  enabled: boolean;
  statusText: string;
  isRunning: boolean;
  live?: ScrapeJobLive | null;
  lastMeta: string;
  errorReason?: string | null;
  busy: boolean;
  onToggle: () => void;
  onRun: () => void;
}) {
  const pct =
    live?.percentComplete != null
      ? Math.min(100, Math.round(live.percentComplete))
      : live?.totalStocks && live.totalStocks > 0 && live.processedCount != null
        ? Math.min(100, Math.round((live.processedCount / live.totalStocks) * 100))
        : null;

  return (
    <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-5 flex flex-col justify-between gap-3">
      <div>
        <div className="flex items-start justify-between gap-2 mb-2">
          <div>
            <h2 className="text-[14.5px] font-extrabold m-0">{title}</h2>
            <span className="num-ltr text-[11px] text-[var(--ink-muted)]">{jobKey}</span>
          </div>
          <button
            type="button"
            onClick={onToggle}
            disabled={busy}
            className={`px-3 py-1 rounded-full text-[11px] font-bold cursor-pointer transition-colors ${
              enabled
                ? 'bg-[var(--good-soft)] text-[var(--good)]'
                : 'bg-[var(--surface-subtle)] text-[var(--ink-muted)]'
            }`}
          >
            {enabled ? 'مفعّل' : 'متوقف'}
          </button>
        </div>

        <p className="text-[12px] text-[var(--ink-secondary)] m-0 mb-1.5">
          <strong>الحالة:</strong> {statusText}
        </p>
        <p className="text-[11.5px] text-[var(--ink-muted)] m-0">{lastMeta}</p>

        {errorReason && (
          <div className="mt-2 p-2 rounded-xl bg-[var(--bad-soft)] text-[var(--bad)] text-[11.5px] flex items-start gap-1.5">
            <AlertTriangle className="w-3.5 h-3.5 shrink-0 mt-0.5" />
            <span className="break-words">{errorReason}</span>
          </div>
        )}

        {isRunning && (
          <div className="mt-3">
            <div className="flex justify-between items-center text-[11px] font-bold mb-1 gap-2">
              <span className="truncate">
                {live?.currentStockTicker
                  ? `جاري: ${live.currentStockTicker} (${live.processedCount ?? 0}/${live.totalStocks ?? '?'})`
                  : 'جاري بدء السحب وجلب الأسعار...'}
              </span>
              <span className="num-ltr shrink-0">
                {pct != null ? `${pct}%` : '…'}
                {live?.estimatedSecondsRemaining != null && live.estimatedSecondsRemaining > 0
                  ? ` · ~${Math.ceil(live.estimatedSecondsRemaining)}ث`
                  : ''}
              </span>
            </div>
            <div className="w-full h-2 rounded-full bg-[var(--surface-subtle)] overflow-hidden">
              <div
                className={`h-full bg-[var(--accent)] transition-all duration-300 ${pct == null ? 'animate-pulse w-1/3' : ''}`}
                style={pct != null ? { width: `${Math.max(4, pct)}%` } : undefined}
              />
            </div>
          </div>
        )}
      </div>

      <button
        type="button"
        disabled={busy || isRunning}
        onClick={onRun}
        className="w-full py-2 rounded-xl bg-[var(--accent)] text-[var(--accent-fg)] text-[12.5px] font-bold inline-flex items-center justify-center gap-1.5 cursor-pointer disabled:opacity-60"
      >
        <Play className="w-3.5 h-3.5" />
        <span>{isRunning ? 'يعمل الآن...' : 'تشغيل الآن'}</span>
      </button>
    </div>
  );
}
