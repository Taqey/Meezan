import { useEffect } from 'react';
import { StyleSheet } from 'react-native';
import Animated, { useAnimatedStyle, useSharedValue, withTiming } from 'react-native-reanimated';
import { Ltr } from './Ltr';

/** One wave from the touched point. It exists only after a press, so a page of buttons costs nothing until then. */
export function Ripple({ x, y, size, color }: { x: number; y: number; size: number; color: string }) {
  const wave = useSharedValue(0);
  useEffect(() => { wave.set(withTiming(1, { duration: 480 })); }, [wave]);
  const ring = useAnimatedStyle(() => ({ opacity: 0.22 * (1 - wave.value), transform: [{ scale: wave.value }] }));
  return (
    <Ltr pointerEvents="none" style={StyleSheet.absoluteFill}>
      <Animated.View style={[{ position: 'absolute', start: x - size / 2, top: y - size / 2, width: size, height: size, borderRadius: size, backgroundColor: color }, ring]} />
    </Ltr>
  );
}
