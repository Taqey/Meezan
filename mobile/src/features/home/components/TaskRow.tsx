import type { MonthTaskDto } from '@meezan/core/contracts/money/MonthTaskDto';
import { DEBT_RATES } from '@meezan/core/assistant/DEBT_RATES';
import { router } from 'expo-router';
import { useState } from 'react';
import { View } from 'react-native';
import { DoneButton } from '@/components/ui/DoneButton';
import { Tap } from '@/components/ui/Tap';
import { Txt } from '@/components/ui/Txt';
import { useDates } from '@/lib/dates/useDates';
import { useErrorText } from '@/lib/errors/useErrorText';
import { formatPercent } from '@/lib/format/formatPercent';
import { isolate } from '@/lib/i18n/isolate';
import { isolateName } from '@/lib/i18n/isolateName';
import { commitmentPayments } from '@/lib/money/commitmentPayments';
import { useMoney } from '@/lib/preferences/useMoney';
import { useRefreshMoney } from '@/lib/queries/useRefreshMoney';
import { toast } from '@/lib/toast/toast';
import { useLocale } from '@/providers/useLocale';
import { useTheme } from '@/providers/useTheme';
import { CardAmountSheet } from './CardAmountSheet';

/** One commitment of the month, with the button that records it. Once done it can be taken back from the message. */
export function TaskRow({ task: x }: { task: MonthTaskDto }) {
  const { c } = useTheme();
  const { t, rtl } = useLocale();
  const money = useMoney();
  const dates = useDates();
  const errorText = useErrorText();
  const refresh = useRefreshMoney();
  const [asking, setAsking] = useState(false);
  const share = x.kind === 'setAside';
  const day = x.dueDayKnown ? dates.plain(x.dueOn) : dates.month(Number(x.dueOn.slice(5, 7)));
  const late = x.isOverdue && !x.isDone;
  const costly = x.type === 'creditCard' || (x.rate ?? 0) > DEBT_RATES.high;
  const facts = [
    x.isDone ? t(share ? 'task.asideDone' : 'task.paid') : late ? t('task.late', { date: day }) : share ? t('task.shareOf', { amount: money(x.total ?? x.amount), date: day }) : t('task.due', { date: day }),
    !x.isDone && costly && x.rate ? t('task.rate', { rate: isolate(formatPercent(x.rate, { digits: 1 })) }) : '',
    !share && x.total ? t('task.ofTotal', { amount: money(x.total) }) : '',
  ].filter(Boolean).join(rtl ? '، ' : ', ');
  const run = async (work: () => Promise<unknown>) => {
    try { await work(); refresh(); return true; } catch (error) { toast(errorText(error)); return false; }
  };
  const id = x.commitmentId;
  const write = (done: boolean) => run(() => (share ? (done ? commitmentPayments.setAside(id) : commitmentPayments.undoSetAside(id)) : done ? commitmentPayments.pay(id) : commitmentPayments.undoPay(id)));
  const change = async (done: boolean) => {
    const ok = await write(done);
    if (ok && done) toast(`${isolateName(x.name)}: ${t(share ? 'task.asideDone' : 'task.paid')}`, { undo: () => void write(false) });
    return ok;
  };
  const name = isolateName(x.name);
  const what = `${x.name} ${money(x.amount)}`;
  return (
    <View testID={`task-${x.type}`} style={{ flexDirection: 'row', alignItems: 'center', gap: 8, minHeight: 60, borderTopWidth: 1, borderTopColor: c.panelLine }}>
      <Tap onPress={() => router.push(`/commitments/${id}`)} ripple="onPanel" scale={0.99} label={`${name}: ${money(x.amount)}. ${facts}`} style={{ flex: 1, minHeight: 56, paddingVertical: 8, flexDirection: 'row', alignItems: 'center', gap: 8 }}>
        <View style={{ flex: 1 }}><Txt weight="semibold" color="onPanel" line={1.35}>{name}</Txt><Txt size={15} line={1.35} weight={late ? 'semibold' : 'medium'} color={late ? 'figureDown' : 'panelMuted'}>{facts}</Txt></View>
        <Txt size={18} weight="semibold" color={x.isDone ? 'panelMuted' : 'onPanel'}>{money(x.amount)}</Txt>
      </Tap>
      <DoneButton testID={`do-${x.type}`} title={t(share ? 'task.aside' : 'task.pay')} label={`${t(share ? 'task.aside' : 'task.pay')}: ${what}`} undoLabel={`${t('common.undo')}: ${what}`} done={x.isDone} onChange={change} ask={x.type === 'creditCard' ? () => setAsking(true) : undefined} />
      <CardAmountSheet open={asking} amount={x.amount} onClose={() => setAsking(false)} onPay={async (amount) => { if (await run(() => commitmentPayments.pay(id, amount === x.amount ? undefined : { amount }))) setAsking(false); }} />
    </View>
  );
}
