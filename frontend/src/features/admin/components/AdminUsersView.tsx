'use client';

import React, { useCallback, useEffect, useState } from 'react';
import { Ban, CheckCircle2, RefreshCw, Search, Shield } from 'lucide-react';
import { formatApiError } from '@meezan/core/api/formatApiError';
import { Num } from '@/components/ui/Num';
import { Spinner } from '@/components/ui/Spinner';
import { adminUsersApi } from '../api/adminUsersApi';
import type { AdminPermission, AdminUserRowDto } from '../api/adminTypes';

export interface AdminUsersViewProps {
  isDemoPreview: boolean;
  hasPermission: (perm: AdminPermission) => boolean;
}

const ROLE_OPTIONS: Array<{ value: string; labelAr: string }> = [
  { value: 'User', labelAr: 'مستخدم عادي (User)' },
  { value: 'SuperAdmin', labelAr: 'المدير العام (SuperAdmin)' },
  { value: 'MarketOps', labelAr: 'عمليات السوق (MarketOps)' },
  { value: 'SupportCRM', labelAr: 'الدعم والـ CRM (SupportCRM)' },
  { value: 'ContentEditor', labelAr: 'محرر المحتوى (ContentEditor)' },
  { value: 'Analyst', labelAr: 'محلل بيانات (Analyst)' },
];

const ROLE_LABEL_MAP: Record<string, string> = Object.fromEntries(
  ROLE_OPTIONS.map((r) => [r.value, r.labelAr])
);

