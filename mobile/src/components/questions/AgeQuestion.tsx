import { useState } from 'react';
import { useLocale } from '@/providers/useLocale';
import { Btn } from '../ui/Btn';
import { Header } from '../ui/Header';
import { Screen } from '../ui/Screen';
import { SliderField } from '../ui/SliderField';
import { Title } from '../ui/Title';
import type { QuestionProps } from './QuestionProps';

export function AgeQuestion({ value, onDone, onBack, middle, submit, phase }: QuestionProps<number>) {
  const { t } = useLocale();
  const [age, setAge] = useState(value);
  return (
    <Screen header={<Header onBack={onBack} middle={middle} />} footer={<Btn testID="next" title={submit ?? t('common.continue')} phase={phase} onPress={() => onDone(age)} />}>
      <Title title={t('age.title')} note={t('age.note')} />
      <SliderField value={age} onChange={setAge} min={16} max={80} step={1} unit={t('age.unit')} label={t('age.title')} />
    </Screen>
  );
}
