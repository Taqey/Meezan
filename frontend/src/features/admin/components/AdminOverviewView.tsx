'use client';

import React, { useCallback, useEffect, useState } from 'react';
import {
  Activity,
  AlertTriangle,
  CheckCircle2,
  Database,
  RefreshCw,
  Server,
  ShieldCheck,
  XCircle,
} from 'lucide-react';
import { formatApiError } from '@meezan/core/api/formatApiError';
import { Num } from '@/components/ui/Num';
import { Spinner } from '@/components/ui/Spinner';
import { adminSyncApi } from '../api/adminSyncApi';
import { adminUsersApi } from '../api/adminUsersApi';
import { adminSupportApi } from '../api/adminSupportApi';
import {
  ADMIN_ROLE_CATALOG,
  type AdminPermission,
  type AdminRoleName,
  type AdminSectionId,
  type JobDto,
  type StorageHealthDto,
} from '../api/adminTypes';

export interface AdminOverviewViewProps {
  activeRole: AdminRoleName;
  isDemoPreview: boolean;
  hasPermission: (perm: AdminPermission) => boolean;
  onNavigate: (section: AdminSectionId) => void;
}

const PERMISSION_LABELS: Record<AdminPermission, string> = {
  'overview.read': 'عرض النظرة العامة وصحة النظام',
  'jobs.run': 'تشغيل وإيقاف وظائف السحب',
  'market.write': 'تحديث الأسواق والذهب والثوابت',
  'users.read': 'عرض حسابات المستخدمين',
  'users.manage': 'إيقاف وتفعيل حسابات المستخدمين',
  'support.read': 'عرض تذاكر الدعم الفني',
  'support.manage': 'الرد وإغلاق تذاكر الدعم',
  'content.write': 'إدارة محتوى الأكاديمية',
  'audit.read': 'عرض سجل التعديلات والسحب',
  'system.manage': 'إدارة الأدوار وصلاحيات النظام',
};

