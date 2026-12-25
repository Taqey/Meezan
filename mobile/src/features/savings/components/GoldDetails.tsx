import type { SavingsBody } from '@meezan/core/contracts/money/SavingsBody';
import type { SavingsDto } from '@meezan/core/contracts/money/SavingsDto';
import { useState } from 'react';
import { Group } from '@/components/ui/Group';
import { Header } from '@/components/ui/Header';
import { Hint } from '@/components/ui/Hint';
import { LinkBtn } from '@/components/ui/LinkBtn';
import { Row } from '@/components/ui/Row';
import { Screen } from '@/components/ui/Screen';
import { Title } from '@/components/ui/Title';
import { Wizard } from '@/components/wizard/Wizard';
import { usePriceTime } from '@/lib/dates/usePriceTime';
import { useErrorText } from '@/lib/errors/useErrorText';
import { goBack } from '@/lib/nav/goBack';
import { useMoney } from '@/lib/preferences/useMoney';
import { useAssumptions } from '@/lib/queries/useAssumptions';
import { useRefreshMoney } from '@/lib/queries/useRefreshMoney';
import { toast } from '@/lib/toast/toast';
import { useLocale } from '@/providers/useLocale';
import { savingsApi } from '../api/savingsApi';
import { toGoldAnswers, toGoldBody } from '../hooks/goldAnswers';
import { useGoldQuestions } from '../hooks/useGoldQuestions';
import { useGoldText } from '../hooks/useGoldText';
import { usePlaceName } from '../hooks/usePlaceName';

/** Gold by weight is worth what the shop pays now, so its value is shown and its weight is what can be changed. */
export function GoldDetails({ saving }: { saving: SavingsDto }) {
  const { t } = useLocale();
  const money = useMoney();
  const text = useGoldText();
  const when = usePriceTime();
  const placeName = usePlaceName();
  const errorText = useErrorText();
  const refresh = useRefreshMoney();
  const weighed = saving.grams !== undefined;
  const questions = useGoldQuestions(weighed);
  const { goldOn, goldAt, goldBuy21 } = useAssumptions().data ?? {};
  const [editing, setEditing] = useState<'place' | 'karat' | 'grams' | 'amount' | 'worn' | null>(null);
  const { id, ...body } = saving;
  const attempt = async (work: () => Promise<unknown>, after: () => void) => {
    try { await work(); refresh(); after(); } catch (error) { toast(errorText(error)); }
  };
  const save = (next: SavingsBody) => void attempt(() => savingsApi.update(id, next), () => setEditing(null));
  if (editing) return <Wizard questions={questions} only={editing} initial={toGoldAnswers(saving)} opens={(key) => key === 'place' || key === 'karat'} onExit={() => setEditing(null)} onDone={(a) => save(toGoldBody(a))} />;
  const remove = () => void attempt(() => savingsApi.remove(id), () => { goBack(); toast(t('common.deleted'), { undo: () => void savingsApi.add(body).then(refresh) }); });
  const canWeigh = saving.place !== 'goldFund' && goldBuy21 !== undefined;
  return (
    <Screen header={<Header onBack={goBack} end={<LinkBtn testID="delete" color="negative" title={t('common.delete')} onPress={remove} />} />}>
      <Title title={t('savings.kind.gold')} note={t('savings.tapToEdit')} />
      <Group style={{ marginTop: 18 }}>
        {[
          weighed ? <Row key="value" title={t('gold.worth')} value={money(saving.amount)} valueColor="text" valueWeight="semibold" testID="gold-value" /> : <Row key="amount" title={t('savings.amount')} value={money(saving.amount)} testID="edit-amount" onPress={() => setEditing('amount')} />,
          weighed ? <Row key="grams" title={t('gold.weight')} value={text.weight(saving)} testID="edit-grams" onPress={() => setEditing('grams')} /> : null,
          weighed || canWeigh ? <Row key="karat" title={t('gold.karatLabel')} value={weighed ? t('gold.karat', { n: saving.karat ?? 21 }) : t('common.notWritten')} testID="edit-karat" onPress={() => setEditing('karat')} /> : null,
          <Row key="place" title={t('gold.kind')} value={placeName(saving.place) || t('common.notWritten')} testID="edit-place" onPress={() => setEditing('place')} />,
          saving.place === 'jewellery' ? <Row key="worn" title={t('gold.use')} value={t(saving.isForWearing ? 'gold.worn' : 'gold.kept')} testID="edit-worn" onPress={() => setEditing('worn')} /> : null,
        ]}
      </Group>
      {weighed && goldOn ? <Hint text={t('gold.valueHint', { time: when(goldOn, goldAt) })} /> : null}
      {saving.isForWearing ? <Hint text={t('gold.wornHint')} /> : null}
    </Screen>
  );
}
