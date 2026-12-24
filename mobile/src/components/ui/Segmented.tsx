import { useEffect, useState } from 'react';
import { View } from 'react-native';
import type { StyleProp, ViewStyle } from 'react-native';
import Animated, { useAnimatedStyle, useSharedValue, withTiming } from 'react-native-reanimated';
import { ease } from '@/lib/motion/easing';
import { LEAN } from '@/lib/theme/LEAN';
import { useLocale } from '@/providers/useLocale';
import { useTheme } from '@/providers/useTheme';
import { Tap } from './Tap';
import { Txt } from './Txt';

interface SegmentedProps<T extends string> {
  options: readonly { key: T; title: string }[];
  value: T;
  onChange(key: T): void;
  label: string;
  /** Green when recording an expense. */
  green?: boolean;
  style?: StyleProp<ViewStyle>;
}

/** Two or three choices; the thumb slides to the chosen one. */
export function Segmented<T extends string>({ options, value, onChange, label, green, style }: SegmentedProps<T>) {
  const { c, dark } = useTheme();
  const { rtl } = useLocale();
  const [width, setWidth] = useState(0);
  const part = Math.max(0, (width - 8) / options.length);
  const at = Math.max(0, options.findIndex((o) => o.key === value));
  const slide = useSharedValue(at);
  useEffect(() => { slide.set(withTiming(at, { duration: 340, easing: ease })); }, [at, slide]);
  const thumb = useAnimatedStyle(() => ({ transform: [{ translateX: slide.value * part * (rtl ? -1 : 1) }, { skewX: LEAN }] }));
  return (
    <View accessibilityRole="radiogroup" accessibilityLabel={label} onLayout={(e) => setWidth(e.nativeEvent.layout.width)} style={[{ flexDirection: 'row', backgroundColor: c.segment, borderRadius: 18, padding: 4 }, style]}>
      {part > 0 ? <Animated.View style={[{ position: 'absolute', top: 4, bottom: 4, start: 8, width: part - 8, borderRadius: 12, backgroundColor: green ? c.accent : c.thumb, boxShadow: dark ? undefined : `0 1px 4px ${c.shadow.slice(0, 7)}1F` }, thumb]} /> : null}
      {options.map((o) => (
        <Tap key={o.key} onPress={() => onChange(o.key)} ripple={false} role="radio" state={{ checked: o.key === value, selected: o.key === value }} label={o.title} testID={`segment-${o.key}`} style={{ flex: 1, minHeight: 44, alignItems: 'center', justifyContent: 'center', paddingHorizontal: 4 }}>
          <Txt size={15.5} weight="semibold" align="center" color={green && o.key === value ? 'onAccent' : 'text'}>{o.title}</Txt>
        </Tap>
      ))}
    </View>
  );
}
