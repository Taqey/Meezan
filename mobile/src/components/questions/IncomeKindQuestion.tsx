import type { IncomeKind } from '@meezan/core/contracts/account/IncomeKind';
import { useState } from 'react';
import { View } from 'react-native';
import { useLocale } from '@/providers/useLocale';
import { Btn } from '../ui/Btn';
import { Choice } from '../ui/Choice';
import { Header } from '../ui/Header';
import { Screen } from '../ui/Screen';
import { Title } from '../ui/Title';
import type { QuestionProps } from './QuestionProps';

const KINDS: readonly IncomeKind[] = ['salary', 'freelance', 'daily', 'business'];

export function IncomeKindQuestion({ value, onDone, onBack, middle, submit, phase }: QuestionProps<IncomeKind[]>) {
  const { t } = useLocale();
  const [picked, setPicked] = useState(value);
  const toggle = (kind: IncomeKind) => setPicked(KINDS.filter((k) => (k === kind ? !picked.includes(k) : picked.includes(k))));
  return (
    <Screen header={<Header onBack={onBack} middle={middle} />} footer={<Btn testID="next" disabled={!picked.length} phase={phase} title={picked.length ? (submit ?? t('common.continue')) : t('incomeKind.pick')} onPress={() => onDone(picked)} />}>
      <Title title={t('incomeKind.title')} note={t('incomeKind.note')} />
      <View style={{ gap: 12, marginTop: 22 }}>
        {KINDS.map((kind) => <Choice key={kind} many on={picked.includes(kind)} title={t(`incomeKind.${kind}`)} note={t(`incomeKind.${kind}.note`)} onPress={() => toggle(kind)} />)}
      </View>
    </Screen>
  );
}
