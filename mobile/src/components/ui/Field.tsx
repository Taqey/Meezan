import { useEffect, useState } from 'react';
import type { Ref } from 'react';
import { TextInput, View } from 'react-native';
import type { TextInputInstance, TextInputProps } from 'react-native';
import Animated, { interpolateColor, useAnimatedStyle, useSharedValue, withSequence, withTiming } from 'react-native-reanimated';
import { ease } from '@/lib/motion/easing';
import { fonts } from '@/lib/theme/fonts';
import type { Palette } from '@/lib/theme/palette';
import { useLocale } from '@/providers/useLocale';
import { useTheme } from '@/providers/useTheme';
import { Icon } from './icons/Icon';
import { Tap } from './Tap';
import { Txt } from './Txt';
import { useShort } from './useShort';

interface FieldProps extends Pick<TextInputProps, 'autoComplete' | 'keyboardType' | 'inputMode' | 'onSubmitEditing' | 'returnKeyType' | 'autoFocus' | 'maxLength' | 'onBlur' | 'onFocus'> {
  label: string;
  value: string;
  onChange(value: string): void;
  error?: string;
  /** Shows the green check. */
  good?: boolean;
  /** Emails, passwords and numbers read left to right in both languages. */
  latin?: boolean;
  secret?: boolean;
  surface?: keyof Palette;
  ref?: Ref<TextInputInstance>;
  testID?: string;
}

/** The label floats, the box never moves, and a mistake is said in words under it. */
export function Field({ label, value, onChange, error, good, latin, secret, surface = 'field', ref, testID, onBlur, onFocus, ...input }: FieldProps) {
  const { c } = useTheme();
  const { t, rtl } = useLocale();
  const short = useShort();
  const [focused, setFocused] = useState(false);
  const [shown, setShown] = useState(false);
  const height = short ? 64 : 72;
  const lifted = focused || value.length > 0;
  const lift = useSharedValue(lifted ? 1 : 0);
  const shake = useSharedValue(0);
  const tick = useSharedValue(good ? 1 : 0);
  useEffect(() => { lift.set(withTiming(lifted ? 1 : 0, { duration: 240, easing: ease })); }, [lift, lifted]);
  useEffect(() => { tick.set(withTiming(good ? 1 : 0, { duration: 300, easing: ease })); }, [good, tick]);
  useEffect(() => { if (error) shake.set(withSequence(...[9, -8, 5, -3, 0].map((x) => withTiming(x, { duration: 76 })))); }, [error, shake]);
  const back = error ? c.errorField : focused ? c.fieldFocus : c[surface];
  const labelStyle = useAnimatedStyle(() => ({ transform: [{ translateY: -13 * lift.value }, { scale: 1 - 0.2 * lift.value }], color: interpolateColor(lift.value, [0, 1], [c.placeholder, c.text]) }), [c]);
  const box = useAnimatedStyle(() => ({ transform: [{ translateX: shake.value }] }));
  const mark = useAnimatedStyle(() => ({ transform: [{ scale: tick.value }] }));
  // "end" is the physical left in Arabic, where Latin text starts.
  const ends = latin && rtl;
  return (
    <View style={{ marginTop: 12 }}>
      <Animated.View style={[{ height, borderRadius: 20, backgroundColor: back }, box]}>
        <Animated.Text numberOfLines={1} pointerEvents="none" style={[{ position: 'absolute', start: 18, end: secret ? 92 : good === undefined ? 18 : 50, top: short ? 17 : 21, fontFamily: fonts.medium, fontSize: 18, lineHeight: 28, textAlign: 'start' as 'left', transformOrigin: rtl ? 'right' : 'left' }, labelStyle]}>{label}</Animated.Text>
        <TextInput
          {...input} ref={ref} testID={testID} value={value} onChangeText={onChange} accessibilityLabel={label} accessibilityHint={error} secureTextEntry={secret && !shown} autoCapitalize="none" autoCorrect={false} spellCheck={false}
          onFocus={(e) => { setFocused(true); onFocus?.(e); }} onBlur={(e) => { setFocused(false); onBlur?.(e); }} selectionColor={c.accent} cursorColor={c.positive} maxFontSizeMultiplier={1.2}
          style={{ position: 'absolute', top: 0, bottom: 0, start: 0, end: 0, paddingTop: short ? 24 : 28, paddingBottom: 4, paddingStart: 18, paddingEnd: secret ? 92 : 50, fontFamily: fonts.semibold, fontSize: 21, color: c.text, textAlign: (ends ? 'end' : 'start') as 'left', writingDirection: latin ? 'ltr' : 'auto', outlineStyle: 'none' as 'solid' }}
        />
        {secret ? (
          <Tap onPress={() => setShown(!shown)} ripple={false} label={t(shown ? 'field.hide' : 'field.showOf', { name: label })} state={{ selected: shown }} style={{ position: 'absolute', end: 6, top: (height - 46) / 2, height: 46, paddingHorizontal: 12, justifyContent: 'center' }}>
            <Txt size={16} weight="semibold">{t(shown ? 'field.hide' : 'field.show')}</Txt>
          </Tap>
        ) : (
          <Animated.View pointerEvents="none" style={[{ position: 'absolute', end: 16, top: (height - 26) / 2 }, mark]}><Icon name="check" size={26} stroke={3} color="positive" /></Animated.View>
        )}
      </Animated.View>
      {error ? <Txt accessibilityRole="alert" accessibilityLiveRegion="polite" size={15.5} weight="semibold" color="negative" style={{ marginTop: 6 }}>{error}</Txt> : null}
    </View>
  );
}
