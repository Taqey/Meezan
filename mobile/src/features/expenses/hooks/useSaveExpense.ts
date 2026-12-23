import type { ExpenseBody } from '@meezan/core/contracts/money/ExpenseBody';
import { useCallback } from 'react';
import { useWarningText } from '@/components/money/useWarningText';
import { dayParts } from '@/lib/dates/dayParts';
import { useMonthName } from '@/lib/dates/useMonthName';
import type { FeedItem } from '@/components/money/ExpenseFeed';
import { newId } from '@/lib/ids/newId';
import type { SendOutcome } from '@/lib/offline/outboxStore';
import { useOutbox } from '@/lib/offline/outboxStore';
import { useHome } from '@/lib/queries/useHome';
import { useRefreshMoney } from '@/lib/queries/useRefreshMoney';
import { toast } from '@/lib/toast/toast';
import { useLocale } from '@/providers/useLocale';
import { expensesApi } from '../api/expensesApi';

export interface ExpenseInput {
  amount: number;
  categoryId: number;
  on: string;
  note?: string;
}

/** Saves, changes and deletes one expense, says what it touched, and can take it back. */
export function useSaveExpense() {
  const { t } = useLocale();
  const month = useMonthName();
  const warningText = useWarningText();
  const refresh = useRefreshMoney();
  const periodStart = useHome().data?.period.start;

  const say = useCallback((on: string, { saved, result }: SendOutcome, undo: () => void, fallback?: string) => {
    if (result?.warning) { toast(warningText(result.warning), { undo, long: true }); return; }
    const earlier = periodStart !== undefined && on < periodStart;
    toast(!saved ? t('entry.doneOffline') : (fallback ?? (earlier ? t('entry.doneOther', { month: month(dayParts(on).month) }) : t('entry.done'))), { undo });
  }, [month, periodStart, t, warningText]);

  const add = useCallback(async (input: ExpenseInput): Promise<() => void> => {
    const body: ExpenseBody = { clientId: newId(), ...input };
    const outcome = await useOutbox.getState().add(body);
    refresh();
    const id = outcome.result?.id;
    const undo = () => {
      useOutbox.getState().drop(body.clientId);
      if (id !== undefined) void expensesApi.remove(id).then(refresh);
    };
    return () => say(input.on, outcome, undo);
  }, [refresh, say]);

  const change = useCallback(async (old: FeedItem, input: ExpenseInput): Promise<() => void> => {
    // An expense that is just arriving gets its server id first, so the change is not lost.
    const id = old.id ?? (await useOutbox.getState().onItsWay(old.clientId))?.result?.id;
    const body: ExpenseBody = { clientId: old.clientId, ...input };
    if (id === undefined) {
      const outcome = await useOutbox.getState().add(body);
      refresh();
      return () => say(input.on, outcome, () => void useOutbox.getState().add({ ...body, ...old }).then(refresh), t('entry.edited'));
    }
    const result = await expensesApi.update(id, body);
    refresh();
    return () => say(input.on, { saved: true, result }, () => void expensesApi.update(id, { clientId: old.clientId, amount: old.amount, categoryId: old.categoryId, on: old.on, note: old.note }).then(refresh), t('entry.edited'));
  }, [refresh, say, t]);

  const remove = useCallback(async (old: FeedItem): Promise<() => void> => {
    if (old.id === undefined) useOutbox.getState().drop(old.clientId);
    else await expensesApi.remove(old.id);
    refresh();
    // A new client id: the server would answer the old one with the deleted expense.
    return () => toast(t('entry.deleted'), { undo: () => void useOutbox.getState().add({ clientId: newId(), amount: old.amount, categoryId: old.categoryId, on: old.on, note: old.note }).then(refresh) });
  }, [refresh, t]);

  return { add, change, remove };
}
