import { useEffect } from 'react';
import { useDates } from '@/lib/dates/useDates';
import { useDividendChoice } from '@/lib/dividends/dividendChoice';
import { perShare } from '@/lib/dividends/perShare';
import { useFavouriteDividends } from '@/lib/dividends/useFavouriteDividends';
import { isolateName } from '@/lib/i18n/isolateName';
import { usePreferences } from '@/lib/preferences/preferencesStore';
import { useMoney } from '@/lib/preferences/useMoney';
import { useCommitments } from '@/lib/queries/useCommitments';
import { useLocale } from '@/providers/useLocale';
import { dividendReminders } from './dividendReminders';
import type { PhoneNotice } from './PhoneNotice';
import { remindersFor } from './reminders';
import { schedule } from './schedule';

/** Keeps the phone's reminders in step with the commitments, the dividends of saved stocks and the user's choices. */
export function useReminders(): void {
  const { t } = useLocale();
  const money = useMoney();
  const { notifyDueDates } = usePreferences();
  const dates = useDates();
  const dividendsOn = useDividendChoice((s) => s.on);
  const items = useCommitments().data?.items;
  const dividends = useFavouriteDividends().data;
  useEffect(() => {
    if (!items) return;
    const due = (notifyDueDates ? remindersFor(items) : []).map((x): PhoneNotice => ({ id: x.id, on: x.on, title: t('notifications.push.due', { name: isolateName(x.commitment.name || t(`commitment.${x.commitment.type}`)), amount: money(x.commitment.amount) }), body: t('notifications.push.dueBody') }));
    const cash = (dividendsOn && dividends ? dividendReminders(dividends) : []).map((x): PhoneNotice => ({ id: x.id, on: x.on, title: t('notifications.push.dividend', { name: isolateName(x.dividend.name), amount: perShare(x.dividend.amount) }), body: t('notifications.push.dividendBody', { day: dates.withWeekday(x.dividend.exDay) }) }));
    void schedule([...due, ...cash]).catch(() => undefined);
  }, [dates, dividends, dividendsOn, items, money, notifyDueDates, t]);
}
