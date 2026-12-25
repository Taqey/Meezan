import type { SavingsBody } from '@meezan/core/contracts/money/SavingsBody';
import type { SavingsDto } from '@meezan/core/contracts/money/SavingsDto';
import { useLocalSearchParams } from 'expo-router';
import { useState } from 'react';
import { Group } from '@/components/ui/Group';
import { Header } from '@/components/ui/Header';
import { LinkBtn } from '@/components/ui/LinkBtn';
import { Row } from '@/components/ui/Row';
import { Screen } from '@/components/ui/Screen';
import { Title } from '@/components/ui/Title';
import { Wizard } from '@/components/wizard/Wizard';
import { useErrorText } from '@/lib/errors/useErrorText';
import { useMoney } from '@/lib/preferences/useMoney';
import { useRefreshMoney } from '@/lib/queries/useRefreshMoney';
import { useSavings } from '@/lib/queries/useSavings';
import { toast } from '@/lib/toast/toast';
import { goBack } from '@/lib/nav/goBack';
import { useLocale } from '@/providers/useLocale';
import { savingsApi } from '../api/savingsApi';
import { GoldDetails } from '../components/GoldDetails';
import { usePlaceName } from '../hooks/usePlaceName';
import { useSavingsQuestions } from '../hooks/useSavingsQuestions';

export function SavingScreen() {
  const { id } = useLocalSearchParams<{ id: string }>();
  const saving = useSavings().data?.find((x) => x.id === Number(id));
  return saving ? saving.kind === 'gold' ? <GoldDetails saving={saving} /> : <Details saving={saving} /> : <Screen header={<Header onBack={goBack} />} />;
}

function Details({ saving }: { saving: SavingsDto }) {
  const { t } = useLocale();
  const money = useMoney();
  const placeName = usePlaceName();
  const errorText = useErrorText();
  const refresh = useRefreshMoney();
  const questions = useSavingsQuestions(saving.kind);
  const [editing, setEditing] = useState<'amount' | 'place' | null>(null);
  const body: SavingsBody = { kind: saving.kind, amount: saving.amount, place: saving.place, maturesOn: saving.maturesOn };
  const attempt = async (work: () => Promise<unknown>, after: () => void) => {
    try { await work(); refresh(); after(); } catch (error) { toast(errorText(error)); }
  };
  if (editing) {
    return <Wizard questions={questions} only={editing} initial={{ amount: saving.amount, place: saving.place }} onExit={() => setEditing(null)} onDone={(a) => void attempt(() => savingsApi.update(saving.id, { ...body, amount: Number(a.amount), place: String(a.place) }), () => setEditing(null))} />;
  }
  const remove = () => void attempt(() => savingsApi.remove(saving.id), () => { goBack(); toast(t('common.deleted'), { undo: () => void savingsApi.add(body).then(refresh) }); });
  return (
    <Screen header={<Header onBack={goBack} end={<LinkBtn testID="delete" color="negative" title={t('common.delete')} onPress={remove} />} />}>
      <Title title={t(`savings.kind.${saving.kind}`)} note={t('savings.tapToEdit')} />
      <Group style={{ marginTop: 18 }}>
        <Row title={t('savings.amount')} value={money(saving.amount)} testID="edit-amount" onPress={() => setEditing('amount')} />
        <Row title={t(saving.kind === 'certificate' ? 'savings.when' : 'savings.where')} value={placeName(saving.place) || t('common.notWritten')} onPress={() => setEditing('place')} />
      </Group>
    </Screen>
  );
}
