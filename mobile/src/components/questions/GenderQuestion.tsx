import type { Gender } from '@meezan/core/contracts/account/Gender';
import { useState } from 'react';
import { useWindowDimensions, View } from 'react-native';
import { useLocale } from '@/providers/useLocale';
import { ChoiceBox } from '../ui/ChoiceBox';
import { Header } from '../ui/Header';
import { Screen } from '../ui/Screen';
import { Title } from '../ui/Title';
import { Txt } from '../ui/Txt';
import { Portrait } from './Portrait';
import type { QuestionProps } from './QuestionProps';

export function GenderQuestion({ value, onDone, onBack, middle }: QuestionProps<Gender | undefined>) {
  const { t } = useLocale();
  const { height, width } = useWindowDimensions();
  const [picked, setPicked] = useState(value);
  const tall = Math.min(230, height * 0.34);
  return (
    <Screen header={<Header onBack={onBack} middle={middle} />}>
      <Title title={t('gender.title')} />
      <View accessibilityRole="radiogroup" style={{ flexDirection: 'row', gap: 12, marginTop: 24 }}>
        {(['male', 'female'] as const).map((g) => {
          const on = picked === g;
          return (
            <ChoiceBox key={g} on={on} label={t(`gender.${g}`)} testID={g} onPress={() => { setPicked(g); setTimeout(() => onDone(g), 320); }} style={{ flex: 1, height: tall, borderRadius: 28, paddingHorizontal: 8 }}>
              <View style={{ alignItems: 'center', gap: 14 }}>
                <Portrait gender={g} size={Math.min(tall * 0.62, width * 0.34)} />
                <Txt size={20} weight="display" align="center" color={on ? 'onAccent' : 'text'}>{t(`gender.${g}`)}</Txt>
              </View>
            </ChoiceBox>
          );
        })}
      </View>
    </Screen>
  );
}
