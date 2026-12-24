import { useState } from 'react';
import { TextInput, View } from 'react-native';
import { Gesture, GestureDetector } from 'react-native-gesture-handler';
import { formatNumber } from '@/lib/format/formatNumber';
import { parseNumber } from '@/lib/format/parseNumber';
import { buzz } from '@/lib/haptics/buzz';
import { fonts } from '@/lib/theme/fonts';
import { useLocale } from '@/providers/useLocale';
import { useTheme } from '@/providers/useTheme';
import { Chip } from './Chip';
import { RoundBtn } from './RoundBtn';
import { Txt } from './Txt';

interface SliderFieldProps {
  value: number;
  onChange(value: number): void;
  min: number;
  max: number;
  step: number;
  unit: string;
  label: string;
}

const THUMB = 34;

/** A bounded number: drag, nudge with − and +, or type it. */
export function SliderField({ value, onChange, min, max, step, unit, label }: SliderFieldProps) {
  const { c } = useTheme();
  const { t, rtl } = useLocale();
  const [width, setWidth] = useState(0);
  const [draft, setDraft] = useState<string | null>(null);
  const top = Math.max(max, value);
  const clamp = (v: number) => Math.min(top, Math.max(min, Math.round(v / step) * step));
  const part = (Math.max(min, value) - min) / (top - min || 1);
  const set = (next: number) => { if (next !== value) { buzz(); onChange(next); } };
  const at = (x: number) => {
    const share = Math.max(0, Math.min(1, (x - THUMB / 2) / (width - THUMB || 1)));
    set(clamp(min + (rtl ? 1 - share : share) * (top - min)));
  };
  const drag = Gesture.Race(
    Gesture.Pan().runOnJS(true).activeOffsetX([-4, 4]).failOffsetY([-14, 14]).onUpdate((e) => at(e.x)),
    Gesture.Tap().runOnJS(true).onEnd((e) => at(e.x)),
  );
  return (
    <View style={{ marginTop: 30, alignItems: 'center' }}>
      <TextInput
        accessibilityLabel={t('slider.type')} testID="slider-value" inputMode="decimal" selectTextOnFocus value={draft ?? formatNumber(value)} onChangeText={(text) => { setDraft(text); const v = parseNumber(text); if (v >= min && v <= top) onChange(v); }}
        onBlur={() => { if (draft !== null) onChange(clamp(parseNumber(draft) || min)); setDraft(null); }} selectionColor={c.accent} maxFontSizeMultiplier={1.1}
        style={{ width: '78%', maxWidth: 240, height: 98, borderRadius: 24, backgroundColor: draft === null ? c.field : c.fieldFocus, color: c.text, textAlign: 'center', fontFamily: fonts.display, fontSize: 72, paddingVertical: 0, outlineStyle: 'none' as 'solid' }}
      />
      <Txt size={18} weight="semibold" color="muted" align="center" style={{ marginTop: 6, marginBottom: 22 }}>{unit}</Txt>
      <View style={{ flexDirection: 'row', alignItems: 'center', gap: 12, width: '100%' }}>
        <RoundBtn sign="minus" onPress={() => set(clamp(value - step))} />
        <GestureDetector gesture={drag}>
          <View
            accessible accessibilityRole="adjustable" accessibilityLabel={label} accessibilityValue={{ min, max: top, now: value, text: `${formatNumber(value)} ${unit}` }} accessibilityActions={[{ name: 'increment' }, { name: 'decrement' }]}
            onAccessibilityAction={(e) => set(clamp(value + (e.nativeEvent.actionName === 'increment' ? step : -step)))} onLayout={(e) => setWidth(e.nativeEvent.layout.width)} style={{ flex: 1, height: 44, justifyContent: 'center' }}
          >
            <View style={{ height: 12, borderRadius: 12, backgroundColor: c.fieldFocus, overflow: 'hidden' }}><View style={{ height: 12, width: `${part * 100}%`, backgroundColor: c.accent }} /></View>
            <View style={{ position: 'absolute', start: part * Math.max(0, width - THUMB), width: THUMB, height: THUMB, borderRadius: THUMB, backgroundColor: c.primary, borderWidth: 5, borderColor: c.bg, boxShadow: `0 2px 8px ${c.shadow}` }} />
          </View>
        </GestureDetector>
        <RoundBtn sign="plus" onPress={() => set(clamp(value + step))} />
      </View>
      <View style={{ flexDirection: 'row', justifyContent: 'space-between', alignSelf: 'stretch', marginHorizontal: 66, marginTop: 2 }}>
        <Txt size={15} color="muted">{formatNumber(min)}</Txt><Txt size={15} color="muted">{formatNumber(top)}</Txt>
      </View>
      {top >= 60 && step === 1 && min <= 6 ? (
        <View style={{ flexDirection: 'row', gap: 8, marginTop: 18, alignSelf: 'stretch' }}>{[6, 12, 24, 36].map((v) => <Chip key={v} tight title={String(v)} onPress={() => set(v)} style={{ flex: 1, minHeight: 44, paddingHorizontal: 4 }} />)}</View>
      ) : null}
    </View>
  );
}
