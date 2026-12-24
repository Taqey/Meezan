import { useLocalSearchParams } from 'expo-router';
import { useState } from 'react';
import type { Question } from '@/components/wizard/Question';
import { Wizard } from '@/components/wizard/Wizard';
import type { Answers } from '@/components/wizard/Wizard';
import { useErrorText } from '@/lib/errors/useErrorText';
import { emergencyFund } from '@/lib/money/emergencyFund';
import { undoMovement } from '@/lib/money/undoMovement';
import { goBack } from '@/lib/nav/goBack';
import { useMoney } from '@/lib/preferences/useMoney';
import { useEmergency } from '@/lib/queries/useEmergency';
import { useRefreshMoney } from '@/lib/queries/useRefreshMoney';
import { useSavings } from '@/lib/queries/useSavings';
import { toast } from '@/lib/toast/toast';
import { useLocale } from '@/providers/useLocale';

/** Between savings and the emergency fund. The money in hand does not change. */
export function EmergencyMoveScreen() {
  const { t } = useLocale();
  const money = useMoney();
  const errorText = useErrorText();
  const refresh = useRefreshMoney();
  const out = useLocalSearchParams<{ way?: string }>().way === 'out';
  const saved = useEmergency().data?.saved ?? 0;
  const list = (useSavings().data ?? []).filter((x) => x.amount > 0);
  const [busy, setBusy] = useState(false);
  const accountOf = (a: Answers) => list.find((x) => x.id === Number(a.account)) ?? list[0];
  const questions = (a: Answers): Question[] => [
    ...(!out && list.length > 1 ? [{ key: 'account', kind: 'choice', title: t('emergency.moveFrom'), options: list.map((x) => ({ value: x.id, title: t(`savings.kind.${x.kind}`), note: money(x.amount) })) } as const] : []),
    { key: 'amount', kind: 'amount', title: t(out ? 'emergency.outTitle' : 'emergency.inTitle'), note: t('emergency.available', { amount: money(out ? saved : accountOf(a)?.amount ?? 0) }), quick: [1000, 3000, 5000, 10000] },
  ];
  const move = async (a: Answers) => {
    if (busy) return;
    setBusy(true);
    try {
      const { id } = await emergencyFund.move({ way: out ? 'out' : 'in', amount: Number(a.amount), savingsId: out ? undefined : accountOf(a)?.id });
      refresh();
      goBack();
      toast(t(out ? 'emergency.outDone' : 'assistant.moved'), { undo: id === undefined ? undefined : () => void undoMovement(id).then(refresh) });
    } catch (error) { toast(errorText(error)); setBusy(false); }
  };
  return <Wizard questions={questions} context={t('assistant.emergency')} onDone={(a) => void move(a)} onExit={goBack} phase={busy ? 'busy' : 'idle'} />;
}
