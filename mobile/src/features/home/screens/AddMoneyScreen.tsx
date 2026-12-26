import type { CoverBody } from '@meezan/core/contracts/money/CoverBody';
import type { PaymentBody } from '@meezan/core/contracts/money/PaymentBody';
import type { PaymentDestination } from '@meezan/core/contracts/money/PaymentDestination';
import type { PaymentKind } from '@meezan/core/contracts/money/PaymentKind';
import { router } from 'expo-router';
import { useState } from 'react';
import { Wizard } from '@/components/wizard/Wizard';
import type { Answers } from '@/components/wizard/Wizard';
import { cairoToday } from '@/lib/dates/cairoToday';
import { useErrorText } from '@/lib/errors/useErrorText';
import { newId } from '@/lib/ids/newId';
import { useAddMoney } from '@/lib/money/addMoneyStore';
import { debtBody } from '@/lib/money/debtBody';
import type { MoneyFrom } from '@/lib/money/MoneyFrom';
import { undoMovement } from '@/lib/money/undoMovement';
import { useMoney } from '@/lib/preferences/useMoney';
import { useEmergency } from '@/lib/queries/useEmergency';
import { useHome } from '@/lib/queries/useHome';
import { useSavings } from '@/lib/queries/useSavings';
import { useMoneySetup } from '@/lib/queries/useMoneySetup';
import { useMonth } from '@/lib/queries/useMonth';
import { useRefreshMoney } from '@/lib/queries/useRefreshMoney';
import { toast } from '@/lib/toast/toast';
import { goBack } from '@/lib/nav/goBack';
import { useLocale } from '@/providers/useLocale';
import { coverSpending } from '../api/coverSpending';
import { addPayment, undoPayment } from '../api/payments';
import { startsMonth, useMoneyInQuestions } from '../hooks/useMoneyInQuestions';

/** "I got money": what it is, how much, and where it goes. A salary, a job or an owner draw starts a new month. */
export function AddMoneyScreen() {
  const { t } = useLocale();
  const money = useMoney();
  const errorText = useErrorText();
  const refresh = useRefreshMoney();
  const usual = useMoneySetup().data?.usualIncome;
  const month = useMonth().data;
  const inHand = useHome().data?.inHand ?? 0;
  const deficit = Math.max(0, -inHand);
  // Money that was never really received cannot be left over.
  const left = month && month.received + month.extraIncome > 0 ? month.left : 0;
  const savings = useSavings().data ?? [];
  const questions = useMoneyInQuestions(left, savings, useEmergency().data?.saved ?? 0, useMoneySetup().data?.usualIncome, deficit);
  const [known] = useState(() => { const { known: k, open } = useAddMoney.getState(); open({}); return k; });
  const [clientId] = useState(newId);
  const [busy, setBusy] = useState(false);
  /** Not income: the money in hand grows and nothing else changes. The same call covers an overspend. */
  const takeFrom = async (a: Answers) => {
    const from = a.from as MoneyFrom;
    const body: CoverBody = { from: from === 'emergency' || from === 'savings' ? from : 'borrow', amount: Number(a.amount), sourceId: from === 'savings' ? Number(a.account ?? savings.find((x) => x.amount > 0)?.id) : undefined, debt: debtBody(from, a, cairoToday()) };
    const { id } = await coverSpending(body);
    refresh();
    router.dismissTo('/home');
    toast(`${t(`money.from.done.${from}`)}${a.purpose === 1 ? ` ${t('purpose.needDone')}` : ''}`, { undo: id === undefined ? undefined : () => void undoMovement(id).then(refresh) });
  };
  const done = async (a: Answers) => {
    if (busy) return;
    setBusy(true);
    if (a.source === 'notIncome') { try { await takeFrom(a); } catch (error) { toast(errorText(error)); setBusy(false); } return; }
    const kind = a.source as PaymentKind;
    const starts = startsMonth(kind);
    const entered = Number(a.amount);
    const coversDeficit = !starts && kind !== 'daily' && deficit > 0 && entered <= deficit;
    const destination: PaymentDestination = coversDeficit ? 'keep' : ((a.destination as PaymentDestination | undefined) ?? 'keep');
    const body: PaymentBody = { clientId, kind, amount: entered, on: cairoToday(), destination, ...(starts && left > 0 ? { leftover: a.leftover === 'savings' ? 'savings' : 'keep' } : {}) };
    try {
      const { id } = await addPayment(body);
      refresh();
      router.dismissTo('/home');
      const doneText = coversDeficit
        ? t('money.in.done.coverDeficit', { amount: money(entered) })
        : t(starts ? 'money.in.done.newMonth' : kind === 'daily' ? 'money.in.done.daily' : `money.in.done.${destination}`);
      toast(doneText, { undo: id === undefined ? undefined : () => void undoPayment(id).then(refresh) });
    } catch (error) {
      toast(errorText(error));
      setBusy(false);
    }
  };
  return (
    <Wizard
      key={usual === undefined ? 'waiting' : 'ready'} questions={questions} context={t('home.gotMoney')} initial={{ ...known, amount: known.amount ?? (known.source === 'salary' ? usual : undefined) }} startAt={known.from ? 2 : known.source ? 1 : 0} phase={busy ? 'busy' : 'idle'}
      settle={(a, key) => (key === 'source' ? { ...a, amount: a.source === 'salary' ? usual : undefined, destination: undefined, leftover: undefined, from: undefined } : key === 'from' ? { ...a, account: undefined, amount: undefined, terms: undefined } : a)} onDone={(a) => void done(a)} onExit={goBack}
    />
  );
}
