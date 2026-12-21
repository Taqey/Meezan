'use client';

import { useCallback, useState } from 'react';
import { AnimatePresence, motion } from 'framer-motion';
import { useAuth } from '@/context/AuthContext';
import { PageTransition } from '@/components/motion/MeezanMotion';
import type { ActivityLogItem } from '@/components/admin/types';
import type { AdminTab } from '@/components/admin/admin-utils';
import { AdminAuthGate } from '@/components/admin/AdminAuthGate';
import { AdminSidebar } from '@/components/admin/AdminSidebar';
import { AdminKpiStrip } from '@/components/admin/AdminKpiStrip';
import { AdminOpsTab } from '@/components/admin/AdminOpsTab';
import { AdminSettingsPanel } from '@/components/admin/AdminSettingsPanel';
import { AdminLearnPanel } from '@/components/admin/AdminLearnPanel';
import { AdminStocksTab } from '@/components/admin/AdminStocksTab';
import { AdminFundsTab } from '@/components/admin/AdminFundsTab';
import { useAdminSettings } from '@/hooks/admin/useAdminSettings';
import { useAdminOps } from '@/hooks/admin/useAdminOps';
import { useAdminStocks } from '@/hooks/admin/useAdminStocks';
import { useAdminFunds } from '@/hooks/admin/useAdminFunds';
import { useAdminLearn } from '@/hooks/admin/useAdminLearn';

export default function AdminPage() {
  const { user, loading, isAdmin, logout } = useAuth();
  const [tab, setTab] = useState<AdminTab>('ops');
  const [statusMsg, setStatusMsg] = useState<{ text: string; tone: 'ok' | 'err' } | null>(null);
  const [busyOp, setBusyOp] = useState<string | null>(null);
  const [logs, setLogs] = useState<ActivityLogItem[]>([]);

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

  const settingsHook = useAdminSettings({ isAdmin, setBusyOp, notify });
  const opsHook = useAdminOps({
    isAdmin,
    busyOp,
    setBusyOp,
    appendLog,
    notify,
    setActiveProvider: settingsHook.setActiveProvider,
    loadSettings: settingsHook.loadSettings,
  });
  const stocksHook = useAdminStocks({ setBusyOp, notify });
  const fundsHook = useAdminFunds({ setBusyOp, notify });
  const learnHook = useAdminLearn({ isAdmin, tab, setBusyOp, notify });

  return (
    <AdminAuthGate loading={loading} isAuthorized={Boolean(user && isAdmin)}>
      <PageTransition className="min-h-screen flex flex-col lg:flex-row bg-[var(--bg)] text-[var(--ink)]">
        <AdminSidebar tab={tab} onSelectTab={setTab} onLogout={logout} />

        <main className="flex-1 min-w-0 p-4 sm:p-7 max-w-6xl">
          <AdminKpiStrip
            overviewCounts={opsHook.overviewCounts}
            scrapeStatus={opsHook.scrapeStatus}
            anyScrapeRunning={opsHook.anyScrapeRunning}
            fundSyncLatest={opsHook.fundSyncLatest}
            activeProvider={settingsHook.activeProvider}
            inflationRate={settingsHook.inflationRate}
          />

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

          <AnimatePresence mode="wait">
          <motion.div
            key={tab}
            initial={{ opacity: 0, y: 10 }}
            animate={{ opacity: 1, y: 0 }}
            exit={{ opacity: 0, y: -6 }}
            transition={{ duration: 0.22, ease: [0.22, 1, 0.36, 1] }}
          >
          {tab === 'ops' && (
            <AdminOpsTab
              activeProvider={settingsHook.activeProvider}
              busyOp={busyOp}
              scrapeStatus={opsHook.scrapeStatus}
              jobSettings={opsHook.jobSettings}
              fundSyncEnabled={opsHook.fundSyncEnabled}
              fundSyncLatest={opsHook.fundSyncLatest}
              fundSyncHistory={opsHook.fundSyncHistory}
              logs={logs}
              onRefreshTelemetry={() => void opsHook.loadTelemetry()}
              onSwitchProvider={(p) => void opsHook.switchScraperProvider(p)}
              onToggleJobSchedule={(k) => void opsHook.toggleJobSchedule(k)}
              onToggleFundSyncSchedule={() => void opsHook.toggleFundSyncSchedule()}
              onRunOp={(k, path, label) => void opsHook.runOp(k, path, label)}
              onClearLogs={() => setLogs([])}
            />
          )}

          {tab === 'stocks' && (
            <AdminStocksTab
              stockQ={stocksHook.stockQ}
              setStockQ={stocksHook.setStockQ}
              onSearchStocks={() => void stocksHook.searchStocks()}
              stockResults={stocksHook.stockResults}
              selectedStock={stocksHook.selectedStock}
              setSelectedStock={stocksHook.setSelectedStock}
              marketPatch={stocksHook.marketPatch}
              setMarketPatch={stocksHook.setMarketPatch}
              onSaveStockFull={stocksHook.saveStockFull}
              busyOp={busyOp}
              bulkPegJson={stocksHook.bulkPegJson}
              setBulkPegJson={stocksHook.setBulkPegJson}
              onImportGrowthPeg={() => void stocksHook.importGrowthPeg()}
              onSyncGrowthPegFromSws={() => void stocksHook.syncGrowthPegFromSws()}
            />
          )}

          {tab === 'funds' && (
            <AdminFundsTab
              fundQ={fundsHook.fundQ}
              setFundQ={fundsHook.setFundQ}
              onSearchFunds={() => void fundsHook.searchFunds()}
              fundResults={fundsHook.fundResults}
              selectedFund={fundsHook.selectedFund}
              setSelectedFund={fundsHook.setSelectedFund}
              onSaveFund={fundsHook.saveFund}
              busyOp={busyOp}
            />
          )}

          {tab === 'settings' && (
            <AdminSettingsPanel
              inflationRate={settingsHook.inflationRate}
              setInflationRate={settingsHook.setInflationRate}
              rfNet={settingsHook.rfNet}
              setRfNet={settingsHook.setRfNet}
              rfGross={settingsHook.rfGross}
              setRfGross={settingsHook.setRfGross}
              busyOp={busyOp}
              onSaveEconomicConstants={settingsHook.saveEconomicConstants}
              newSetting={settingsHook.newSetting}
              setNewSetting={settingsHook.setNewSetting}
              onSaveNewSetting={settingsHook.saveNewSetting}
              settings={settingsHook.settings}
              settingDrafts={settingsHook.settingDrafts}
              setSettingDrafts={settingsHook.setSettingDrafts}
              onUpsertSetting={(k, v, d) => void settingsHook.upsertSettingValue(k, v, d)}
              onDeleteSetting={(k) => void settingsHook.deleteSetting(k)}
            />
          )}

          {tab === 'learn' && (
            <AdminLearnPanel
              newLesson={learnHook.newLesson}
              setNewLesson={learnHook.setNewLesson}
              busyOp={busyOp}
              onCreateLesson={learnHook.createLesson}
              learnRows={learnHook.learnRows}
            />
          )}
          </motion.div>
          </AnimatePresence>
        </main>
      </PageTransition>
    </AdminAuthGate>
  );
}
