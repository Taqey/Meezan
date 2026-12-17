import { useCallback, useEffect, useMemo, useState } from 'react';
import { apiFetch, clearApiGetCache } from '@/lib/api';
import type { FundSyncRunItem, ScrapeStatusResponse } from '@/components/admin/types';
import type { ScraperProvider } from '@/components/admin/admin-utils';

export function useAdminOps(params: {
  isAdmin: boolean;
  busyOp: string | null;
  setBusyOp: (op: string | null) => void;
  appendLog: (title: string, detail: string, tone?: 'ok' | 'err' | 'info') => void;
  notify: (text: string, tone?: 'ok' | 'err', logTitle?: string) => void;
  setActiveProvider: (p: ScraperProvider) => void;
  loadSettings: () => Promise<void>;
}) {
  const { isAdmin, busyOp, setBusyOp, appendLog, notify, setActiveProvider, loadSettings } = params;

  const [overviewCounts, setOverviewCounts] = useState({ stocks: 0, funds: 0, indices: 0 });
  const [scrapeStatus, setScrapeStatus] = useState<ScrapeStatusResponse | null>(null);
  const [jobSettings, setJobSettings] = useState<Record<string, boolean>>({});
  const [fundSyncEnabled, setFundSyncEnabled] = useState<boolean>(true);
  const [fundSyncLatest, setFundSyncLatest] = useState<FundSyncRunItem | null>(null);
  const [fundSyncHistory, setFundSyncHistory] = useState<FundSyncRunItem[]>([]);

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
    void Promise.resolve().then(() => loadTelemetry());
  }, [isAdmin, loadTelemetry]);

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

  const switchScraperProvider = useCallback(
    async (provider: ScraperProvider) => {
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
    },
    [setBusyOp, setActiveProvider, loadSettings, notify]
  );

  const toggleJobSchedule = useCallback(
    async (jobKey: string) => {
      const next = !(jobSettings[jobKey] ?? true);
      setBusyOp(`toggle-${jobKey}`);
      try {
        await apiFetch(`/api/job-settings/${encodeURIComponent(jobKey)}`, {
          method: 'PUT',
          auth: true,
          body: JSON.stringify({ enabled: next }),
        });
        setJobSettings((prev) => ({ ...prev, [jobKey]: next }));
        notify(`${next ? 'تم تفعيل' : 'تم إيقاف'} جدولة ${jobKey} بنجاح.`, 'ok', `جدولة ${jobKey}`);
      } catch (err) {
        notify(err instanceof Error ? err.message : 'تعذر تعديل الجدولة.', 'err', `جدولة ${jobKey}`);
      } finally {
        setBusyOp(null);
      }
    },
    [jobSettings, setBusyOp, notify]
  );

  const toggleFundSyncSchedule = useCallback(async () => {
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
  }, [fundSyncEnabled, setBusyOp, notify]);

  const runOp = useCallback(
    async (key: string, path: string, label: string) => {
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
    },
    [setBusyOp, appendLog, notify, loadTelemetry]
  );

  return {
    overviewCounts,
    scrapeStatus,
    jobSettings,
    fundSyncEnabled,
    fundSyncLatest,
    fundSyncHistory,
    anyScrapeRunning,
    loadTelemetry,
    switchScraperProvider,
    toggleJobSchedule,
    toggleFundSyncSchedule,
    runOp,
  };
}
