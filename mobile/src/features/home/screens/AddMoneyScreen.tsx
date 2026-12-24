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
import { useAccount } from '@/lib/queries/useAccount';
import { useMoneySetup } from '@/lib/queries/useMoneySetup';
import { useMonth } from '@/lib/queries/useMonth';
import { useRefreshMoney } from '@/lib/queries/useRefreshMoney';
import { toast } from '@/lib/toast/toast';
import { goBack } from '@/lib/nav/goBack';
import { useLocale } from '@/providers/useLocale';
import { addPayment, undoPayment } from '../api/payments';
import { startsMonth, useMoneyInQuestions } from '../hooks/useMoneyInQuestions';

/** "I got money": what it is, how much, and where it goes. A salary, a job or an owner draw starts a new month. */
export function AddMoneyScreen() {
  const { t } = useLocale();
  const errorText = useErrorText();
  const refresh = useRefreshMoney();
  const usual = useMoneySetup().data?.usualIncome;
  const month = useMonth().data;
  const salary = useAccount().data?.details?.incomeKinds.includes('salary') ?? true;
  // Money that was never really received cannot be left over.
  const left = month && (salary || month.received + month.extraIncome > 0) ? month.left : 0;
  const questions = useMoneyInQuestions(left);
  const [source] = useState(() => { const s = useAddMoney.getState().source; useAddMoney.getState().from(undefined); return s; });
  const [clientId] = useState(newId);
  const [busy, setBusy] = useState(false);
  const done = async (a: Answers) => {
    if (busy) return;
    setBusy(true);
    const kind = a.source as PaymentKind;
    const starts = startsMonth(kind);
    const destination = (a.destination as PaymentDestination | undefined) ?? 'keep';
    const body: PaymentBody = { clientId, kind, amount: Number(a.amount), on: cairoToday(), destination, ...(starts && left > 0 ? { leftover: a.leftover === 'savings' ? 'savings' : 'keep' } : {}) };
    try {
      const { id } = await addPayment(body);
      refresh();
      router.dismissTo('/home');
      toast(t(starts ? 'money.in.done.newMonth' : kind === 'daily' ? 'money.in.done.daily' : `money.in.done.${destination}`), { undo: id === undefined ? undefined : () => void undoPayment(id).then(refresh) });
    } catch (error) {
      toast(errorText(error));
      setBusy(false);
    }
  };
  return (
    <Wizard
      key={usual === undefined ? 'waiting' : 'ready'} questions={questions} context={t('home.gotMoney')} initial={source ? { source, amount: source === 'salary' ? usual : undefined } : {}} startAt={source ? 1 : 0} phase={busy ? 'busy' : 'idle'}
      settle={(a, key) => (key === 'source' ? { ...a, amount: a.source === 'salary' ? usual : undefined, destination: undefined, leftover: undefined } : a)} onDone={(a) => void done(a)} onExit={goBack}
    />
  );
}
