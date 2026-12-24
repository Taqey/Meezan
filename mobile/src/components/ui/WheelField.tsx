import { useEffect, useRef, useState } from 'react';
import { TextInput, View } from 'react-native';
import Animated, { useAnimatedScrollHandler, useSharedValue } from 'react-native-reanimated';
import { scheduleOnRN } from 'react-native-worklets';
import { formatNumber } from '@/lib/format/formatNumber';
import { parseNumber } from '@/lib/format/parseNumber';
import { buzz } from '@/lib/haptics/buzz';
import { fonts } from '@/lib/theme/fonts';
import { useLocale } from '@/providers/useLocale';
import { useTheme } from '@/providers/useTheme';
import { Chip } from './Chip';
import { Tap } from './Tap';
import { Txt } from './Txt';
import { useShort } from './useShort';
import { WheelRow } from './WheelRow';

interface WheelFieldProps {
  value: number;
  onChange(value: number): void;
  min: number;
  max: number;
  step: number;
  unit: string;
  label: string;
}

/** Rows drawn above and below the middle one. A long range never draws more. */
const AROUND = 7;

/** A bounded number on an upright wheel: spin it, tap a number near the middle, or tap the middle one and type. */
export function WheelField({ value, onChange, min, max, step, unit, label }: WheelFieldProps) {
  const { c } = useTheme();
  const { t } = useLocale();
  const row = useShort() ? 50 : 62;
  const top = Math.max(max, value);
  const last = Math.round((top - min) / step);
  const indexOf = (v: number) => Math.min(last, Math.max(0, Math.round((v - min) / step)));
  const valueAt = (i: number) => Number((min + i * step).toFixed(4));
  const at = indexOf(value);

  const wheel = useRef<Animated.ScrollView>(null);
  const [middle, setMiddle] = useState(at);
  const [draft, setDraft] = useState<string | null>(null);
  // The number the wheel itself last reported, so its own changes do not scroll it again.
  const told = useRef(at);
  const offset = useSharedValue(at * row);
  const seen = useSharedValue(at);

  const pass = (i: number) => {
    setMiddle(i);
    if (i === told.current) return;
    told.current = i;
    buzz();
    onChange(valueAt(i));
  };
  const onScroll = useAnimatedScrollHandler((e) => {
    offset.set(e.contentOffset.y);
    const i = Math.min(last, Math.max(0, Math.round(e.contentOffset.y / row)));
    if (i !== seen.value) {
      seen.set(i);
      scheduleOnRN(pass, i);
    }
  });
  useEffect(() => {
    if (at === told.current) return;
    told.current = at;
    wheel.current?.scrollTo({ y: at * row, animated: Math.abs(at - middle) <= AROUND * 3 });
  }, [at, middle, row]);

  const go = (i: number) => wheel.current?.scrollTo({ y: Math.min(last, Math.max(0, i)) * row, animated: true });
  const finish = () => {
    if (draft === null) return;
    if (draft.trim()) onChange(valueAt(indexOf(parseNumber(draft))));
    setDraft(null);
  };
  const size = String(formatNumber(valueAt(last))).length > 5 ? row * 0.6 : row * 0.82;
  const from = Math.max(0, middle - AROUND);
  const rows = Array.from({ length: Math.min(last, middle + AROUND) - from + 1 }, (_, i) => from + i);
  return (
    <View style={{ marginTop: 18 }}>
      <View
        accessible={draft === null} accessibilityRole="adjustable" accessibilityLabel={label} accessibilityValue={{ min, max: top, now: value, text: `${formatNumber(value)} ${unit}` }}
        accessibilityActions={[{ name: 'increment' }, { name: 'decrement' }, { name: 'activate', label: t('slider.type') }]}
        onAccessibilityAction={(e) => { if (e.nativeEvent.actionName === 'activate') setDraft(''); else onChange(valueAt(indexOf(value) + (e.nativeEvent.actionName === 'increment' ? (at < last ? 1 : 0) : at > 0 ? -1 : 0))); }}
        style={{ height: row * 5, justifyContent: 'center' }}
      >
        <View pointerEvents="none" style={{ position: 'absolute', start: 0, end: 0, top: row * 2 - 4, height: row + 8, borderRadius: 20, backgroundColor: c.accentSoft }} />
        {draft === null ? (
          <Animated.ScrollView
            ref={wheel} testID="wheel" nestedScrollEnabled showsVerticalScrollIndicator={false} snapToInterval={row} decelerationRate="fast" scrollEventThrottle={16} overScrollMode="never"
            contentOffset={{ x: 0, y: at * row }} onLayout={() => wheel.current?.scrollTo({ y: at * row, animated: false })} onScroll={onScroll}
            style={{ height: row * 5 }} contentContainerStyle={{ paddingVertical: row * 2 }}
          >
            <View style={{ height: (last + 1) * row }}>
              {rows.map((i) => <WheelRow key={i} at={i} row={row} size={size} text={formatNumber(valueAt(i))} offset={offset} />)}
              {rows.map((i) => (
                <Tap key={i} ripple={false} scale={1} onPress={() => (i === middle ? setDraft('') : go(i))} label={i === middle ? t('slider.type') : formatNumber(valueAt(i))} testID={i === middle ? 'wheel-type' : undefined} style={{ position: 'absolute', top: i * row, start: 0, end: 0, height: row }}>{null}</Tap>
              ))}
            </View>
          </Animated.ScrollView>
        ) : (
          <TextInput
            autoFocus accessibilityLabel={t('slider.type')} testID="wheel-input" inputMode="decimal" value={draft} placeholder={formatNumber(value)} placeholderTextColor={c.placeholder} onChangeText={setDraft} onBlur={finish} onSubmitEditing={finish} returnKeyType="done"
            selectionColor={c.accent} allowFontScaling={false} style={{ zIndex: 1, height: row + 8, color: c.text, textAlign: 'center', fontFamily: fonts.display, fontSize: size, paddingVertical: 0, outlineStyle: 'none' as 'solid' }}
          />
        )}
        <View pointerEvents="none" style={{ position: 'absolute', end: 22, top: row * 2 - 4, height: row + 8, justifyContent: 'center' }}><Txt size={17} weight="semibold" color="onAccentSoft">{unit}</Txt></View>
      </View>
      {top >= 60 && step === 1 && min === 1 && top <= 120 ? (
        <View style={{ flexDirection: 'row', gap: 8, marginTop: 14 }}>{[6, 12, 24, 36].map((v) => <Chip key={v} tight title={String(v)} onPress={() => onChange(v)} style={{ flex: 1, minHeight: 44, paddingHorizontal: 4 }} />)}</View>
      ) : null}
    </View>
  );
}