export function AdminOverviewView({
  activeRole,
  isDemoPreview,
  hasPermission,
  onNavigate,
}: AdminOverviewViewProps) {
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [health, setHealth] = useState<StorageHealthDto | null>(null);
  const [jobs, setJobs] = useState<JobDto[]>([]);
  const [usersTotal, setUsersTotal] = useState<number | null>(null);
  const [openTickets, setOpenTickets] = useState<number | null>(null);

  const loadOverview = useCallback(async () => {
    setLoading(true);
    setError(null);

    if (isDemoPreview) {
      setHealth({ sql: true, mongo: true, redis: true, outboxWaiting: 0 });
      setJobs([
        { name: 'quotes', isEnabled: true, schedule: '0 16 * * 0-4', isRunning: false, lastRunAt: new Date().toISOString(), lastRunSucceeded: true },
        { name: 'indices', isEnabled: true, schedule: '10 16 * * 0-4', isRunning: false, lastRunAt: new Date().toISOString(), lastRunSucceeded: true },
        { name: 'gold', isEnabled: true, schedule: '0 10,13,16,19,22 * * *', isRunning: false, lastRunAt: new Date().toISOString(), lastRunSucceeded: true },
        { name: 'fund-prices', isEnabled: false, schedule: '0 1 * * *', isRunning: false, lastRunAt: null, lastRunSucceeded: null },
      ]);
      setUsersTotal(1248);
      setOpenTickets(7);
      setLoading(false);
      return;
    }

    try {
      const [healthRes, jobsRes] = await Promise.all([
        adminSyncApi.getHealth(),
        adminSyncApi.getJobs(),
      ]);
      setHealth(healthRes);
      setJobs(jobsRes);

      const extras: Promise<void>[] = [];
      if (hasPermission('users.read')) {
        extras.push(
          adminUsersApi
            .getUsers({ page: 1, pageSize: 1 })
            .then((res) => setUsersTotal(res.totalItems))
            .catch(() => setUsersTotal(null))
        );
      }
      if (hasPermission('support.read')) {
        extras.push(
          adminSupportApi
            .getMessages({ status: 'open', page: 1, pageSize: 1 })
            .then((res) => setOpenTickets(res.totalItems))
            .catch(() => setOpenTickets(null))
        );
      }
      await Promise.all(extras);
    } catch (err) {
      setError(formatApiError(err, 'تعذّر تحميل حالة النظام.', true));
    } finally {
      setLoading(false);
    }
  }, [hasPermission, isDemoPreview]);

  useEffect(() => {
    void loadOverview();
  }, [loadOverview]);

  const enabledJobs = jobs.filter((j) => j.isEnabled).length;
  const failedJobs = jobs.filter((j) => j.lastRunSucceeded === false).length;
  const runningJobs = jobs.filter((j) => j.isRunning).length;

  return (
    <div className="space-y-6">
      <div className="flex flex-wrap items-center justify-between gap-3">
        <div>
          <h1 className="text-xl sm:text-2xl font-bold text-[#06150F]">
            النظرة العامة وصحة النظام
          </h1>
          <p className="text-sm text-slate-600 mt-0.5">
            الدور النشط: <span className="font-semibold text-[#06281E]">{ADMIN_ROLE_CATALOG[activeRole].labelAr}</span>
          </p>
        </div>
        <button
          type="button"
          onClick={() => void loadOverview()}
          disabled={loading}
          className="min-h-[44px] inline-flex items-center gap-2 rounded-xl border border-slate-300 bg-white px-4 text-sm font-semibold text-slate-800 hover:bg-slate-50 cursor-pointer"
        >
          <RefreshCw className={`h-4 w-4 ${loading ? 'animate-spin' : ''}`} />
          <span>تحديث</span>
        </button>
      </div>

      {error ? (
        <div
          role="alert"
          className="rounded-2xl border border-[#FF5B47]/30 bg-[#FF5B47]/10 p-4 text-sm text-[#9A1B0E]"
        >
          {error}
        </div>
      ) : null}

      {loading && !health ? (
        <div className="flex items-center justify-center py-16">
          <Spinner size={32} />
        </div>
      ) : (
        <>
          {/* Storage Health Cards */}
          <section className="grid grid-cols-1 sm:grid-cols-2 xl:grid-cols-4 gap-4">
            <HealthCard
              title="SQL Server"
              status={health?.sql ? 'متصل' : 'غير متصل'}
              ok={Boolean(health?.sql)}
              subtitle="قاعدة البيانات الرئيسية"
            />
            <HealthCard
              title="MongoDB"
              status={health?.mongo ? 'متصل' : 'غير متصل'}
              ok={Boolean(health?.mongo)}
              subtitle="الأسعار التاريخية والسجلات"
            />
            <HealthCard
              title="Redis Cache"
              status={
                health?.redis === true
                  ? 'متصل'
                  : health?.redis === false
                    ? 'غير متصل'
                    : 'كاش محلي (بدون Redis)'
              }
              tone={
                health?.redis === true
                  ? 'ok'
                  : health?.redis === false
                    ? 'error'
                    : 'neutral'
              }
              subtitle={
                health?.redis === true
                  ? 'الكاش الموزّع'
                  : 'يعمل بكاش الذاكرة المحلي على السيرفر'
              }
            />
            <HealthCard
              title="Outbox Queue"
              status={
                health?.outboxWaiting === null || health?.outboxWaiting === undefined
                  ? '—'
                  : `${health.outboxWaiting} بالانتظار`
              }
              ok={(health?.outboxWaiting ?? 0) === 0}
              subtitle="رسائل متأخرة > دقيقة"
            />
          </section>

          {/* Role-Adaptive KPI Grid */}
          <section className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
            <div className="rounded-2xl bg-white border border-slate-200 p-5 shadow-2xs">
              <div className="flex items-center justify-between text-slate-500 text-xs font-semibold">
                <span>الوظائف المفعّلة</span>
                <Activity className="h-4 w-4 text-[#10B981]" />
              </div>
              <div className="mt-3 text-2xl font-bold text-[#06150F]">
                <Num>{enabledJobs}</Num> <span className="text-sm font-normal text-slate-500">/ <Num>{jobs.length}</Num></span>
              </div>
              <div className="mt-1 text-xs text-slate-500">
                قيد التشغيل الآن: <Num>{runningJobs}</Num>
              </div>
            </div>

            <div className="rounded-2xl bg-white border border-slate-200 p-5 shadow-2xs">
              <div className="flex items-center justify-between text-slate-500 text-xs font-semibold">
                <span>وظائف بها أخطاء</span>
                <AlertTriangle className={`h-4 w-4 ${failedJobs > 0 ? 'text-[#FF5B47]' : 'text-[#10B981]'}`} />
              </div>
              <div className={`mt-3 text-2xl font-bold ${failedJobs > 0 ? 'text-[#FF5B47]' : 'text-[#06150F]'}`}>
                <Num>{failedJobs}</Num>
              </div>
              <button
                type="button"
                onClick={() => onNavigate('scraping')}
                className="mt-1 text-xs font-semibold text-[#059669] hover:underline cursor-pointer"
              >
                عرض سجل السحب ←
              </button>
            </div>

            {hasPermission('users.read') ? (
              <div className="rounded-2xl bg-white border border-slate-200 p-5 shadow-2xs">
                <div className="flex items-center justify-between text-slate-500 text-xs font-semibold">
                  <span>إجمالي المستخدمين</span>
                  <ShieldCheck className="h-4 w-4 text-[#10B981]" />
                </div>
                <div className="mt-3 text-2xl font-bold text-[#06150F]">
                  <Num>{usersTotal ?? '—'}</Num>
                </div>
                <button
                  type="button"
                  onClick={() => onNavigate('users')}
                  className="mt-1 text-xs font-semibold text-[#059669] hover:underline cursor-pointer"
                >
                  فتح جدول المستخدمين ←
                </button>
              </div>
            ) : null}

            {hasPermission('support.read') ? (
              <div className="rounded-2xl bg-white border border-slate-200 p-5 shadow-2xs">
                <div className="flex items-center justify-between text-slate-500 text-xs font-semibold">
                  <span>تذاكر الدعم المفتوحة</span>
                  <Server className="h-4 w-4 text-amber-500" />
                </div>
                <div className="mt-3 text-2xl font-bold text-[#06150F]">
                  <Num>{openTickets ?? '—'}</Num>
                </div>
                <button
                  type="button"
                  onClick={() => onNavigate('support')}
                  className="mt-1 text-xs font-semibold text-[#059669] hover:underline cursor-pointer"
                >
                  مراجعة صندوق الدعم ←
                </button>
              </div>
            ) : null}
          </section>

          {/* Active Role Permissions Summary */}
          <section className="rounded-2xl bg-white border border-slate-200 p-5">
            <div className="flex items-center gap-2 mb-3">
              <Database className="h-4 w-4 text-[#06281E]" />
              <h2 className="text-sm font-bold text-[#06150F]">صلاحياتك النشطة في هذه الجلسة</h2>
            </div>
            <div className="flex flex-wrap gap-2">
              {ADMIN_ROLE_CATALOG[activeRole].permissions.map((perm) => (
                <span
                  key={perm}
                  className="inline-flex items-center gap-1.5 rounded-full bg-emerald-50 border border-emerald-200 px-3 py-1 text-xs font-medium text-emerald-900"
                >
                  <span>{PERMISSION_LABELS[perm] ?? perm}</span>
                  <span dir="ltr" className="font-mono text-[10px] text-emerald-700/80">
                    {perm}
                  </span>
                </span>
              ))}
            </div>
          </section>
        </>
      )}
    </div>
  );
}

