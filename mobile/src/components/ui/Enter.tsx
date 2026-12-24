import type { ReactNode } from 'react';
import type { StyleProp, ViewStyle } from 'react-native';
import Animated, { cubicBezier, useReducedMotion } from 'react-native-reanimated';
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

const land = cubicBezier(0.22, 1, 0.36, 1);

/**
 * Content slides into place once, when it first appears. All of it is there within a third of a second: motion must never feel like waiting.
 * The phone plays it by itself, so a page of many parts opens without setting up anything for each one.
 */
export function Enter({ children, at = 0, from = 'side', distance = 22, way = 1, style }: EnterProps) {
  const { rtl } = useLocale();
  const still = useReducedMotion();
  const offset = distance * way * (from === 'above' ? -1 : from === 'below' ? 1 : rtl ? -1 : 1);
  const start = from === 'side' ? { translateX: offset } : { translateY: offset };
  return (
    <Animated.View style={[style, still ? null : { animationName: { from: { opacity: 0, transform: [start] } }, animationDuration: 230, animationDelay: Math.min(at, 5) * 18, animationFillMode: 'backwards', animationTimingFunction: land }]}>
      {children}
    </Animated.View>
  );
}
