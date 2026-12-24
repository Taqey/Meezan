import { memo } from 'react';
import Animated, { interpolate, useAnimatedStyle } from 'react-native-reanimated';
import type { SharedValue } from 'react-native-reanimated';
import { fonts } from '@/lib/theme/fonts';
import { useTheme } from '@/providers/useTheme';

interface WheelRowProps {
  at: number;
  row: number;
  text: string;
  size: number;
  offset: SharedValue<number>;
}

/** One number of the wheel: full size in the middle, smaller and paler the further it is. */
export const WheelRow = memo(function WheelRow({ at, row, text, size, offset }: WheelRowProps) {
  const { c } = useTheme();
  const look = useAnimatedStyle(() => {
    const far = Math.abs(offset.value / row - at);
    return { opacity: interpolate(far, [0, 1, 2, 3], [1, 0.55, 0.28, 0], 'clamp'), transform: [{ scale: interpolate(far, [0, 1, 2], [1, 0.62, 0.46], 'clamp') }] };
  });
  return (
    <Animated.View style={[{ position: 'absolute', top: at * row, start: 0, end: 0, height: row, alignItems: 'center', justifyContent: 'center' }, look]}>
      <Animated.Text allowFontScaling={false} style={{ fontFamily: fonts.display, fontSize: size, lineHeight: size * 1.25, color: c.text, fontVariant: ['tabular-nums'] }}>{text}</Animated.Text>
    </Animated.View>
  );
});