interface HealthCardProps {
  title: string;
  status: string;
  ok?: boolean;
  tone?: 'ok' | 'neutral' | 'error';
  subtitle: string;
}

function HealthCard({ title, status, ok, tone, subtitle }: HealthCardProps) {
  const resolvedTone = tone ?? (ok ? 'ok' : 'error');
  return (
    <div className="rounded-2xl bg-white border border-slate-200 p-5 shadow-2xs">
      <div className="flex items-center justify-between">
        <span className="text-sm font-bold text-[#06150F]" dir="ltr">
          {title}
        </span>
        {resolvedTone === 'ok' ? (
          <CheckCircle2 className="h-5 w-5 text-[#10B981]" />
        ) : resolvedTone === 'neutral' ? (
          <Server className="h-5 w-5 text-slate-500" />
        ) : (
          <XCircle className="h-5 w-5 text-[#FF5B47]" />
        )}
      </div>
      <div
        className={`mt-2 inline-flex items-center rounded-full px-2.5 py-0.5 text-xs font-semibold ${
          resolvedTone === 'ok'
            ? 'bg-emerald-50 text-emerald-700'
            : resolvedTone === 'neutral'
              ? 'bg-slate-100 text-slate-700'
              : 'bg-[#FF5B47]/15 text-[#B42318]'
        }`}
      >
        {status}
      </div>
      <p className="mt-2 text-xs text-slate-500">{subtitle}</p>
    </div>
  );
}
