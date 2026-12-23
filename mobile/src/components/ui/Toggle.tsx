import { useEffect } from 'react';
import { View } from 'react-native';
import Animated, { useAnimatedStyle, useSharedValue, withTiming } from 'react-native-reanimated';
import { ease } from '@/lib/motion/easing';
import { useLocale } from '@/providers/useLocale';
import { useTheme } from '@/providers/useTheme';
import { Row } from './Row';

/** A row that turns something on or off. */
export function Toggle({ title, note, on, onChange, testID }: { title: string; note?: string; on: boolean; onChange(on: boolean): void; testID?: string }) {
  const { c } = useTheme();
  const { rtl } = useLocale();
  const slide = useSharedValue(on ? 1 : 0);
  useEffect(() => { slide.value = withTiming(on ? 1 : 0, { duration: 280, easing: ease }); }, [on, slide]);
  const knob = useAnimatedStyle(() => ({ transform: [{ translateX: slide.value * 22 * (rtl ? -1 : 1) }] }));
  return (
    <Row
      title={title} note={note} role="switch" state={{ checked: on }} chevron={false} onPress={() => onChange(!on)} testID={testID}
      end={<View style={{ width: 54, height: 32, borderRadius: 32, padding: 4, backgroundColor: on ? c.toggleOn : c.toggleOff }}><Animated.View style={[{ width: 24, height: 24, borderRadius: 24, backgroundColor: c.knob }, knob]} /></View>}
    />
  );
}
