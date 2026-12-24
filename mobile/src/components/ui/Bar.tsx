import { useEffect } from 'react';
import { View } from 'react-native';
import Animated, { useAnimatedStyle, useReducedMotion, useSharedValue, withDelay, withTiming } from 'react-native-reanimated';
import { ease } from '@/lib/motion/easing';
import { LEAN } from '@/lib/theme/LEAN';
import type { Palette } from '@/lib/theme/palette';
import { useTheme } from '@/providers/useTheme';

/** A progress bar that fills when it appears. Its front leans like the logo. */
export function Bar({ percent, height = 12, color = 'accent', track = 'track', at = 0 }: { percent: number; height?: number; color?: keyof Palette; track?: keyof Palette; at?: number }) {
  const { c } = useTheme();
  const still = useReducedMotion();
  const target = Math.max(0, Math.min(100, percent));
  const width = useSharedValue(still ? target : 0);
  useEffect(() => { width.set(withDelay(240 + at * 90, withTiming(target, { duration: 660, easing: ease }))); }, [at, target, width]);
  const style = useAnimatedStyle(() => ({ width: `${width.value}%` }));
  return <View style={{ height, borderRadius: height, backgroundColor: c[track], overflow: 'hidden' }}><View style={{ marginHorizontal: -height / 2 }}><Animated.View style={[{ height, borderRadius: 3, transform: [{ skewX: LEAN }], backgroundColor: c[color] }, style]} /></View></View>;
}
