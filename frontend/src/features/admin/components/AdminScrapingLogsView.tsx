'use client';

import React, { useCallback, useEffect, useState } from 'react';
import {
  CheckCircle2,
  Clock,
  FileSearch,
  FileSpreadsheet,
  PauseCircle,
  Play,
  RefreshCw,
  Search,
  Trash2,
  Upload,
  XCircle,
} from 'lucide-react';
import { formatApiError } from '@meezan/core/api/formatApiError';
import { Num } from '@/components/ui/Num';
import { Spinner } from '@/components/ui/Spinner';
import { adminAuditApi } from '../api/adminAuditApi';
import { adminSyncApi } from '../api/adminSyncApi';
import type {
  AdminAuditDto,
  AdminPermission,
  FinancialStatementDto,
  JobDto,
  StatementQuarter,
  StatementType,
  SyncRunDto,
} from '../api/adminTypes';

export interface AdminScrapingLogsViewProps {
  isDemoPreview: boolean;
  hasPermission: (perm: AdminPermission) => boolean;
}

type LogsTab = 'jobs' | 'statements' | 'sync-runs' | 'audit';

const JOB_LABELS: Record<string, string> = {
  quotes: 'أسعار الأسهم (يومي)',
  indices: 'قيم المؤشرات',
  gold: 'أسعار الذهب 21',
  'fund-prices': 'سحب أسعار الصناديق (الحالية)',
  'fund-gaps': 'تكملة الأسعار الناقصة للصناديق',
  'new-funds': 'بحث عن صناديق جديدة',
  'stock-history': 'تاريخ أسعار الأسهم',
  'index-history': 'تاريخ المؤشرات',
  accounts: 'القوائم المالية والأساسيات',
  shariah: 'نسب ونشاط الشريعة',
};

const PAUSED_JOB_NOTES: Record<string, string> = {
  accounts: 'متوقف مؤقتاً — بانتظار نموذج استخراج القوائم المالية بالذكاء الاصطناعي',
};

const FUND_SYNC_ACTIONS: ReadonlyArray<{
  jobName: 'fund-prices' | 'fund-gaps' | 'new-funds';
  label: string;
  description: string;
}> = [
  {
    jobName: 'fund-prices',
    label: 'سحب أسعار الصناديق (الحالية)',
    description: 'تحديث أحدث سعر وثيقة (NAV) لكل الصناديق النشطة',
  },
  {
    jobName: 'fund-gaps',
    label: 'تكملة الأسعار الناقصة للصناديق',
    description: 'فحص التواريخ الناقصة في السجل التاريخي للصناديق وتكملتها',
  },
  {
    jobName: 'new-funds',
    label: 'بحث عن صناديق جديدة',
    description: 'فحص قائمة الصناديق لاكتشاف أي صناديق جديدة غير مضافة',
  },
];

const AUDIT_ENTITIES = [
  '',
  'Stock',
  'Fund',
  'Index',
  'ShariahVerdict',
  'FinancialStatement',
  'Assumption',
  'GoldPrice',
  'Job',
  'Sync',
  'User',
  'SupportMessage',
  'Lesson',
];

function formatBytes(bytes: number): string {
  if (bytes < 1024) return `${bytes} B`;
  if (bytes < 1024 * 1024) return `${(bytes / 1024).toFixed(1)} KB`;
  return `${(bytes / (1024 * 1024)).toFixed(2)} MB`;
}

function formatDate(iso: string | null): string {
  if (!iso) return '—';
  const d = new Date(iso);
  if (Number.isNaN(d.getTime())) return iso;
  return d.toLocaleString('ar-EG', {
    dateStyle: 'short',
    timeStyle: 'short',
  });
}