export function AdminUsersView({
  isDemoPreview,
  hasPermission,
}: AdminUsersViewProps) {
  const canManageUsers = hasPermission('users.manage');
  const canAssignRole = hasPermission('system.manage');

  const [users, setUsers] = useState<AdminUserRowDto[]>([]);
  const [total, setTotal] = useState(0);
  const [loading, setLoading] = useState(true);
  const [busyId, setBusyId] = useState<string | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [notice, setNotice] = useState<string | null>(null);

  const [q, setQ] = useState('');
  const [roleFilter, setRoleFilter] = useState('');
  const [statusFilter, setStatusFilter] = useState('');

  const loadUsers = useCallback(async () => {
    setLoading(true);
    setError(null);
    if (isDemoPreview) {
      setUsers([
        {
          id: 'u-1',
          email: 'owner@meezan.eg',
          fullName: 'تقي الدين',
          role: 'SuperAdmin',
          emailConfirmed: true,
          twoFactorEnabled: true,
          isSuspended: false,
          createdAt: new Date(Date.now() - 86400_000 * 30).toISOString(),
        },
        {
          id: 'u-2',
          email: 'ops@meezan.eg',
          fullName: 'سارة محمود',
          role: 'MarketOps',
          emailConfirmed: true,
          twoFactorEnabled: false,
          isSuspended: false,
          createdAt: new Date(Date.now() - 86400_000 * 14).toISOString(),
        },
        {
          id: 'u-3',
          email: 'investor@example.com',
          fullName: 'أحمد حسن',
          role: 'User',
          emailConfirmed: true,
          twoFactorEnabled: false,
          isSuspended: true,
          createdAt: new Date(Date.now() - 86400_000 * 5).toISOString(),
        },
      ]);
      setTotal(3);
      setLoading(false);
      return;
    }

    try {
      const res = await adminUsersApi.getUsers({
        q: q.trim() || undefined,
        role: roleFilter || undefined,
        status: statusFilter || undefined,
        page: 1,
        pageSize: 30,
      });
      setUsers(res.items);
      setTotal(res.totalItems);
    } catch (err) {
      setError(formatApiError(err, 'تعذّر تحميل قائمة المستخدمين.', true));
    } finally {
      setLoading(false);
    }
  }, [isDemoPreview, q, roleFilter, statusFilter]);

  useEffect(() => {
    void loadUsers();
  }, [loadUsers]);

  async function handleToggleSuspend(user: AdminUserRowDto) {
    if (!canManageUsers || isDemoPreview) return;
    setBusyId(user.id);
    setError(null);
    setNotice(null);
    try {
      await adminUsersApi.updateStatus(user.id, !user.isSuspended);
      setNotice(
        user.isSuspended
          ? `تم فك تجميد الحساب ${user.email}.`
          : `تم إيقاف الحساب ${user.email} مؤقتاً.`
      );
      await loadUsers();
    } catch (err) {
      setError(formatApiError(err, 'تعذّر تعديل حالة المستخدم.', true));
    } finally {
      setBusyId(null);
    }
  }

  async function handleRoleChange(user: AdminUserRowDto, nextRole: string) {
    if (!canAssignRole || isDemoPreview || nextRole === user.role) return;
    setBusyId(user.id);
    setError(null);
    setNotice(null);
    try {
      await adminUsersApi.updateRole(user.id, nextRole);
      setNotice(`تم تغيير دور ${user.email} إلى ${nextRole}.`);
      await loadUsers();
    } catch (err) {
      setError(formatApiError(err, 'تعذّر تحديث صلاحية المستخدم.', true));
    } finally {
      setBusyId(null);
    }
  }

  return (
    <div className="space-y-6">
      <div className="flex flex-wrap items-center justify-between gap-3">
        <div>
          <h1 className="text-xl sm:text-2xl font-bold text-[#06150F]">
            إدارة المستخدمين (CRM)
          </h1>
          <p className="text-sm text-slate-600 mt-0.5">
            إجمالي الحسابات المطابقة: <Num>{total}</Num>
          </p>
        </div>
        <button
          type="button"
          onClick={() => void loadUsers()}
          className="min-h-[42px] inline-flex items-center gap-2 rounded-xl border border-slate-300 bg-white px-4 text-sm font-semibold text-slate-800 hover:bg-slate-50 cursor-pointer"
        >
          <RefreshCw className={`h-4 w-4 ${loading ? 'animate-spin' : ''}`} />
          تحديث
        </button>
      </div>

      {error ? (
        <div role="alert" className="rounded-2xl border border-[#FF5B47]/30 bg-[#FF5B47]/10 p-4 text-sm text-[#9A1B0E]">
          {error}
        </div>
      ) : null}

      {notice ? (
        <div role="status" className="rounded-2xl border border-emerald-300 bg-emerald-50 p-4 text-sm text-emerald-900">
          {notice}
        </div>
      ) : null}

      <div className="rounded-2xl bg-white border border-slate-200 p-4 grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-3">
        <div className="relative lg:col-span-2">
          <Search className="h-4 w-4 text-slate-400 absolute right-3 top-1/2 -translate-y-1/2" />
          <input
            type="text"
            value={q}
            onChange={(e) => setQ(e.target.value)}
            placeholder="بحث بالبريد أو الاسم..."
            className="w-full min-h-[42px] rounded-xl border border-slate-300 pr-9 pl-3 text-sm"
          />
        </div>

        <select
          aria-label="تصفية بالدور"
          value={roleFilter}
          onChange={(e) => setRoleFilter(e.target.value)}
          className="min-h-[42px] rounded-xl border border-slate-300 px-3 text-sm bg-white"
        >
          <option value="">كل الأدوار</option>
          {ROLE_OPTIONS.map((r) => (
            <option key={r.value} value={r.value}>
              {r.labelAr}
            </option>
          ))}
        </select>

        <select
          aria-label="تصفية بالحالة"
          value={statusFilter}
          onChange={(e) => setStatusFilter(e.target.value)}
          className="min-h-[42px] rounded-xl border border-slate-300 px-3 text-sm bg-white"
        >
          <option value="">كل الحالات</option>
          <option value="active">نشط</option>
          <option value="suspended">موقوف</option>
        </select>
      </div>

      <div className="rounded-2xl bg-white border border-slate-200 overflow-hidden">
        {loading ? (
          <div className="flex justify-center py-12">
            <Spinner size={28} />
          </div>
        ) : users.length === 0 ? (
          <div className="py-12 text-center text-sm text-slate-500">
            لا يوجد مستخدمون مطابقون للبحث.
          </div>
        ) : (
          <div className="overflow-x-auto">
            <table className="w-full text-sm text-right">
              <thead className="bg-slate-50 text-xs text-slate-600 border-b border-slate-200">
                <tr>
                  <th className="px-4 py-3 font-semibold">المستخدم</th>
                  <th className="px-4 py-3 font-semibold">الدور</th>
                  <th className="px-4 py-3 font-semibold">الحالة</th>
                  <th className="px-4 py-3 font-semibold">الأمان</th>
                  {canManageUsers ? (
                    <th className="px-4 py-3 font-semibold">إجراءات</th>
                  ) : null}
                </tr>
              </thead>
              <tbody className="divide-y divide-slate-100">
                {users.map((user) => (
                  <tr key={user.id} className="hover:bg-slate-50/70">
                    <td className="px-4 py-3.5">
                      <div className="font-bold text-[#06150F]">
                        {user.fullName || 'بدون اسم'}
                      </div>
                      <div className="text-xs text-slate-500 font-mono" dir="ltr">
                        {user.email}
                      </div>
                    </td>
                    <td className="px-4 py-3.5">
                      {canAssignRole ? (
                        <select
                          aria-label={`دور ${user.email}`}
                          disabled={busyId === user.id || isDemoPreview}
                          value={user.role}
                          onChange={(e) => void handleRoleChange(user, e.target.value)}
                          className="min-h-[36px] rounded-lg border border-slate-300 bg-white px-2.5 text-xs font-semibold text-slate-800"
                        >
                          {ROLE_OPTIONS.map((r) => (
                            <option key={r.value} value={r.value}>
                              {r.labelAr}
                            </option>
                          ))}
                        </select>
                      ) : (
                        <span className="inline-flex items-center gap-1 rounded-full bg-slate-100 px-2.5 py-1 text-xs font-semibold text-slate-700">
                          <Shield className="h-3 w-3 text-[#06281E]" />
                          {ROLE_LABEL_MAP[user.role] ?? user.role}
                        </span>
                      )}
                    </td>
                    <td className="px-4 py-3.5">
                      {user.isSuspended ? (
                        <span className="inline-flex items-center gap-1 rounded-full bg-[#FF5B47]/15 px-2.5 py-1 text-xs font-semibold text-[#B42318]">
                          <Ban className="h-3.5 w-3.5" /> موقوف
                        </span>
                      ) : (
                        <span className="inline-flex items-center gap-1 rounded-full bg-emerald-50 px-2.5 py-1 text-xs font-semibold text-emerald-700">
                          <CheckCircle2 className="h-3.5 w-3.5" /> نشط
                        </span>
                      )}
                    </td>
                    <td className="px-4 py-3.5 text-xs text-slate-600">
                      {user.emailConfirmed ? 'بريد مؤكّد' : 'غير مؤكّد'}
                      {user.twoFactorEnabled ? ' • 2FA' : ''}
                    </td>
                    {canManageUsers ? (
                      <td className="px-4 py-3.5">
                        <button
                          type="button"
                          disabled={busyId === user.id || isDemoPreview}
                          onClick={() => void handleToggleSuspend(user)}
                          className={`min-h-[36px] px-3 rounded-lg text-xs font-bold border transition-colors cursor-pointer disabled:opacity-50 ${
                            user.isSuspended
                              ? 'border-emerald-300 bg-emerald-50 text-emerald-800 hover:bg-emerald-100'
                              : 'border-[#FF5B47]/40 bg-[#FF5B47]/10 text-[#B42318] hover:bg-[#FF5B47]/20'
                          }`}
                        >
                          {user.isSuspended ? 'تفعيل الحساب' : 'إيقاف مؤقت'}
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
  );
}
