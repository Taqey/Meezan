'use client';

import type { FundSyncRunItem, ScrapeStatusResponse } from '@/components/admin/types';
import { formatDateTime, formatSyncStatus, type ScraperProvider } from '@/components/admin/admin-utils';

interface AdminKpiStripProps {
  overviewCounts: { stocks: number; funds: number; indices: number };
  scrapeStatus: ScrapeStatusResponse | null;
  anyScrapeRunning: boolean;
  fundSyncLatest: FundSyncRunItem | null;
  activeProvider: ScraperProvider;
  inflationRate: string;
}

export function AdminKpiStrip({
  overviewCounts,
  scrapeStatus,
  anyScrapeRunning,
  fundSyncLatest,
  activeProvider,
  inflationRate,
}: AdminKpiStripProps) {
  const lastScrape = scrapeStatus?.lastRun;

  return (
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
  );
}
