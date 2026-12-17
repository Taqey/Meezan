'use client';

import { CheckCircle2, Clock, Database, RefreshCw } from 'lucide-react';
import type { ActivityLogItem, FundSyncRunItem, ScrapeStatusResponse } from '@/components/admin/types';
import { JobControlCard } from '@/components/admin/JobControlCard';
import {
  formatDateTime,
  formatSyncStatus,
  SCRAPER_PROVIDERS,
  type ScraperProvider,
} from '@/components/admin/admin-utils';

interface AdminOpsTabProps {
  activeProvider: ScraperProvider;
  busyOp: string | null;
  scrapeStatus: ScrapeStatusResponse | null;
  jobSettings: Record<string, boolean>;
  fundSyncEnabled: boolean;
  fundSyncLatest: FundSyncRunItem | null;
  fundSyncHistory: FundSyncRunItem[];
  logs: ActivityLogItem[];
  onRefreshTelemetry: () => void;
  onSwitchProvider: (provider: ScraperProvider) => void;
  onToggleJobSchedule: (jobKey: string) => void;
  onToggleFundSyncSchedule: () => void;
  onRunOp: (key: string, path: string, label: string) => void;
  onClearLogs: () => void;
}

export function AdminOpsTab({
  activeProvider,
  busyOp,
  scrapeStatus,
  jobSettings,
  fundSyncEnabled,
  fundSyncLatest,
  fundSyncHistory,
  logs,
  onRefreshTelemetry,
  onSwitchProvider,
  onToggleJobSchedule,
  onToggleFundSyncSchedule,
  onRunOp,
  onClearLogs,
}: AdminOpsTabProps) {
  const liveDailyJob = scrapeStatus?.jobs?.LiveDaily;
  const slowQuarterlyJob = scrapeStatus?.jobs?.SlowQuarterly;
  const snapshotsJob = scrapeStatus?.jobs?.MarketSnapshots;
  const lastScrape = scrapeStatus?.lastRun;

  return (
    <div className="flex flex-col gap-5">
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
            onClick={onRefreshTelemetry}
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
                onClick={() => onSwitchProvider(p.id)}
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
          onToggle={() => onToggleJobSchedule('LiveDaily')}
          onRun={() => onRunOp('run-LiveDaily', '/api/scraping/run?bucket=LiveDaily', 'سحب الأسهم اليومي')}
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
          onToggle={() => onToggleJobSchedule('SlowQuarterly')}
          onRun={() => onRunOp('run-SlowQuarterly', '/api/scraping/run?bucket=SlowQuarterly', 'البيانات الربع سنوية')}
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
          onToggle={() => onToggleJobSchedule('MarketSnapshots')}
          onRun={() => onRunOp('run-MarketSnapshots', '/api/market-snapshots/refresh', 'تحديث المؤشرات')}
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
          onToggle={onToggleFundSyncSchedule}
          onRun={() => onRunOp('run-FundSync', '/api/admin/funds/sync/prices', 'مزامنة أسعار الصناديق')}
        />
      </section>

      <section className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-5">
        <h2 className="text-[15px] font-extrabold mb-3">أدوات صيانة إضافية</h2>
        <div className="flex flex-wrap gap-2.5">
          <button
            type="button"
            disabled={busyOp !== null}
            onClick={() => onRunOp('shariah-recalc', '/api/shariah/recompute-verdicts', 'إعادة حساب الأحكام الشرعية')}
            className="px-4 py-2 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)] text-[13px] font-bold cursor-pointer hover:border-[var(--accent)]"
          >
            إعادة حساب الأحكام الشرعية
          </button>
          <button
            type="button"
            disabled={busyOp !== null}
            onClick={() => onRunOp('funds-full', '/api/admin/funds/sync/run', 'مزامنة الصناديق الشاملة')}
            className="px-4 py-2 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)] text-[13px] font-bold cursor-pointer hover:border-[var(--accent)]"
          >
            مزامنة الصناديق الشاملة
          </button>
          <button
            type="button"
            disabled={busyOp !== null}
            onClick={() => onRunOp('funds-new', '/api/admin/funds/sync/check-new', 'فحص الصناديق الجديدة')}
            className="px-4 py-2 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)] text-[13px] font-bold cursor-pointer hover:border-[var(--accent)]"
          >
            فحص الصناديق الجديدة
          </button>
        </div>
      </section>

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
                onClick={onClearLogs}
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
  );
}
