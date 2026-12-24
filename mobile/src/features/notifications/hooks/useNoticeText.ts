import type { NoticeDto } from '@meezan/core/contracts/account/NoticeDto';
import { useDueText } from '@/lib/dates/useDueText';
import { useMoney } from '@/lib/preferences/useMoney';
import { useLocale } from '@/providers/useLocale';

/** The server sends codes and numbers; the sentences are written here. */
export function useNoticeText(): (notice: NoticeDto) => { title: string; note: string } {
  const { t, count } = useLocale();
  const money = useMoney();
  const due = useDueText();
  return (n) => {
    const days = count('day', n.days ?? 0);
    switch (n.code) {
      case 'dueSoon': return { title: n.name ?? '', note: t('notices.due', { amount: money(n.amount ?? 0), when: n.on ? due(n.on) : '' }) };
      case 'extrasNearLimit': {
        const left = Math.round(n.amount ?? 0);
        if (left > 0) return { title: t('notices.extras'), note: t('notices.extrasNote', { amount: money(left) }) };
        return { title: left < 0 ? t('notices.extrasOver', { amount: money(-left) }) : t('notices.extrasDone'), note: t('notices.extrasDoneNote') };
      }
      case 'paydayDue': return { title: t('notices.paydayDue'), note: t('notices.paydayDueNote') };
      case 'paydayNear': return { title: t('notices.paydayNear'), note: t('notices.paydayNearNote', { days }) };
      case 'monthEnding': return { title: t('notices.monthEnding'), note: t('notices.monthEndingNote', { days }) };
      case 'alert': return { title: n.name ?? t('notices.alert'), note: t('notices.alert') };
      // A code from a newer server still says that something is there.
      default: return { title: t('notices.other'), note: t('notices.otherNote') };
    }
  };
}
