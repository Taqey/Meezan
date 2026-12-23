import { useState } from 'react';
import { View } from 'react-native';
import { useLocale } from '@/providers/useLocale';
import { Btn } from '../ui/Btn';
import { Header } from '../ui/Header';
import { RollingNumber } from '../ui/RollingNumber';
import { RoundBtn } from '../ui/RoundBtn';
import { Screen } from '../ui/Screen';
import { Title } from '../ui/Title';
import type { QuestionProps } from './QuestionProps';

const MOST = 15;

export function DependantsCountQuestion({ value, onDone, onBack, middle, submit, phase }: QuestionProps<number>) {
  const { t } = useLocale();
  const [count, setCount] = useState(Math.max(1, value));
  return (
    <Screen header={<Header onBack={onBack} middle={middle} />} footer={<Btn testID="next" title={submit ?? t('common.continue')} phase={phase} onPress={() => onDone(count)} />}>
      <Title title={t('dependantsCount.title')} note={t('dependantsCount.note')} />
      <View style={{ flexDirection: 'row', alignItems: 'center', justifyContent: 'space-between', marginTop: 22 }}>
        <RoundBtn sign="minus" size={64} onPress={() => setCount(Math.max(1, count - 1))} />
        <RollingNumber value={count} size={64} align="center" />
        <RoundBtn sign="plus" size={64} onPress={() => setCount(Math.min(MOST, count + 1))} />
      </View>
    </Screen>
  );
}
