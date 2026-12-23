import { useEffect } from 'react';
import { View } from 'react-native';
import Animated, { cancelAnimation, Easing, useAnimatedStyle, useSharedValue, withTiming } from 'react-native-reanimated';
import { Tap } from '@/components/ui/Tap';
import { useTheme } from '@/providers/useTheme';

interface StoryBarProps {
  on: boolean;
  running: boolean;
  duration: number;
  onEnd(): void;
  onPress(): void;
  label: string;
}

/** One segment of the story; it fills while its slide is on. */
export function StoryBar({ on, running, duration, onEnd, onPress, label }: StoryBarProps) {
  const { c } = useTheme();
  const fill = useSharedValue(0);
  useEffect(() => {
    if (!on) { cancelAnimation(fill); fill.value = 0; return; }
    if (!running) { cancelAnimation(fill); return; }
    const left = duration * (1 - fill.value);
    fill.value = withTiming(1, { duration: left, easing: Easing.linear });
    const timer = setTimeout(onEnd, left);
    return () => clearTimeout(timer);
  }, [duration, fill, on, onEnd, running]);
  const style = useAnimatedStyle(() => ({ width: `${fill.value * 100}%` }));
  return (
    <Tap onPress={onPress} ripple={false} label={label} state={{ selected: on }} style={{ height: 44, minWidth: 24, paddingHorizontal: 5, justifyContent: 'center' }}>
      <View style={{ width: on ? 44 : 14, height: 6, borderRadius: 9, backgroundColor: c.dot, overflow: 'hidden' }}><Animated.View style={[{ height: 6, borderRadius: 9, backgroundColor: c.text }, style]} /></View>
    </Tap>
  );
}
