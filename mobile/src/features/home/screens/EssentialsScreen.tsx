import { router, useLocalSearchParams } from 'expo-router';
import { useState } from 'react';
import { LinkBtn } from '@/components/ui/LinkBtn';
import { QuestionScreen } from '@/components/wizard/QuestionScreen';
import { useErrorText } from '@/lib/errors/useErrorText';
import { around } from '@/lib/format/around';
import { goBack } from '@/lib/nav/goBack';
import { useMoneySetup } from '@/lib/queries/useMoneySetup';
import { useSaveSetup } from '@/lib/queries/useSaveSetup';
import { toast } from '@/lib/toast/toast';
import { useLocale } from '@/providers/useLocale';

/** What the essentials take in a month. It serves the plan and the emergency target, and never lowers the money in hand. */
export function EssentialsScreen() {
  const { t } = useLocale();
  const first = useLocalSearchParams<{ first?: string }>().first === '1';
  const setup = useMoneySetup().data;
  const save = useSaveSetup();
  const errorText = useErrorText();
  const [busy, setBusy] = useState(false);
  const leave = () => { if (!first) { goBack(); return; } if (router.canDismiss()) router.dismissAll(); router.replace('/home'); toast(t('setup.ready')); };
  const answer = async (amount: number) => {
    if (busy) return;
    setBusy(true);
    try { await save({ essentials: amount }); leave(); } catch (error) { toast(errorText(error)); setBusy(false); }
  };
  return (
    <QuestionScreen
      key={setup ? 'ready' : 'waiting'} question={{ key: 'essentials', kind: 'amount', title: t('essentials.title'), note: t('essentials.note'), unit: t('common.poundsMonth'), zeroOk: true, quick: around(setup?.usualIncome ?? 0, [0.2, 0.3, 0.4, 0.5]) ?? [3000, 5000, 8000, 12000] }}
      value={setup?.essentialsTold ? setup.essentials : undefined} submit={first ? undefined : t('common.save')} phase={busy ? 'busy' : 'idle'} onBack={leave} onAnswer={(value) => void answer(Number(value))}
      end={first ? <LinkBtn testID="later" title={t('common.later')} onPress={leave} /> : undefined}
    />
  );
}
