import { useState } from 'react';
import type { ReactNode } from 'react';
import { View } from 'react-native';
import { useLocale } from '@/providers/useLocale';
import { Btn } from '../ui/Btn';
import type { BtnPhase } from '../ui/Btn';
import { Screen } from '../ui/Screen';
import { WeightPad } from '../ui/WeightPad';

interface WeightQuestionProps {
  value: number;
  unit: string;
  quick?: readonly number[];
  submit: string;
  phase?: BtnPhase;
  way?: 1 | -1;
  header: ReactNode;
  title: ReactNode;
  onAnswer(value: number): void;
}

export function WeightQuestion({ value, unit, quick, submit, phase, way, header, title, onAnswer }: WeightQuestionProps) {
  const { t } = useLocale();
  const [grams, setGrams] = useState(value);
  return (
    <Screen way={way} header={header} stretch footer={<Btn testID="next" title={grams ? submit : t('gold.typeWeight')} disabled={!grams} phase={phase} onPress={() => onAnswer(grams)} />}>
      {title}
      <View style={{ flexGrow: 1 }}><WeightPad value={value} onChange={setGrams} unit={unit} quick={quick} /></View>
    </Screen>
  );
}
