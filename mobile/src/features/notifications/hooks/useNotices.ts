import type { NoticeDto } from '@meezan/core/contracts/account/NoticeDto';
import { useQuery } from '@tanstack/react-query';
import { useDueText } from '@/lib/dates/useDueText';
import { api } from '@/lib/apiClient';
import { useMoney } from '@/lib/preferences/useMoney';
import { keys } from '@/lib/queries/keys';
import { useLocale } from '@/providers/useLocale';

/** The server sends codes and numbers; the sentences are written here. */
export function useNotices() {
  const { t, count } = useLocale();
  const money = useMoney();
  const due = useDueText();
  const query = useQuery({ queryKey: keys.notices, queryFn: ({ signal }) => api.get<NoticeDto[]>('/notices', { signal }) });
  const words = (n: NoticeDto): { title: string; note: string } => {
    const days = count('day', n.days ?? 0);
    switch (n.code) {
      case 'dueSoon': return { title: n.name ?? '', note: t('notices.due', { amount: money(n.amount ?? 0), when: n.on ? due(n.on) : '' }) };
      case 'extrasNearLimit': return { title: t('notices.extras'), note: t('notices.extrasNote', { amount: money(n.amount ?? 0) }) };
      case 'paydayDue': return { title: t('notices.paydayDue'), note: t('notices.paydayDueNote') };
      case 'paydayNear': return { title: t('notices.paydayNear'), note: t('notices.paydayNearNote', { days }) };
      case 'monthEnding': return { title: t('notices.monthEnding'), note: t('notices.monthEndingNote', { days }) };
      case 'alert': return { title: n.name ?? t('notices.alert'), note: t('notices.alert') };
    }
  };
  return { query, words };
}
