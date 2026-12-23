import { useEffect } from 'react';
import { StyleSheet } from 'react-native';
import Animated, { useAnimatedStyle, useReducedMotion, useSharedValue, withTiming } from 'react-native-reanimated';
import { ease } from '@/lib/motion/easing';
import { Ltr } from './Ltr';

interface FillProps {
  on: boolean;
  color: string;
  x: number;
  y: number;
  width: number;
  height: number;
}

/** Colour that spreads over a chosen box from the point that was touched. */
export function Fill({ on, color, x, y, width, height }: FillProps) {
  const still = useReducedMotion();
  const grow = useSharedValue(on ? 1 : 0);
  useEffect(() => {
    grow.value = still ? (on ? 1 : 0) : withTiming(on ? 1 : 0, { duration: 420, easing: ease });
  }, [grow, on, still]);
  const radius = Math.hypot(width, height) || 600;
  const style = useAnimatedStyle(() => ({ transform: [{ scale: Math.max(grow.value, 0.001) }], opacity: grow.value === 0 ? 0 : 1 }));
  return (
    <Ltr pointerEvents="none" style={StyleSheet.absoluteFill}>
      <Animated.View style={[{ position: 'absolute', start: x - radius, top: y - radius, width: radius * 2, height: radius * 2, borderRadius: radius, backgroundColor: color }, style]} />
    </Ltr>
  );
}
