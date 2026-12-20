import { useCallback, useEffect, useState } from 'react';
import { apiFetch, formatApiError, unwrapPaginationItems, type PaginatedOrList } from '@/lib/api';
import type { LearnRow } from '@/components/admin/types';
import type { AdminTab } from '@/components/admin/admin-utils';

export function useAdminLearn(params: {
  isAdmin: boolean;
  tab: AdminTab;
  setBusyOp: (op: string | null) => void;
  notify: (text: string, tone?: 'ok' | 'err', logTitle?: string) => void;
}) {
  const { isAdmin, tab, setBusyOp, notify } = params;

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

  useEffect(() => {
    if (!isAdmin) return;
    if (tab === 'learn' && learnRows.length === 0) {
      apiFetch<PaginatedOrList<LearnRow>>('/api/admin/learn', { auth: true })
        .then((res) => setLearnRows(unwrapPaginationItems<LearnRow>(res)))
        .catch(() => {});
    }
  }, [tab, isAdmin, learnRows.length]);

  const createLesson = useCallback(
    async (e: React.FormEvent) => {
      e.preventDefault();
      setBusyOp('create-lesson');
      try {
        await apiFetch('/api/admin/learn', {
          method: 'POST',
          auth: true,
          body: JSON.stringify({ ...newLesson, isPublished: true }),
        });
        const res = await apiFetch<PaginatedOrList<LearnRow>>('/api/admin/learn', { auth: true });
        setLearnRows(unwrapPaginationItems<LearnRow>(res));
        notify('تمت إضافة الدرس بنجاح.', 'ok', 'الأكاديمية');
      } catch (err) {
        notify(formatApiError(err, 'تعذر إضافة الدرس.', true), 'err', 'الأكاديمية');
      } finally {
        setBusyOp(null);
      }
    },
    [newLesson, setBusyOp, notify]
  );

  return {
    learnRows,
    newLesson,
    setNewLesson,
    createLesson,
  };
}
