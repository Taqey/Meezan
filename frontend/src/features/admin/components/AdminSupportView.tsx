'use client';

import React, { useCallback, useEffect, useState } from 'react';
import { CheckCircle2, Clock, RefreshCw, RotateCcw } from 'lucide-react';
import { formatApiError } from '@meezan/core/api/formatApiError';
import { Num } from '@/components/ui/Num';
import { Spinner } from '@/components/ui/Spinner';
import { adminSupportApi } from '../api/adminSupportApi';
import type { AdminPermission, AdminSupportMessageDto } from '../api/adminTypes';

export interface AdminSupportViewProps {
  isDemoPreview: boolean;
  hasPermission: (perm: AdminPermission) => boolean;
}

export function AdminSupportView({
  isDemoPreview,
  hasPermission,
}: AdminSupportViewProps) {
  const canManage = hasPermission('support.manage');

  const [messages, setMessages] = useState<AdminSupportMessageDto[]>([]);
  const [total, setTotal] = useState(0);
  const [statusFilter, setStatusFilter] = useState<'all' | 'open' | 'resolved'>('open');
  const [loading, setLoading] = useState(true);
  const [busyId, setBusyId] = useState<number | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [notice, setNotice] = useState<string | null>(null);

  const loadMessages = useCallback(async () => {
    setLoading(true);
    setError(null);
    if (isDemoPreview) {
      const demo: AdminSupportMessageDto[] = [
        {
          id: 101,
          userId: 'u-3',
          userEmail: 'investor@example.com',
          topic: 'Bug',
          message: 'محتاج أعدّل تاريخ القسط الشهري بعد ما سجلته.',
          about: 'commitments',
          status: 'open',
          createdAt: new Date(Date.now() - 3600_000 * 3).toISOString(),
          handledAt: null,
        },
        {
          id: 98,
          userId: 'u-5',
          userEmail: 'mona@example.com',
          topic: 'Question',
          message: 'إزاي أصدّر التقرير الشهري PDF؟',
          about: 'assistant',
          status: 'resolved',
          createdAt: new Date(Date.now() - 86400_000).toISOString(),
          handledAt: new Date(Date.now() - 7200_000).toISOString(),
        },
      ];
      const filtered =
        statusFilter === 'all' ? demo : demo.filter((m) => m.status === statusFilter);
      setMessages(filtered);
      setTotal(filtered.length);
      setLoading(false);
      return;
    }

    try {
      const res = await adminSupportApi.getMessages({
        status: statusFilter === 'all' ? undefined : statusFilter,
        page: 1,
        pageSize: 30,
      });
      setMessages(res.items);
      setTotal(res.totalItems);
    } catch (err) {
      setError(formatApiError(err, 'تعذّر تحميل رسائل الدعم.', true));
    } finally {
      setLoading(false);
    }
  }, [isDemoPreview, statusFilter]);

  useEffect(() => {
    void loadMessages();
  }, [loadMessages]);

  async function handleStatusChange(
    msg: AdminSupportMessageDto,
    nextStatus: 'open' | 'resolved'
  ) {
    if (!canManage || isDemoPreview) return;
    setBusyId(msg.id);
    setError(null);
    setNotice(null);
    try {
      await adminSupportApi.updateStatus(msg.id, nextStatus);
      setNotice(
        nextStatus === 'resolved'
          ? `تم إغلاق التذكرة #${msg.id} بنجاح.`
          : `تم إعادة فتح التذكرة #${msg.id}.`
      );
      await loadMessages();
    } catch (err) {
      setError(formatApiError(err, 'تعذّر تحديث حالة التذكرة.', true));
    } finally {
      setBusyId(null);
    }
  }

  return (
    <div className="space-y-6">
      <div className="flex flex-wrap items-center justify-between gap-3">
        <div>
          <h1 className="text-xl sm:text-2xl font-bold text-[#06150F]">
            صندوق الدعم الفني
          </h1>
          <p className="text-sm text-slate-600 mt-0.5">
            عدد التذاكر المعروضة: <Num>{total}</Num>
          </p>
        </div>

        <div className="flex items-center gap-2">
          <div className="inline-flex rounded-xl bg-slate-200/70 p-1">
            {(
              [
                { id: 'open', label: 'مفتوحة' },
                { id: 'resolved', label: 'محلولة' },
                { id: 'all', label: 'الكل' },
              ] as const
            ).map((opt) => (
              <button
                key={opt.id}
                type="button"
                onClick={() => setStatusFilter(opt.id)}
                className={`min-h-[38px] px-3.5 rounded-lg text-xs font-semibold cursor-pointer ${
                  statusFilter === opt.id
                    ? 'bg-[#06281E] text-white'
                    : 'text-slate-700 hover:text-[#06150F]'
                }`}
              >
                {opt.label}
              </button>
            ))}
          </div>

          <button
            type="button"
            onClick={() => void loadMessages()}
            aria-label="تحديث"
            className="min-h-[42px] w-[42px] inline-flex items-center justify-center rounded-xl border border-slate-300 bg-white hover:bg-slate-50 cursor-pointer"
          >
            <RefreshCw className={`h-4 w-4 ${loading ? 'animate-spin' : ''}`} />
          </button>
        </div>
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

      {loading ? (
        <div className="flex justify-center py-12">
          <Spinner size={28} />
        </div>
      ) : messages.length === 0 ? (
        <div className="rounded-2xl bg-white border border-slate-200 py-14 text-center text-sm text-slate-500">
          لا توجد رسائل دعم في هذا القسم حالياً.
        </div>
      ) : (
        <div className="space-y-3">
          {messages.map((msg) => {
            const isOpen = msg.status === 'open';
            return (
              <article
                key={msg.id}
                className="rounded-2xl bg-white border border-slate-200 p-5 space-y-3"
              >
                <div className="flex flex-wrap items-center justify-between gap-2">
                  <div className="flex flex-wrap items-center gap-2">
                    <span className="font-mono text-xs font-bold text-slate-500">
                      #<Num>{msg.id}</Num>
                    </span>
                    <span
                      className={`inline-flex items-center gap-1 rounded-full px-2.5 py-0.5 text-xs font-bold ${
                        isOpen
                          ? 'bg-amber-50 text-amber-800 border border-amber-200'
                          : 'bg-emerald-50 text-emerald-700 border border-emerald-200'
                      }`}
                    >
                      {isOpen ? (
                        <>
                          <Clock className="h-3 w-3" /> مفتوحة
                        </>
                      ) : (
                        <>
                          <CheckCircle2 className="h-3 w-3" /> تم الحل
                        </>
                      )}
                    </span>
                    <span className="rounded-md bg-slate-100 px-2 py-0.5 text-xs font-semibold text-slate-700">
                      {msg.topic}
                    </span>
                    {msg.about ? (
                      <span className="text-xs text-slate-500 font-mono" dir="ltr">
                        ({msg.about})
                      </span>
                    ) : null}
                  </div>
                  <div className="text-xs text-slate-500 font-mono" dir="ltr">
                    {msg.userEmail ?? msg.userId}
                  </div>
                </div>

                <p className="text-sm text-[#06150F] leading-relaxed whitespace-pre-wrap">
                  {msg.message}
                </p>

                <div className="flex flex-wrap items-center justify-between gap-2 pt-2 border-t border-slate-100">
                  <span className="text-xs text-slate-500">
                    {new Date(msg.createdAt).toLocaleString('ar-EG', {
                      dateStyle: 'short',
                      timeStyle: 'short',
                    })}
                  </span>

                  {canManage ? (
                    isOpen ? (
                      <button
                        type="button"
                        disabled={busyId === msg.id || isDemoPreview}
                        onClick={() => void handleStatusChange(msg, 'resolved')}
                        className="min-h-[38px] inline-flex items-center gap-1.5 rounded-xl bg-[#10B981] hover:bg-[#059669] disabled:opacity-50 px-3.5 text-xs font-bold text-[#06150F] cursor-pointer"
                      >
                        <CheckCircle2 className="h-3.5 w-3.5" />
                        تحديد كمحلولة
                      </button>
                    ) : (
                      <button
                        type="button"
                        disabled={busyId === msg.id || isDemoPreview}
                        onClick={() => void handleStatusChange(msg, 'open')}
                        className="min-h-[38px] inline-flex items-center gap-1.5 rounded-xl border border-slate-300 bg-white hover:bg-slate-50 disabled:opacity-50 px-3.5 text-xs font-semibold text-slate-700 cursor-pointer"
                      >
                        <RotateCcw className="h-3.5 w-3.5" />
                        إعادة فتح
                      </button>
                    )
                  ) : null}
                </div>
              </article>
            );
          })}
        </div>
      )}
    </div>
  );
}
