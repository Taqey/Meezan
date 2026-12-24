import { useEffect } from 'react';
import { isolateName } from '@/lib/i18n/isolateName';
import { usePreferences } from '@/lib/preferences/preferencesStore';
import { useMoney } from '@/lib/preferences/useMoney';
import { useCommitments } from '@/lib/queries/useCommitments';
import { useLocale } from '@/providers/useLocale';
import { remindersFor } from './reminders';
import { schedule } from './schedule';

/** Keeps the phone's reminders in step with the commitments and the user's choice. */
export function useReminders(): void {
  const { t } = useLocale();
  const money = useMoney();
  const { notifyDueDates } = usePreferences();
  const items = useCommitments().data?.items;
  useEffect(() => {
    if (!items) return;
    const list = (notifyDueDates ? remindersFor(items) : []).map((x) => ({ ...x, title: t('notifications.push.due', { name: isolateName(x.commitment.name || t(`commitment.${x.commitment.type}`)), amount: money(x.commitment.amount) }), body: t('notifications.push.dueBody') }));
    void schedule(list).catch(() => undefined);
  }, [items, money, notifyDueDates, t]);
}
