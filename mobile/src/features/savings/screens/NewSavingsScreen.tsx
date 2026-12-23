import type { SavingsKind } from '@meezan/core/contracts/money/SavingsKind';
import { router } from 'expo-router';
import { useState } from 'react';
import { TileGrid } from '@/components/ui/TileGrid';
import { Header } from '@/components/ui/Header';
import { LinkBtn } from '@/components/ui/LinkBtn';
import { Screen } from '@/components/ui/Screen';
import { Title } from '@/components/ui/Title';
import { Wizard } from '@/components/wizard/Wizard';
import type { Answers } from '@/components/wizard/Wizard';
import { useErrorText } from '@/lib/errors/useErrorText';
import { useSetupFlow } from '@/lib/money/useSetupFlow';
import { useRefreshMoney } from '@/lib/queries/useRefreshMoney';
import { useSavings } from '@/lib/queries/useSavings';
import { toast } from '@/lib/toast/toast';
import { goBack } from '@/lib/nav/goBack';
import { useLocale } from '@/providers/useLocale';
import { savingsApi } from '../api/savingsApi';
import { savingsKinds } from '../hooks/savingsPlaces';
import { useSavingsQuestions } from '../hooks/useSavingsQuestions';

/** Pick a kind, then its amount and where it is. One kind at a time. */
export function NewSavingsScreen() {
  const { t } = useLocale();
  const flow = useSetupFlow('savings');
  const some = (useSavings().data?.length ?? 0) > 0;
  const [kind, setKind] = useState<SavingsKind | null>(null);
  if (kind) return <Details kind={kind} onExit={() => setKind(null)} />;
  return (
    <Screen header={<Header onBack={goBack} middle={flow.middle} end={flow.later} />} footer={flow.firstTime && !some ? <LinkBtn testID="no-savings" title={t('savings.none')} onPress={() => void flow.submit({ savingsDone: true })} /> : undefined}>
      <Title title={t(some ? 'savings.moreTitle' : 'savings.newTitle')} note={t(some ? 'savings.moreNote' : 'savings.newNote')} />
      <TileGrid<SavingsKind> items={savingsKinds.map((k) => ({ key: k, title: t(`savings.kind.${k}`), icon: `savings.${k}` as const }))} onPick={setKind} />
    </Screen>
  );
}

function Details({ kind, onExit }: { kind: SavingsKind; onExit(): void }) {
  const refresh = useRefreshMoney();
  const errorText = useErrorText();
  const questions = useSavingsQuestions(kind);
  const [busy, setBusy] = useState(false);
  const save = async (a: Answers) => {
    if (busy) return;
    setBusy(true);
    try {
      await savingsApi.add({ kind, amount: Number(a.amount), place: String(a.place) });
      refresh();
      router.dismissTo('/savings');
    } catch (error) {
      toast(errorText(error));
      setBusy(false);
    }
  };
  return <Wizard questions={questions} onDone={(a) => void save(a)} onExit={onExit} phase={busy ? 'busy' : 'idle'} />;
}
