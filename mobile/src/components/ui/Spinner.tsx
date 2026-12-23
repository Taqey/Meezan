import { useEffect } from 'react';
import Animated, { Easing, useAnimatedStyle, useSharedValue, withRepeat, withTiming } from 'react-native-reanimated';
import type { Palette } from '@/lib/theme/palette';
import { useTheme } from '@/providers/useTheme';

export function Spinner({ color = 'onPrimary', size = 26 }: { color?: keyof Palette; size?: number }) {
  const { c } = useTheme();
  const turn = useSharedValue(0);
  useEffect(() => { turn.value = withRepeat(withTiming(360, { duration: 700, easing: Easing.linear }), -1); }, [turn]);
  const style = useAnimatedStyle(() => ({ transform: [{ rotate: `${turn.value}deg` }] }));
  return <Animated.View style={[{ width: size, height: size, borderRadius: size, borderWidth: 3, borderColor: c[color], borderTopColor: 'transparent' }, style]} />;
}
