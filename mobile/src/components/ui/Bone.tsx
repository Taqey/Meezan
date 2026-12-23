import { useEffect } from 'react';
import type { DimensionValue, StyleProp, ViewStyle } from 'react-native';
import Animated, { useAnimatedStyle, useReducedMotion, useSharedValue, withRepeat, withTiming } from 'react-native-reanimated';
import { useTheme } from '@/providers/useTheme';

/** A grey shape where content will be. */
export function Bone({ width = '100%', height, radius = 22, style }: { width?: DimensionValue; height: number; radius?: number; style?: StyleProp<ViewStyle> }) {
  const { c } = useTheme();
  const still = useReducedMotion();
  const glow = useSharedValue(1);
  useEffect(() => { if (!still) glow.value = withRepeat(withTiming(0.55, { duration: 800 }), -1, true); }, [glow, still]);
  const pulse = useAnimatedStyle(() => ({ opacity: glow.value }));
  return <Animated.View style={[{ width, height, borderRadius: radius, backgroundColor: c.field }, style, pulse]} />;
}