export function AdminScrapingLogsView({
  isDemoPreview,
  hasPermission,
}: AdminScrapingLogsViewProps) {
  const canRunJobs = hasPermission('jobs.run');
  const canWriteMarket = hasPermission('market.write');

  const [tab, setTab] = useState<LogsTab>('jobs');
  const [error, setError] = useState<string | null>(null);
  const [notice, setNotice] = useState<string | null>(null);

  // Jobs state
  const [jobs, setJobs] = useState<JobDto[]>([]);
  const [jobsLoading, setJobsLoading] = useState(true);
  const [busyJob, setBusyJob] = useState<string | null>(null);

  // Manual single-stock & single-fund refresh
  const [tickerInput, setTickerInput] = useState('');
  const [fundCodeInput, setFundCodeInput] = useState('');
  const [manualBusy, setManualBusy] = useState(false);

  // Sync runs state
  const [runs, setRuns] = useState<SyncRunDto[]>([]);
  const [runsTotal, setRunsTotal] = useState(0);
  const [runsLoading, setRunsLoading] = useState(false);
  const [runSource, setRunSource] = useState('');
  const [runStatus, setRunStatus] = useState('');
  const [runFrom, setRunFrom] = useState('');
  const [runTo, setRunTo] = useState('');
  const [runSearch, setRunSearch] = useState('');

  // Audit logs state
  const [auditRows, setAuditRows] = useState<AdminAuditDto[]>([]);
  const [auditTotal, setAuditTotal] = useState(0);
  const [auditLoading, setAuditLoading] = useState(false);
  const [auditEntity, setAuditEntity] = useState('');
  const [auditAction, setAuditAction] = useState('');
  const [auditFrom, setAuditFrom] = useState('');
  const [auditTo, setAuditTo] = useState('');

  // Financial statements AI upload scaffold state
  const [statements, setStatements] = useState<FinancialStatementDto[]>([]);
  const [statementsLoading, setStatementsLoading] = useState(false);
  const [stmtFilterTicker, setStmtFilterTicker] = useState('');
  const [stmtTicker, setStmtTicker] = useState('');
  const [stmtYear, setStmtYear] = useState(String(new Date().getFullYear()));
  const [stmtQuarter, setStmtQuarter] = useState<StatementQuarter>('Q4');
  const [stmtType, setStmtType] = useState<StatementType>('Consolidated');
  const [stmtFile, setStmtFile] = useState<File | null>(null);
  const [stmtUploading, setStmtUploading] = useState(false);
  const [stmtDeletingId, setStmtDeletingId] = useState<string | null>(null);

  const loadJobs = useCallback(async () => {
    setJobsLoading(true);
    setError(null);
    if (isDemoPreview) {
      setJobs(
        Object.keys(JOB_LABELS).map((name, idx) => ({
          name,
          isEnabled: name !== 'accounts' && idx < 3,
          schedule: idx === 0 ? '0 16 * * 0-4' : '0 1 * * *',
          isRunning: false,
          lastRunAt: name !== 'accounts' && idx < 3 ? new Date().toISOString() : null,
          lastRunSucceeded: name !== 'accounts' && idx < 3 ? true : null,
        }))
      );
      setJobsLoading(false);
      return;
    }

    try {
      const list = await adminSyncApi.getJobs();
      setJobs(list);
    } catch (err) {
      setError(formatApiError(err, 'تعذّر تحميل وظائف السحب.', true));
    } finally {
      setJobsLoading(false);
    }
  }, [isDemoPreview]);

  const loadRuns = useCallback(async () => {
    setRunsLoading(true);
    setError(null);
    if (isDemoPreview) {
      setRuns([
        {
          source: 'quotes',
          startedAt: new Date(Date.now() - 3600_000).toISOString(),
          finishedAt: new Date(Date.now() - 3592_000).toISOString(),
          succeeded: true,
          updated: 257,
          skipped: 3,
          notes: ['3 tickers had no volume today'],
          durationMs: 8000,
        },
        {
          source: 'gold',
          startedAt: new Date(Date.now() - 7200_000).toISOString(),
          finishedAt: new Date(Date.now() - 7198_500).toISOString(),
          succeeded: false,
          updated: 0,
          skipped: 1,
          notes: ['Unhandled exception (HttpRequestException): Upstream timeout'],
          durationMs: 1500,
        },
      ]);
      setRunsTotal(2);
      setRunsLoading(false);
      return;
    }

    try {
      const res = await adminSyncApi.getSyncRuns({
        source: runSource || undefined,
        status: runStatus || undefined,
        from: runFrom || undefined,
        to: runTo || undefined,
        search: runSearch.trim() || undefined,
        page: 1,
        pageSize: 30,
      });
      setRuns(res.items);
      setRunsTotal(res.totalItems);
    } catch (err) {
      setError(formatApiError(err, 'تعذّر تحميل سجل عمليات السحب.', true));
    } finally {
      setRunsLoading(false);
    }
  }, [isDemoPreview, runFrom, runSearch, runSource, runStatus, runTo]);

  const loadAudit = useCallback(async () => {
    setAuditLoading(true);
    setError(null);
    if (isDemoPreview) {
      setAuditRows([
        {
          entity: 'Assumption',
          entityId: 'inflation',
          action: 'updated',
          changedBy: 'super-admin',
          changedAt: new Date().toISOString(),
          before: '{"value":24.5}',
          after: '{"value":23.0}',
        },
        {
          entity: 'User',
          entityId: 'usr-104',
          action: 'updated',
          changedBy: 'super-admin',
          changedAt: new Date(Date.now() - 1800_000).toISOString(),
          before: '{"role":"User"}',
          after: '{"role":"MarketOps"}',
        },
      ]);
      setAuditTotal(2);
      setAuditLoading(false);
      return;
    }

    try {
      const res = await adminAuditApi.getAuditLogs({
        entity: auditEntity || undefined,
        action: auditAction || undefined,
        from: auditFrom || undefined,
        to: auditTo || undefined,
        page: 1,
        pageSize: 30,
      });
      setAuditRows(res.items);
      setAuditTotal(res.totalItems);
    } catch (err) {
      setError(formatApiError(err, 'تعذّر تحميل سجل التعديلات (Audit Log).', true));
    } finally {
      setAuditLoading(false);
    }
  }, [auditAction, auditEntity, auditFrom, auditTo, isDemoPreview]);

  const loadStatements = useCallback(async () => {
    setStatementsLoading(true);
    setError(null);
    if (isDemoPreview) {
      setStatements([
        {
          id: 'demo-stmt-1',
          ticker: 'COMI',
          year: 2025,
          quarter: 'Q4',
          statementType: 'Consolidated',
          fileName: 'COMI-FY2025-Consolidated.pdf',
          contentType: 'application/pdf',
          fileSizeBytes: 1_450_000,
          status: 'PendingExtraction',
          uploadedAt: new Date().toISOString(),
          uploadedBy: 'super-admin',
        },
      ]);
      setStatementsLoading(false);
      return;
    }

    try {
      const list = await adminSyncApi.getStatements(stmtFilterTicker);
      setStatements(list);
    } catch (err) {
      setError(formatApiError(err, 'تعذّر تحميل القوائم المالية المرفوعة.', true));
    } finally {
      setStatementsLoading(false);
    }
  }, [isDemoPreview, stmtFilterTicker]);

  useEffect(() => {
    if (tab === 'jobs') void loadJobs();
    if (tab === 'statements') void loadStatements();
    if (tab === 'sync-runs') void loadRuns();
    if (tab === 'audit') void loadAudit();
  }, [loadAudit, loadJobs, loadRuns, loadStatements, tab]);

  async function handleToggleJob(job: JobDto) {
    if (!canRunJobs || isDemoPreview) return;
    setBusyJob(job.name);
    setError(null);
    setNotice(null);
    try {
      await adminSyncApi.updateJob(job.name, !job.isEnabled, job.schedule);
      setNotice(`تم ${!job.isEnabled ? 'تشغيل' : 'إيقاف'} الوظيفة (${job.name}).`);
      await loadJobs();
    } catch (err) {
      setError(formatApiError(err, 'تعذّر تعديل حالة الوظيفة.', true));
    } finally {
      setBusyJob(null);
    }
  }

  async function handleRunJobByName(name: string) {
    if (!canRunJobs || isDemoPreview) return;
    setBusyJob(name);
    setError(null);
    setNotice(null);
    try {
      await adminSyncApi.runJob(name);
      setNotice(`بدأ تشغيل السحب الفوري لـ (${JOB_LABELS[name] ?? name}) في الخلفية.`);
      await loadJobs();
    } catch (err) {
      setError(formatApiError(err, 'تعذّر تشغيل الوظيفة الآن.', true));
    } finally {
      setBusyJob(null);
    }
  }

  async function handleUploadStatement(e: React.FormEvent<HTMLFormElement>) {
    e.preventDefault();
    const ticker = stmtTicker.trim().toUpperCase();
    const yearNum = Number.parseInt(stmtYear, 10);
    if (!ticker || Number.isNaN(yearNum) || !stmtFile || !canWriteMarket || isDemoPreview) return;

    setStmtUploading(true);
    setError(null);
    setNotice(null);
    try {
      const saved = await adminSyncApi.uploadStatement({
        ticker,
        year: yearNum,
        quarter: stmtQuarter,
        statementType: stmtType,
        file: stmtFile,
      });
      setNotice(
        `تم رفع القائمة المالية لـ ${saved.ticker} (${saved.year} ${saved.quarter} - ${saved.statementType === 'Consolidated' ? 'مجمع' : 'مستقل'}) بنجاح.`
      );
      setStmtTicker('');
      setStmtFile(null);
      await loadStatements();
    } catch (err) {
      setError(formatApiError(err, 'تعذّر رفع ملف القائمة المالية.', true));
    } finally {
      setStmtUploading(false);
    }
  }

  async function handleDeleteStatement(id: string) {
    if (!canWriteMarket || isDemoPreview) return;
    setStmtDeletingId(id);
    setError(null);
    setNotice(null);
    try {
      await adminSyncApi.deleteStatement(id);
      setNotice('تم حذف ملف القائمة المالية بنجاح.');
      await loadStatements();
    } catch (err) {
      setError(formatApiError(err, 'تعذّر حذف القائمة المالية.', true));
    } finally {
      setStmtDeletingId(null);
    }
  }

  async function handleRunJob(job: JobDto) {
    await handleRunJobByName(job.name);
  }

  async function handleManualStockRefresh(e: React.FormEvent<HTMLFormElement>) {
    e.preventDefault();
    const tickers = tickerInput
      .split(/[,\s]+/)
      .map((s) => s.trim().toUpperCase())
      .filter(Boolean);
    if (tickers.length === 0 || !canWriteMarket || isDemoPreview) return;

    setManualBusy(true);
    setError(null);
    setNotice(null);
    try {
      const result = await adminSyncApi.refreshStocks(tickers);
      setNotice(
        `تم تحديث ${result.updated} سهم بنجاح (تم تخطي ${result.skipped}).`
      );
      setTickerInput('');
    } catch (err) {
      setError(formatApiError(err, 'تعذّر تحديث أسعار الأسهم.', true));
    } finally {
      setManualBusy(false);
    }
  }

  async function handleManualFundRefresh(e: React.FormEvent<HTMLFormElement>) {
    e.preventDefault();
    const code = fundCodeInput.trim().toUpperCase();
    if (!code || !canWriteMarket || isDemoPreview) return;

    setManualBusy(true);
    setError(null);
    setNotice(null);
    try {
      const result = await adminSyncApi.refreshFund(code);
      setNotice(
        `تم تحديث الصندوق ${code}: محدّث ${result.updated}، متخطّى ${result.skipped}.`
      );
      setFundCodeInput('');
    } catch (err) {
      setError(formatApiError(err, `تعذّر تحديث سعر الصندوق ${code}.`, true));
    } finally {
      setManualBusy(false);
    }
  }

  return (
    <div className="space-y-6">
      <div className="flex flex-wrap items-center justify-between gap-3">
        <div>
          <h1 className="text-xl sm:text-2xl font-bold text-[#06150F]">
            مركز السحب والسجلات الموحدة
          </h1>
          <p className="text-sm text-slate-600 mt-0.5">
            إدارة الوظائف المجدولة بتوقيت القاهرة، ورفع القوائم المالية، وسجل عمليات السحب والتعديلات
          </p>
        </div>

        <div className="inline-flex flex-wrap rounded-xl bg-slate-200/70 p-1">
          {(
            [
              { id: 'jobs', label: `الوظائف (${Object.keys(JOB_LABELS).length})` },
              { id: 'statements', label: 'القوائم المالية (AI)' },
              { id: 'sync-runs', label: 'سجل السحب' },
              { id: 'audit', label: 'سجل التعديلات' },
            ] as const
          ).map((t) => (
            <button
              key={t.id}
              type="button"
              onClick={() => setTab(t.id)}
              className={`min-h-[40px] px-4 rounded-lg text-xs sm:text-sm font-semibold transition-colors cursor-pointer ${
                tab === t.id
                  ? 'bg-[#06281E] text-white shadow-2xs'
                  : 'text-slate-700 hover:text-[#06150F]'
              }`}
            >
              {t.label}
            </button>
          ))}
        </div>
      </div>

      {error ? (
        <div
          role="alert"
          className="rounded-2xl border border-[#FF5B47]/30 bg-[#FF5B47]/10 p-4 text-sm text-[#9A1B0E]"
        >
          {error}
        </div>
      ) : null}

      {notice ? (
        <div
          role="status"
          className="rounded-2xl border border-emerald-300 bg-emerald-50 p-4 text-sm text-emerald-900"
        >
          {notice}
        </div>
      ) : null}

      {tab === 'jobs' ? (
        <div className="space-y-5">
          {canRunJobs ? (
            <div className="rounded-2xl bg-white border border-slate-200 p-4 space-y-3">
              <div>
                <h2 className="text-sm font-bold text-[#06150F]">
                  عمليات سحب الصناديق (3 أوامر منفصلة)
                </h2>
                <p className="text-xs text-slate-500 mt-0.5">
                  تشغيل كل مهمة للصناديق بشكل مستقل حسب الحاجة
                </p>
              </div>
              <div className="grid grid-cols-1 md:grid-cols-3 gap-3">
                {FUND_SYNC_ACTIONS.map((action) => {
                  const jobState = jobs.find((j) => j.name === action.jobName);
                  const isRunning = jobState?.isRunning ?? false;
                  return (
                    <div
                      key={action.jobName}
                      className="rounded-xl border border-slate-200 bg-slate-50/60 p-3.5 flex flex-col justify-between gap-3"
                    >
                      <div>
                        <div className="text-sm font-bold text-[#06150F]">{action.label}</div>
                        <p className="text-xs text-slate-600 mt-1">{action.description}</p>
                        <div className="text-[11px] font-mono text-slate-400 mt-1" dir="ltr">
                          {action.jobName}
                        </div>
                      </div>
                      <button
                        type="button"
                        disabled={busyJob === action.jobName || isRunning || isDemoPreview}
                        onClick={() => void handleRunJobByName(action.jobName)}
                        className="min-h-[40px] w-full inline-flex items-center justify-center gap-1.5 px-3 rounded-lg bg-[#10B981] hover:bg-[#059669] disabled:opacity-50 text-[#06150F] text-xs font-bold cursor-pointer transition-colors"
                      >
                        <Play className="h-3.5 w-3.5" />
                        {isRunning ? 'شغّال الآن...' : action.label}
                      </button>
                    </div>
                  );
                })}
              </div>
            </div>
          ) : null}

          {canWriteMarket ? (
            <div className="grid grid-cols-1 lg:grid-cols-2 gap-4">
              <form
                onSubmit={handleManualStockRefresh}
                className="rounded-2xl bg-white border border-slate-200 p-4 flex flex-wrap items-end gap-3"
              >
                <div className="flex-1 min-w-[180px]">
                  <label
                    htmlFor="manual-stock-tickers"
                    className="block text-xs font-bold text-slate-700 mb-1.5"
                  >
                    سحب فوري لأسهم محددة (مثال: COMI, TMGH)
                  </label>
                  <input
                    id="manual-stock-tickers"
                    type="text"
                    dir="ltr"
                    value={tickerInput}
                    onChange={(e) => setTickerInput(e.target.value)}
                    placeholder="COMI, ETEL, HRHO"
                    className="w-full min-h-[44px] rounded-xl border border-slate-300 px-3 text-sm"
                  />
                </div>
                <button
                  type="submit"
                  disabled={manualBusy || !tickerInput.trim() || isDemoPreview}
                  className="min-h-[44px] px-4 rounded-xl bg-[#06281E] hover:bg-[#0B3D2E] disabled:bg-slate-200 disabled:text-slate-600 text-white text-sm font-bold cursor-pointer disabled:cursor-not-allowed transition-colors"
                >
                  سحب الأسهم
                </button>
              </form>

              <form
                onSubmit={handleManualFundRefresh}
                className="rounded-2xl bg-white border border-slate-200 p-4 flex flex-wrap items-end gap-3"
              >
                <div className="flex-1 min-w-[180px]">
                  <label
                    htmlFor="manual-fund-code"
                    className="block text-xs font-bold text-slate-700 mb-1.5"
                  >
                    سحب فوري لصندوق واحد (كود الصندوق)
                  </label>
                  <input
                    id="manual-fund-code"
                    type="text"
                    dir="ltr"
                    value={fundCodeInput}
                    onChange={(e) => setFundCodeInput(e.target.value)}
                    placeholder="AZG"
                    className="w-full min-h-[44px] rounded-xl border border-slate-300 px-3 text-sm"
                  />
                </div>
                <button
                  type="submit"
                  disabled={manualBusy || !fundCodeInput.trim() || isDemoPreview}
                  className="min-h-[44px] px-4 rounded-xl bg-[#06281E] hover:bg-[#0B3D2E] disabled:bg-slate-200 disabled:text-slate-600 text-white text-sm font-bold cursor-pointer disabled:cursor-not-allowed transition-colors"
                >
                  سحب الصندوق
                </button>
              </form>
            </div>
          ) : null}

          <div className="rounded-2xl bg-white border border-slate-200 overflow-hidden">
            <div className="flex items-center justify-between px-5 py-4 border-b border-slate-200">
              <h2 className="text-sm font-bold text-[#06150F]">الوظائف المجدولة (توقيت القاهرة)</h2>
              <button
                type="button"
                onClick={() => void loadJobs()}
                className="inline-flex items-center gap-1.5 text-xs font-semibold text-slate-600 hover:text-[#06150F] cursor-pointer"
              >
                <RefreshCw className={`h-3.5 w-3.5 ${jobsLoading ? 'animate-spin' : ''}`} />
                تحديث
              </button>
            </div>

            {jobsLoading ? (
              <div className="flex justify-center py-12">
                <Spinner size={28} />
              </div>
            ) : (
              <div className="overflow-x-auto">
                <table className="w-full text-sm text-right">
                  <thead className="bg-slate-50 text-xs text-slate-600 border-b border-slate-200">
                    <tr>
                      <th className="px-4 py-3 font-semibold">الوظيفة</th>
                      <th className="px-4 py-3 font-semibold">الجدول (Cron)</th>
                      <th className="px-4 py-3 font-semibold">آخر تشغيل</th>
                      <th className="px-4 py-3 font-semibold">الحالة</th>
                      {canRunJobs ? (
                        <th className="px-4 py-3 font-semibold">التحكم</th>
                      ) : null}
                    </tr>
                  </thead>
                  <tbody className="divide-y divide-slate-100">
                    {jobs.map((job) => (
                      <tr key={job.name} className="hover:bg-slate-50/70">
                        <td className="px-4 py-3.5">
                          <div className="flex flex-wrap items-center gap-2">
                            <span className="font-bold text-[#06150F]">
                              {JOB_LABELS[job.name] ?? job.name}
                            </span>
                            {PAUSED_JOB_NOTES[job.name] ? (
                              <span className="inline-flex items-center gap-1 rounded-full bg-amber-50 border border-amber-200 px-2 py-0.5 text-[11px] font-semibold text-amber-800">
                                <PauseCircle className="h-3 w-3" />
                                متوقف بانتظار نموذج AI
                              </span>
                            ) : null}
                          </div>
                          <div className="text-xs font-mono text-slate-500" dir="ltr">
                            {job.name}
                          </div>
                          {PAUSED_JOB_NOTES[job.name] ? (
                            <div className="text-[11px] text-amber-700 mt-0.5">
                              {PAUSED_JOB_NOTES[job.name]}
                            </div>
                          ) : null}
                        </td>
                        <td className="px-4 py-3.5">
                          <span
                            dir="ltr"
                            className="inline-flex items-center gap-1.5 rounded-lg bg-slate-100 px-2.5 py-1 text-xs font-mono text-slate-700"
                          >
                            <Clock className="h-3.5 w-3.5 text-slate-500" />
                            {job.schedule}
                          </span>
                        </td>
                        <td className="px-4 py-3.5 text-xs text-slate-600">
                          {formatDate(job.lastRunAt)}
                        </td>
                        <td className="px-4 py-3.5">
                          {job.isRunning ? (
                            <span className="inline-flex items-center gap-1.5 rounded-full bg-blue-50 px-2.5 py-1 text-xs font-semibold text-blue-700">
                              <Spinner size={12} /> شغّال الآن
                            </span>
                          ) : job.lastRunSucceeded === true ? (
                            <span className="inline-flex items-center gap-1 rounded-full bg-emerald-50 px-2.5 py-1 text-xs font-semibold text-emerald-700">
                              <CheckCircle2 className="h-3.5 w-3.5" /> نجح
                            </span>
                          ) : job.lastRunSucceeded === false ? (
                            <span className="inline-flex items-center gap-1 rounded-full bg-[#FF5B47]/15 px-2.5 py-1 text-xs font-semibold text-[#B42318]">
                              <XCircle className="h-3.5 w-3.5" /> فشل
                            </span>
                          ) : (
                            <span className="inline-flex items-center rounded-full bg-slate-100 px-2.5 py-1 text-xs font-semibold text-slate-600">
                              لم يعمل بعد
                            </span>
                          )}
                        </td>
                        {canRunJobs ? (
                          <td className="px-4 py-3.5">
                            <div className="flex flex-wrap items-center gap-2">
                              <button
                                type="button"
                                disabled={busyJob === job.name || isDemoPreview}
                                onClick={() => void handleToggleJob(job)}
                                className={`min-h-[36px] px-3 rounded-lg text-xs font-bold border transition-colors cursor-pointer disabled:opacity-50 ${
                                  job.isEnabled
                                    ? 'bg-emerald-50 border-emerald-300 text-emerald-800 hover:bg-emerald-100'
                                    : 'bg-slate-100 border-slate-300 text-slate-700 hover:bg-slate-200'
                                }`}
                              >
                                {job.isEnabled ? 'مفعّل (ON)' : 'متوقف (OFF)'}
                              </button>
                              <button
                                type="button"
                                disabled={
                                  busyJob === job.name || job.isRunning || isDemoPreview
                                }
                                onClick={() => void handleRunJob(job)}
                                className="min-h-[36px] inline-flex items-center gap-1.5 px-3 rounded-lg bg-[#10B981] hover:bg-[#059669] disabled:opacity-50 text-[#06150F] text-xs font-bold cursor-pointer"
                              >
                                <Play className="h-3.5 w-3.5" />
                                اسحب دلوقتي
                              </button>
                            </div>
                          </td>
                        ) : null}
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>
            )}
          </div>
        </div>
      ) : null}

      {tab === 'statements' ? (
        <div className="space-y-5">
          <div className="rounded-2xl border border-amber-200 bg-amber-50/70 p-4 text-sm text-amber-900">
            <div className="font-bold">السحب التلقائي للقوائم المالية (accounts) متوقف افتراضياً</div>
            <p className="text-xs mt-1 text-amber-800">
              ارفع هنا ملفات القوائم المالية (PDF أو Excel) مصنّفة برمز السهم والسنة والربع ونوع
              القائمة (مجمّع / مستقل) لتجهيزها لنموذج الاستخراج بالذكاء الاصطناعي.
            </p>
          </div>

          {canWriteMarket ? (
            <form
              onSubmit={handleUploadStatement}
              className="rounded-2xl bg-white border border-slate-200 p-5 space-y-4"
            >
              <div className="flex items-center gap-2 text-sm font-bold text-[#06150F]">
                <FileSpreadsheet className="h-4 w-4 text-[#059669]" />
                رفع قائمة مالية جديدة (PDF / Excel)
              </div>

              <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-5 gap-3">
                <div>
                  <label
                    htmlFor="stmt-ticker"
                    className="block text-xs font-bold text-slate-700 mb-1"
                  >
                    رمز السهم (Ticker)
                  </label>
                  <input
                    id="stmt-ticker"
                    type="text"
                    dir="ltr"
                    required
                    value={stmtTicker}
                    onChange={(e) => setStmtTicker(e.target.value)}
                    placeholder="COMI"
                    className="w-full min-h-[42px] rounded-xl border border-slate-300 px-3 text-sm"
                  />
                </div>

                <div>
                  <label
                    htmlFor="stmt-year"
                    className="block text-xs font-bold text-slate-700 mb-1"
                  >
                    السنة
                  </label>
                  <input
                    id="stmt-year"
                    type="number"
                    dir="ltr"
                    min={2000}
                    max={2100}
                    required
                    value={stmtYear}
                    onChange={(e) => setStmtYear(e.target.value)}
                    className="w-full min-h-[42px] rounded-xl border border-slate-300 px-3 text-sm"
                  />
                </div>

                <div>
                  <label
                    htmlFor="stmt-quarter"
                    className="block text-xs font-bold text-slate-700 mb-1"
                  >
                    الربع
                  </label>
                  <select
                    id="stmt-quarter"
                    value={stmtQuarter}
                    onChange={(e) => setStmtQuarter(e.target.value as StatementQuarter)}
                    className="w-full min-h-[42px] rounded-xl border border-slate-300 px-3 text-sm bg-white"
                  >
                    <option value="Q1">Q1 (الربع الأول)</option>
                    <option value="Q2">Q2 (الربع الثاني)</option>
                    <option value="Q3">Q3 (الربع الثالث)</option>
                    <option value="Q4">Q4 (الربع الرابع / السنوي)</option>
                  </select>
                </div>

                <div>
                  <label
                    htmlFor="stmt-type"
                    className="block text-xs font-bold text-slate-700 mb-1"
                  >
                    نوع القائمة
                  </label>
                  <select
                    id="stmt-type"
                    value={stmtType}
                    onChange={(e) => setStmtType(e.target.value as StatementType)}
                    className="w-full min-h-[42px] rounded-xl border border-slate-300 px-3 text-sm bg-white"
                  >
                    <option value="Consolidated">مجمّع (Consolidated)</option>
                    <option value="Standalone">مستقل (Standalone)</option>
                  </select>
                </div>

                <div>
                  <label
                    htmlFor="stmt-file"
                    className="block text-xs font-bold text-slate-700 mb-1"
                  >
                    الملف (PDF / XLSX / XLS / CSV)
                  </label>
                  <input
                    id="stmt-file"
                    type="file"
                    accept=".pdf,.xlsx,.xls,.csv"
                    onChange={(e) => setStmtFile(e.target.files?.[0] ?? null)}
                    className="w-full min-h-[42px] rounded-xl border border-slate-300 px-2.5 py-2 text-xs bg-white"
                  />
                </div>
              </div>

              <div className="flex justify-end">
                <button
                  type="submit"
                  disabled={stmtUploading || !stmtTicker.trim() || !stmtFile || isDemoPreview}
                  className="min-h-[44px] inline-flex items-center gap-2 px-5 rounded-xl bg-[#10B981] hover:bg-[#059669] disabled:opacity-50 text-[#06150F] text-sm font-bold cursor-pointer disabled:cursor-not-allowed transition-colors"
                >
                  <Upload className="h-4 w-4" />
                  {stmtUploading ? 'جاري الرفع...' : 'رفع وتسجيل القائمة'}
                </button>
              </div>
            </form>
          ) : null}

          <div className="rounded-2xl bg-white border border-slate-200 overflow-hidden">
            <div className="flex flex-wrap items-center justify-between gap-3 px-5 py-4 border-b border-slate-200">
              <h2 className="text-sm font-bold text-[#06150F]">
                القوائم المالية المسجّلة (<Num>{statements.length}</Num>)
              </h2>
              <div className="flex items-center gap-2">
                <input
                  type="text"
                  dir="ltr"
                  aria-label="تصفية برمز السهم"
                  value={stmtFilterTicker}
                  onChange={(e) => setStmtFilterTicker(e.target.value)}
                  placeholder="تصفية: COMI"
                  className="min-h-[36px] w-32 rounded-lg border border-slate-300 px-2.5 text-xs"
                />
                <button
                  type="button"
                  onClick={() => void loadStatements()}
                  className="min-h-[36px] inline-flex items-center gap-1.5 px-3 rounded-lg bg-[#06281E] text-white text-xs font-bold cursor-pointer"
                >
                  <RefreshCw className={`h-3.5 w-3.5 ${statementsLoading ? 'animate-spin' : ''}`} />
                  تحديث
                </button>
              </div>
            </div>

            {statementsLoading ? (
              <div className="flex justify-center py-12">
                <Spinner size={28} />
              </div>
            ) : statements.length === 0 ? (
              <div className="py-12 text-center text-sm text-slate-500">
                لا توجد قوائم مالية مرفوعة بعد.
              </div>
            ) : (
              <div className="overflow-x-auto">
                <table className="w-full text-sm text-right">
                  <thead className="bg-slate-50 text-xs text-slate-600 border-b border-slate-200">
                    <tr>
                      <th className="px-4 py-3 font-semibold">السهم</th>
                      <th className="px-4 py-3 font-semibold">الفترة</th>
                      <th className="px-4 py-3 font-semibold">النوع</th>
                      <th className="px-4 py-3 font-semibold">الملف</th>
                      <th className="px-4 py-3 font-semibold">الحالة</th>
                      <th className="px-4 py-3 font-semibold">تاريخ الرفع</th>
                      {canWriteMarket ? <th className="px-4 py-3 font-semibold">إجراء</th> : null}
                    </tr>
                  </thead>
                  <tbody className="divide-y divide-slate-100">
                    {statements.map((stmt) => (
                      <tr key={stmt.id} className="hover:bg-slate-50/70">
                        <td className="px-4 py-3 font-mono font-bold text-[#06150F]" dir="ltr">
                          {stmt.ticker}
                        </td>
                        <td className="px-4 py-3 font-mono text-xs text-slate-700" dir="ltr">
                          {stmt.year} {stmt.quarter}
                        </td>
                        <td className="px-4 py-3 text-xs">
                          <span className="rounded-full bg-slate-100 px-2.5 py-0.5 font-semibold text-slate-700">
                            {stmt.statementType === 'Consolidated' ? 'مجمّع' : 'مستقل'}
                          </span>
                        </td>
                        <td className="px-4 py-3 text-xs">
                          <div className="font-mono text-slate-800" dir="ltr">
                            {stmt.fileName}
                          </div>
                          <div className="text-[11px] text-slate-500" dir="ltr">
                            {formatBytes(stmt.fileSizeBytes)}
                          </div>
                        </td>
                        <td className="px-4 py-3">
                          <span className="inline-flex items-center rounded-full bg-amber-50 px-2.5 py-0.5 text-xs font-semibold text-amber-800">
                            {stmt.status === 'PendingExtraction'
                              ? 'بانتظار الاستخراج (AI)'
                              : stmt.status}
                          </span>
                        </td>
                        <td className="px-4 py-3 text-xs text-slate-600">
                          {formatDate(stmt.uploadedAt)}
                        </td>
                        {canWriteMarket ? (
                          <td className="px-4 py-3">
                            <button
                              type="button"
                              disabled={stmtDeletingId === stmt.id || isDemoPreview}
                              onClick={() => void handleDeleteStatement(stmt.id)}
                              aria-label={`حذف ${stmt.fileName}`}
                              className="min-h-[34px] inline-flex items-center gap-1 px-2.5 rounded-lg border border-red-200 bg-red-50 hover:bg-red-100 disabled:opacity-50 text-red-700 text-xs font-bold cursor-pointer"
                            >
                              <Trash2 className="h-3.5 w-3.5" />
                              حذف
                            </button>
                          </td>
                        ) : null}
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>
            )}
          </div>
        </div>
      ) : null}

      {tab === 'sync-runs' ? (
        <div className="space-y-4">
          <div className="rounded-2xl bg-white border border-slate-200 p-4 grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-5 gap-3">
            <select
              aria-label="المصدر"
              value={runSource}
              onChange={(e) => setRunSource(e.target.value)}
              className="min-h-[42px] rounded-xl border border-slate-300 px-3 text-sm bg-white"
            >
              <option value="">كل المصادر</option>
              {Object.keys(JOB_LABELS).map((k) => (
                <option key={k} value={k}>
                  {k}
                </option>
              ))}
            </select>

            <select
              aria-label="الحالة"
              value={runStatus}
              onChange={(e) => setRunStatus(e.target.value)}
              className="min-h-[42px] rounded-xl border border-slate-300 px-3 text-sm bg-white"
            >
              <option value="">كل الحالات</option>
              <option value="succeeded">ناجح (succeeded)</option>
              <option value="partial">جزئي (partial)</option>
              <option value="failed">فشل (failed)</option>
            </select>

            <input
              type="date"
              aria-label="من تاريخ"
              value={runFrom}
              onChange={(e) => setRunFrom(e.target.value)}
              className="min-h-[42px] rounded-xl border border-slate-300 px-3 text-sm"
            />

            <input
              type="date"
              aria-label="إلى تاريخ"
              value={runTo}
              onChange={(e) => setRunTo(e.target.value)}
              className="min-h-[42px] rounded-xl border border-slate-300 px-3 text-sm"
            />

            <div className="flex gap-2">
              <div className="relative flex-1">
                <Search className="h-4 w-4 text-slate-400 absolute right-3 top-1/2 -translate-y-1/2" />
                <input
                  type="text"
                  value={runSearch}
                  onChange={(e) => setRunSearch(e.target.value)}
                  placeholder="بحث في الأخطاء..."
                  className="w-full min-h-[42px] rounded-xl border border-slate-300 pr-9 pl-3 text-sm"
                />
              </div>
              <button
                type="button"
                onClick={() => void loadRuns()}
                className="min-h-[42px] px-3 rounded-xl bg-[#06281E] text-white text-xs font-bold cursor-pointer"
              >
                تطبيق
              </button>
            </div>
          </div>

          <div className="rounded-2xl bg-white border border-slate-200 overflow-hidden">
            <div className="px-5 py-3.5 border-b border-slate-200 text-xs font-semibold text-slate-600">
              إجمالي السجلات: <Num>{runsTotal}</Num>
            </div>
            {runsLoading ? (
              <div className="flex justify-center py-12">
                <Spinner size={28} />
              </div>
            ) : runs.length === 0 ? (
              <div className="py-12 text-center text-sm text-slate-500">
                لا توجد عمليات سحب مطابقة للفلاتر الحالية.
              </div>
            ) : (
              <div className="divide-y divide-slate-100">
                {runs.map((run, idx) => (
                  <div key={`${run.source}-${run.startedAt}-${idx}`} className="p-4 space-y-2">
                    <div className="flex flex-wrap items-center justify-between gap-2">
                      <div className="flex items-center gap-2.5">
                        <span
                          className={`inline-flex items-center gap-1 rounded-full px-2.5 py-0.5 text-xs font-bold ${
                            run.succeeded
                              ? 'bg-emerald-50 text-emerald-700'
                              : 'bg-[#FF5B47]/15 text-[#B42318]'
                          }`}
                        >
                          {run.succeeded ? 'نجح' : 'فشل'}
                        </span>
                        <span className="font-mono text-sm font-bold text-[#06150F]" dir="ltr">
                          {run.source}
                        </span>
                        <span className="text-xs text-slate-500">
                          {formatDate(run.startedAt)}
                        </span>
                      </div>
                      <div className="flex items-center gap-3 text-xs text-slate-600">
                        <span>
                          محدّث: <strong className="text-emerald-700"><Num>{run.updated}</Num></strong>
                        </span>
                        <span>
                          متخطّى: <strong className="text-amber-700"><Num>{run.skipped}</Num></strong>
                        </span>
                        <span>
                          المدة: <Num>{(run.durationMs / 1000).toFixed(1)}s</Num>
                        </span>
                      </div>
                    </div>
                    {run.notes.length > 0 ? (
                      <ul className="rounded-xl bg-slate-50 border border-slate-200/80 p-3 text-xs text-slate-700 space-y-1 font-mono" dir="ltr">
                        {run.notes.slice(0, 6).map((note, nIdx) => (
                          <li key={nIdx} className="break-words">
                            • {note}
                          </li>
                        ))}
                      </ul>
                    ) : null}
                  </div>
                ))}
              </div>
            )}
          </div>
        </div>
      ) : null}

      {tab === 'audit' ? (
        <div className="space-y-4">
          <div className="rounded-2xl bg-white border border-slate-200 p-4 grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-5 gap-3">
            <select
              aria-label="الكيان"
              value={auditEntity}
              onChange={(e) => setAuditEntity(e.target.value)}
              className="min-h-[42px] rounded-xl border border-slate-300 px-3 text-sm bg-white"
            >
              {AUDIT_ENTITIES.map((ent) => (
                <option key={ent || 'all'} value={ent}>
                  {ent || 'كل الكيانات'}
                </option>
              ))}
            </select>

            <select
              aria-label="نوع العملية"
              value={auditAction}
              onChange={(e) => setAuditAction(e.target.value)}
              className="min-h-[42px] rounded-xl border border-slate-300 px-3 text-sm bg-white"
            >
              <option value="">كل العمليات</option>
              <option value="created">إنشاء (created)</option>
              <option value="updated">تعديل (updated)</option>
              <option value="deleted">حذف (deleted)</option>
            </select>

            <input
              type="date"
              aria-label="من تاريخ"
              value={auditFrom}
              onChange={(e) => setAuditFrom(e.target.value)}
              className="min-h-[42px] rounded-xl border border-slate-300 px-3 text-sm"
            />

            <input
              type="date"
              aria-label="إلى تاريخ"
              value={auditTo}
              onChange={(e) => setAuditTo(e.target.value)}
              className="min-h-[42px] rounded-xl border border-slate-300 px-3 text-sm"
            />

            <button
              type="button"
              onClick={() => void loadAudit()}
              className="min-h-[42px] inline-flex items-center justify-center gap-2 rounded-xl bg-[#06281E] text-white text-sm font-bold cursor-pointer"
            >
              <FileSearch className="h-4 w-4" />
              تصفية السجل
            </button>
          </div>

          <div className="rounded-2xl bg-white border border-slate-200 overflow-hidden">
            <div className="px-5 py-3.5 border-b border-slate-200 text-xs font-semibold text-slate-600">
              إجمالي سجلات التدقيق: <Num>{auditTotal}</Num>
            </div>
            {auditLoading ? (
              <div className="flex justify-center py-12">
                <Spinner size={28} />
              </div>
            ) : auditRows.length === 0 ? (
              <div className="py-12 text-center text-sm text-slate-500">
                لا توجد تعديلات مسجّلة في هذا النطاق.
              </div>
            ) : (
              <div className="divide-y divide-slate-100">
                {auditRows.map((row, idx) => (
                  <div key={`${row.entityId}-${row.changedAt}-${idx}`} className="p-4 space-y-2">
                    <div className="flex flex-wrap items-center justify-between gap-2 text-xs">
                      <div className="flex items-center gap-2">
                        <span className="rounded-md bg-slate-100 px-2 py-0.5 font-mono font-bold text-[#06150F]">
                          {row.entity ?? 'Entity'}
                        </span>
                        <span className="font-mono text-slate-700" dir="ltr">
                          #{row.entityId}
                        </span>
                        {row.action ? (
                          <span className="rounded-full bg-emerald-50 px-2 py-0.5 font-semibold text-emerald-700">
                            {row.action}
                          </span>
                        ) : null}
                      </div>
                      <div className="text-slate-500">
                        بواسطة <span className="font-mono">{row.changedBy}</span> •{' '}
                        {formatDate(row.changedAt)}
                      </div>
                    </div>
                    <div className="grid grid-cols-1 md:grid-cols-2 gap-2 text-xs font-mono" dir="ltr">
                      <div className="rounded-lg bg-slate-50 p-2.5 border border-slate-200/70 overflow-x-auto">
                        <div className="text-[10px] uppercase text-slate-400 mb-1">Before</div>
                        <div className="text-slate-700 break-all">{row.before ?? 'null'}</div>
                      </div>
                      <div className="rounded-lg bg-emerald-50/40 p-2.5 border border-emerald-200/70 overflow-x-auto">
                        <div className="text-[10px] uppercase text-emerald-600 mb-1">After</div>
                        <div className="text-slate-800 break-all">{row.after ?? 'null'}</div>
                      </div>
                    </div>
                  </div>
                ))}
              </div>
            )}
          </div>
        </div>
      ) : null}
    </div>
  );
}
