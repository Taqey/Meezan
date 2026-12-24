import type { MoneySetupBody } from '@meezan/core/contracts/money/MoneySetupBody';
import type { MoneySetupDto } from '@meezan/core/contracts/money/MoneySetupDto';
import type { SetupStep } from '@meezan/core/contracts/money/SetupStep';
import { router } from 'expo-router';
import { useState } from 'react';
import { Dots } from '@/components/ui/Dots';
import { LinkBtn } from '@/components/ui/LinkBtn';
import { useErrorText } from '@/lib/errors/useErrorText';
import { useAccount } from '@/lib/queries/useAccount';
import { useMoneySetup } from '@/lib/queries/useMoneySetup';
import { useSaveSetup } from '@/lib/queries/useSaveSetup';
import { toast } from '@/lib/toast/toast';
import { goBack } from '@/lib/nav/goBack';
import { useLocale } from '@/providers/useLocale';
import { setupRoute } from './setupRoute';

/** The first money questions: save, move to the next one that is still open, and stop at any time. */
export function useSetupFlow(step: SetupStep) {
  const { t } = useLocale();
  const errorText = useErrorText();
  const setup = useMoneySetup();
  const account = useAccount();
  const save = useSaveSetup();
  const [busy, setBusy] = useState(false);
  const kinds = account.data?.details?.incomeKinds ?? ['salary'];
  const steps: SetupStep[] = kinds.includes('salary') ? ['income', 'payday', 'essentials', 'commitments', 'savings'] : ['income', 'essentials', 'commitments', 'savings'];
  // Decided once: the last answer must not turn the first run into an edit.
  const [firstRun, setFirstRun] = useState<boolean | null>(null);
  if (firstRun === null && setup.data) setFirstRun(setup.data.pending.length > 0);
  const firstTime = firstRun ?? false;
  const home = () => { if (router.canDismiss()) router.dismissAll(); router.replace('/home'); };
  const next = (now: MoneySetupDto) => {
    if (now.pending.length) { router.push(setupRoute(now.pending)); return; }
    home();
    toast(t('setup.ready'));
  };
  return {
    setup: setup.data,
    kinds,
    firstTime,
    busy,
    middle: firstTime ? <Dots at={steps.indexOf(step) + 1} of={steps.length} /> : undefined,
    later: firstTime ? <LinkBtn testID="later" title={t('common.later')} onPress={home} /> : undefined,
    /** Outside the first run an answer is an edit, so it returns where it came from. */
    submit: async (body: MoneySetupBody) => {
      if (busy) return;
      setBusy(true);
      try {
        const now = await save(body);
        if (firstTime) next(now); else goBack();
      } catch (error) {
        toast(errorText(error));
      } finally {
        setBusy(false);
      }
    },
  };
}
