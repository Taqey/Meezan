import type { NoticeDto } from '@meezan/core/contracts/account/NoticeDto';
import { useDueText } from '@/lib/dates/useDueText';
import { useMoney } from '@/lib/preferences/useMoney';
import { useLocale } from '@/providers/useLocale';

/** The server sends codes and numbers; the sentences are written here. */
export function useNoticeText(): (notice: NoticeDto) => { title: string; note: string } {
  const { t } = useLocale();
  const money = useMoney();
  const due = useDueText();
  return (n) => {
    switch (n.code) {
      case 'dueSoon': return { title: n.name ?? '', note: t('notices.due', { amount: money(n.amount ?? 0), when: n.on ? due(n.on) : '' }) };
      case 'extrasOverLimit': return { title: t('home.overExtras', { amount: money(n.amount ?? 0) }), note: t('home.overExtras.note') };
      case 'alert': return { title: n.name ?? t('notices.alert'), note: t('notices.alert') };
      // A code from a newer server still says that something is there.
      default: return { title: t('notices.other'), note: t('notices.otherNote') };
    }
  };
}
