import type { Gender } from '@meezan/core/contracts/account/Gender';
import { useState } from 'react';
import { useWindowDimensions, View } from 'react-native';
import Svg, { Path } from 'react-native-svg';
import { useLocale } from '@/providers/useLocale';
import { useTheme } from '@/providers/useTheme';
import { ChoiceBox } from '../ui/ChoiceBox';
import { Header } from '../ui/Header';
import { Screen } from '../ui/Screen';
import { Title } from '../ui/Title';
import { Txt } from '../ui/Txt';
import type { QuestionProps } from './QuestionProps';

const FIGURES: Record<Gender, { body: string[]; face?: string }> = {
  male: { body: ['M60 14c-15 0-25 10-25 25v7c0 15 11 28 25 28s25-13 25-28v-7c0-15-10-25-25-25z', 'M12 120c1-22 13-34 33-38 4 6 9 9 15 9s11-3 15-9c20 4 32 16 33 38z'] },
  female: { body: ['M60 10C39 10 29 25 29 44c0 17-3 28-10 37 9 5 19 6 27 4 3 5 8 8 14 8s11-3 14-8c8 2 18 1 27-4-7-9-10-20-10-37 0-19-10-34-31-34z', 'M12 120c1-16 8-27 21-32 7 1 13 1 17-1 3 3 6 4 10 4s7-1 10-4c4 2 10 2 17 1 13 5 20 16 21 32z'], face: 'M60 28c-5 7-12 11-20 12v7c0 14 9 26 20 26s20-12 20-26v-7c-8-1-15-5-20-12z' },
};

export function GenderQuestion({ value, onDone, onBack, middle }: QuestionProps<Gender | undefined>) {
  const { t } = useLocale();
  const { c } = useTheme();
  const { height } = useWindowDimensions();
  const [picked, setPicked] = useState(value);
  const tall = Math.min(290, height * 0.42);
  return (
    <Screen header={<Header onBack={onBack} middle={middle} />}>
      <Title title={t('gender.title')} />
      <View accessibilityRole="radiogroup" style={{ flexDirection: 'row', gap: 12, marginTop: 24 }}>
        {(['male', 'female'] as const).map((g) => {
          const on = picked === g;
          const figure = FIGURES[g];
          return (
            <ChoiceBox key={g} on={on} label={t(`gender.${g}`)} testID={g} onPress={() => { setPicked(g); setTimeout(() => onDone(g), 320); }} style={{ flex: 1, height: tall, borderRadius: 28, justifyContent: 'flex-end', paddingBottom: 18 }}>
              <View style={{ alignItems: 'center', gap: 14 }}>
                <Svg width={tall * 0.52} height={tall * 0.52} viewBox="0 0 120 120">
                  {figure.body.map((d) => <Path key={d} d={d} fill={on ? c.onPrimary : c.text} />)}
                  {figure.face ? <Path d={figure.face} fill={on ? c.primary : c.field} /> : null}
                </Svg>
                <Txt size={20} weight="display" align="center" color={on ? 'onPrimary' : 'text'}>{t(`gender.${g}`)}</Txt>
              </View>
            </ChoiceBox>
          );
        })}
      </View>
    </Screen>
  );
}
