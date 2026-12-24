import { useEffect, useState } from 'react';
import type { ReactNode } from 'react';
import Animated, { interpolate, useAnimatedStyle, useReducedMotion, useSharedValue, withDelay, withTiming } from 'react-native-reanimated';
import { scheduleOnRN } from 'react-native-worklets';
import { ease } from '@/lib/motion/easing';
import { useLocale } from '@/providers/useLocale';

/** Long enough to see the check. */
const STAY = 1000;

interface LeavingRowProps {
  done: boolean;
  /** After it has gone. */
  onGone(): void;
  children: ReactNode;
}

/** A thing to do: once it is done it shows its check for a second, slides to the side, and the rows under it close the gap. */
export function LeavingRow({ done, onGone, children }: LeavingRowProps) {
  const { rtl } = useLocale();
  const still = useReducedMotion();
  const [height, setHeight] = useState(0);
  const out = useSharedValue(0);
  useEffect(() => {
    if (!done) { out.set(0); return; }
    out.set(withDelay(STAY, withTiming(1, { duration: still ? 0 : 420, easing: ease }, (finished) => { if (finished) scheduleOnRN(onGone); })));
  }, [done, onGone, out, still]);
  const style = useAnimatedStyle(() => ({
    height: height && out.value > 0 ? height * (1 - interpolate(out.value, [0.45, 1], [0, 1], 'clamp')) : undefined,
    opacity: interpolate(out.value, [0, 0.6], [1, 0], 'clamp'),
    transform: [{ translateX: interpolate(out.value, [0, 0.6], [0, rtl ? -360 : 360], 'clamp') }],
  }));
  return <Animated.View onLayout={(e) => { if (!done) setHeight(e.nativeEvent.layout.height); }} style={[{ overflow: 'hidden' }, style]}>{children}</Animated.View>;
}
