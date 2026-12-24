import { useEffect } from 'react';
import { isolateName } from '@/lib/i18n/isolateName';
import { usePreferences } from '@/lib/preferences/preferencesStore';
import { useMoney } from '@/lib/preferences/useMoney';
import { useCommitments } from '@/lib/queries/useCommitments';
import { useHome } from '@/lib/queries/useHome';
import { useLocale } from '@/providers/useLocale';
import { remindersFor } from './reminders';
import { schedule } from './schedule';

/** Keeps the phone's reminders in step with the commitments, the payday and the user's choices. */
export function useReminders(): void {
  const { t } = useLocale();
  const money = useMoney();
  const { notifyDueDates, notifyPayday } = usePreferences();
  const items = useCommitments().data?.items;
  const payday = useHome().data?.period.expectedEnd;
  useEffect(() => {
    if (!items) return;
    const list = remindersFor(items, { due: notifyDueDates, payday: notifyPayday }, payday).map((x) => (x.commitment
      ? { ...x, title: t('notifications.push.due', { name: isolateName(x.commitment.name || t(`commitment.${x.commitment.type}`)), amount: money(x.commitment.amount) }), body: t('notifications.push.dueBody') }
      : { ...x, title: t('notifications.push.payday'), body: t('notifications.push.paydayBody') }));
    void schedule(list).catch(() => undefined);
  }, [items, money, notifyDueDates, notifyPayday, payday, t]);
}
