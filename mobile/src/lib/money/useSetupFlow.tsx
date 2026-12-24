import type { MoneySetupBody } from '@meezan/core/contracts/money/MoneySetupBody';
import type { PaymentBody } from '@meezan/core/contracts/money/PaymentBody';
import { router } from 'expo-router';
import { useState } from 'react';
import { LinkBtn } from '@/components/ui/LinkBtn';
import { api } from '@/lib/apiClient';
import { cairoToday } from '@/lib/dates/cairoToday';
import { useErrorText } from '@/lib/errors/useErrorText';
import { newId } from '@/lib/ids/newId';
import { useAccount } from '@/lib/queries/useAccount';
import { useMoneySetup } from '@/lib/queries/useMoneySetup';
import { useRefreshMoney } from '@/lib/queries/useRefreshMoney';
import { useSaveSetup } from '@/lib/queries/useSaveSetup';
import { toast } from '@/lib/toast/toast';
import { goBack } from '@/lib/nav/goBack';
import { useLocale } from '@/providers/useLocale';

/** The income question; the essentials follow it the first time. Both can be put off. */
export function useSetupFlow() {
  const { t } = useLocale();
  const errorText = useErrorText();
  const setup = useMoneySetup();
  const account = useAccount();
  const save = useSaveSetup();
  const refresh = useRefreshMoney();
  const [clientId] = useState(newId);
  const [busy, setBusy] = useState(false);
  // Decided once: the answer must not turn the first run into an edit.
  const [firstRun, setFirstRun] = useState<boolean | null>(null);
  if (firstRun === null && setup.data) setFirstRun(setup.data.pending.length > 0);
  const firstTime = firstRun ?? false;
  const home = () => { if (router.canDismiss()) router.dismissAll(); router.replace('/home'); };
  const run = async (work: () => Promise<unknown>) => {
    if (busy) return;
    setBusy(true);
    try {
      await work();
      if (firstTime) router.replace('/setup/essentials?first=1'); else goBack();
    } catch (error) {
      toast(errorText(error));
    } finally {
      setBusy(false);
    }
  };
  return {
    setup: setup.data,
    kinds: account.data?.details?.incomeKinds ?? ['salary'],
    firstTime,
    busy,
    later: firstTime ? <LinkBtn testID="later" title={t('common.later')} onPress={home} /> : undefined,
    submit: (body: MoneySetupBody) => run(() => save(body)),
    /** The first salary: real money, so all of it is in hand. */
    receive: (amount: number) => run(async () => {
      const body: PaymentBody = { clientId, kind: 'salary', amount, on: cairoToday(), destination: 'keep' };
      await api.post('/money/payments', body);
      refresh();
    }),
  };
}
