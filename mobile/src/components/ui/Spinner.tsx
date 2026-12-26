import { useEffect } from 'react';
import { View } from 'react-native';
import Animated, { Easing, useAnimatedStyle, useReducedMotion, useSharedValue, withRepeat, withTiming } from 'react-native-reanimated';
import type { Palette } from '@/lib/theme/palette';
import { useTheme } from '@/providers/useTheme';

/** Sleek brand-emerald indicator with a subtle track ring, respecting reduced motion and light/dark themes. */
export function Spinner({ color = 'accent', size = 26 }: { color?: keyof Palette; size?: number }) {
  const { c } = useTheme();
  const still = useReducedMotion();
  const turn = useSharedValue(0);
  useEffect(() => {
    if (still) return;
    turn.set(withRepeat(withTiming(360, { duration: 760, easing: Easing.linear }), -1));
  }, [still, turn]);
  const style = useAnimatedStyle(() => ({ transform: [{ rotate: `${turn.value}deg` }] }));
  const stroke = Math.max(2.5, Math.round(size * 0.12));
  return (
    <View style={{ width: size, height: size, alignItems: 'center', justifyContent: 'center' }} accessibilityRole="progressbar">
      <View style={{ position: 'absolute', width: size, height: size, borderRadius: size, borderWidth: stroke, borderColor: c[color], opacity: 0.2 }} />
      <Animated.View style={[{ width: size, height: size, borderRadius: size, borderWidth: stroke, borderColor: 'transparent', borderTopColor: c[color], borderEndColor: c[color] }, style]} />
    </View>
  );
}
