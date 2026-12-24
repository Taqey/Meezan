import { useEffect } from 'react';
import type { ReactNode } from 'react';
import type { StyleProp, ViewStyle } from 'react-native';
import Animated, { useAnimatedStyle, useReducedMotion, useSharedValue, withDelay, withTiming } from 'react-native-reanimated';
import { ease } from '@/lib/motion/easing';
import { useLocale } from '@/providers/useLocale';

interface EnterProps {
  children: ReactNode;
  /** Place in the group: each one starts a little after the one before. */
  at?: number;
  from?: 'side' | 'below' | 'above';
  distance?: number;
  /** -1 when the screen came back. */
  way?: 1 | -1;
  style?: StyleProp<ViewStyle>;
}

/** Content slides into place once, when it first appears. All of it is there within a third of a second: motion must never feel like waiting. */
export function Enter({ children, at = 0, from = 'side', distance = 22, way = 1, style }: EnterProps) {
  const { rtl } = useLocale();
  const still = useReducedMotion();
  const move = useSharedValue(still ? 1 : 0);
  useEffect(() => { move.set(withDelay(Math.min(at, 5) * 18, withTiming(1, { duration: 230, easing: ease }))); }, [at, move]);
  const offset = distance * way * (from === 'above' ? -1 : from === 'below' ? 1 : rtl ? -1 : 1);
  const side = from === 'side';
  const animated = useAnimatedStyle(() => {
    const rest = offset * (1 - move.value);
    return { opacity: move.value, transform: side ? [{ translateX: rest }] : [{ translateY: rest }] };
  });
  return <Animated.View style={[style, animated]}>{children}</Animated.View>;
}
