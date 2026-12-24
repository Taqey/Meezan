import { useEffect } from 'react';
import { View } from 'react-native';
import Animated, { useAnimatedStyle, useSharedValue, withDelay, withSequence, withTiming } from 'react-native-reanimated';
import { ease } from '@/lib/motion/easing';
import { LEAN, UPRIGHT } from '@/lib/theme/LEAN';
import { useLocale } from '@/providers/useLocale';
import { useTheme } from '@/providers/useTheme';
import { Ltr } from './Ltr';
import { useShort } from './useShort';

const PIN = 4;

/** Four boxes that fill with dots, turn green when right and shake when wrong. */
export function PinDots({ count, good, shakes }: { count: number; good: boolean; shakes: number }) {
  const { t } = useLocale();
  const short = useShort();
  const shift = useSharedValue(0);
  useEffect(() => { if (shakes) shift.set(withSequence(...[9, -8, 5, -3, 0].map((x) => withTiming(x, { duration: 76 })))); }, [shakes, shift]);
  const row = useAnimatedStyle(() => ({ transform: [{ translateX: shift.value }] }));
  return (
    <View accessible accessibilityRole="progressbar" accessibilityLiveRegion="polite" accessibilityLabel={t('pin.progress', { n: count, of: PIN })} style={{ marginTop: short ? 14 : 32, alignItems: 'center' }}>
      <Animated.View style={row}><Ltr style={{ flexDirection: 'row', gap: 11 }}>{Array.from({ length: PIN }, (_, i) => <Dot key={i} at={i} on={i < count} good={good} height={short ? 56 : 66} />)}</Ltr></Animated.View>
    </View>
  );
}

function Dot({ at, on, good, height }: { at: number; on: boolean; good: boolean; height: number }) {
  const { c } = useTheme();
  const grow = useSharedValue(0);
  const hop = useSharedValue(0);
  useEffect(() => { grow.set(withTiming(on ? 1 : 0, { duration: 240, easing: ease })); }, [grow, on]);
  useEffect(() => { if (good) hop.set(withDelay(at * 60, withSequence(withTiming(-10, { duration: 170 }), withTiming(0, { duration: 170 })))); }, [at, good, hop]);
  const box = useAnimatedStyle(() => ({ transform: [{ translateY: hop.value }, { skewX: LEAN }] }));
  const dot = useAnimatedStyle(() => ({ transform: [{ skewX: UPRIGHT }, { scale: grow.value }] }));
  return (
    <Animated.View style={[{ width: 56, height, borderRadius: 14, alignItems: 'center', justifyContent: 'center', backgroundColor: good ? c.accent : c.field }, box]}>
      <Animated.View style={[{ width: 16, height: 16, borderRadius: 16, backgroundColor: good ? c.onAccent : c.text }, dot]} />
    </Animated.View>
  );
}
