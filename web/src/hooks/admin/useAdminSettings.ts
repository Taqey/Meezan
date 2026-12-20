import { useCallback, useEffect, useState } from 'react';
import { apiFetch, formatApiError, unwrapPaginationItems, type PaginatedOrList } from '@/lib/api';
import type { SystemSettingItem } from '@/components/admin/types';
import type { ScraperProvider } from '@/components/admin/admin-utils';

export function useAdminSettings(params: {
  isAdmin: boolean;
  setBusyOp: (op: string | null) => void;
  notify: (text: string, tone?: 'ok' | 'err', logTitle?: string) => void;
}) {
  const { isAdmin, setBusyOp, notify } = params;

  const [settings, setSettings] = useState<SystemSettingItem[]>([]);
  const [settingDrafts, setSettingDrafts] = useState<Record<string, string>>({});
  const [newSetting, setNewSetting] = useState({ key: '', value: '', description: '' });
  const [inflationRate, setInflationRate] = useState('13.9');
  const [rfNet, setRfNet] = useState('20.0');
  const [rfGross, setRfGross] = useState('25.0');
  const [activeProvider, setActiveProvider] = useState<ScraperProvider>('TradingView');

  const loadSettings = useCallback(async () => {
    try {
      const res = await apiFetch<PaginatedOrList<SystemSettingItem>>('/api/admin/settings', { auth: true });
      const rows = unwrapPaginationItems<SystemSettingItem>(res);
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

  useEffect(() => {
    if (!isAdmin) return;
    void Promise.resolve().then(() => loadSettings());
  }, [isAdmin, loadSettings]);

  const upsertSettingValue = useCallback(
    async (key: string, value: string, description?: string | null) => {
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
        notify(formatApiError(err, 'تعذر الحفظ.', true), 'err', 'تحديث ثابت');
      } finally {
        setBusyOp(null);
      }
    },
    [setBusyOp, loadSettings, notify]
  );

  const deleteSetting = useCallback(
    async (key: string) => {
      setBusyOp(`del-${key}`);
      try {
        await apiFetch(`/api/admin/settings/${encodeURIComponent(key)}`, {
          method: 'DELETE',
          auth: true,
        });
        await loadSettings();
        notify(`تم حذف الثابت ${key}.`, 'ok', 'حذف ثابت');
      } catch (err) {
        notify(formatApiError(err, 'تعذر الحذف.', true), 'err', 'حذف ثابت');
      } finally {
        setBusyOp(null);
      }
    },
    [setBusyOp, loadSettings, notify]
  );

  const saveEconomicConstants = useCallback(
    async (e: React.FormEvent) => {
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
        notify(formatApiError(err, 'تعذر حفظ الثوابت.', true), 'err', 'الثوابت الاقتصادية');
      } finally {
        setBusyOp(null);
      }
    },
    [inflationRate, rfNet, rfGross, setBusyOp, loadSettings, notify]
  );

  const saveNewSetting = useCallback(
    async (e: React.FormEvent) => {
      e.preventDefault();
      await upsertSettingValue(newSetting.key, newSetting.value, newSetting.description);
      setNewSetting({ key: '', value: '', description: '' });
    },
    [newSetting, upsertSettingValue]
  );

  return {
    settings,
    settingDrafts,
    setSettingDrafts,
    newSetting,
    setNewSetting,
    inflationRate,
    setInflationRate,
    rfNet,
    setRfNet,
    rfGross,
    setRfGross,
    activeProvider,
    setActiveProvider,
    loadSettings,
    upsertSettingValue,
    deleteSetting,
    saveEconomicConstants,
    saveNewSetting,
  };
}
