import { useCallback, useState } from 'react';
import type { ReactNode } from 'react';
import { Pressable, StyleSheet, View } from 'react-native';
import type { AccessibilityRole, AccessibilityState, GestureResponderEvent, LayoutChangeEvent, StyleProp, ViewStyle } from 'react-native';
import Animated, { useAnimatedStyle, useReducedMotion, useSharedValue, withTiming } from 'react-native-reanimated';
import { buzz } from '@/lib/haptics/buzz';
import { ease } from '@/lib/motion/easing';
import { useTheme } from '@/providers/useTheme';
import type { Palette } from '@/lib/theme/palette';
import { Ltr } from './Ltr';

const AnimatedPressable = Animated.createAnimatedComponent(Pressable);

export interface TapProps {
  children?: ReactNode;
  onPress?: () => void;
  style?: StyleProp<ViewStyle>;
  scale?: number;
  ripple?: keyof Palette | false;
  disabled?: boolean;
  label?: string;
  hint?: string;
  role?: AccessibilityRole;
  state?: AccessibilityState;
  testID?: string;
  hitSlop?: number;
}

/** Anything that can be tapped: it gives way under the finger and a ripple starts where it was touched. */
export function Tap({ children, onPress, style, scale = 0.97, ripple = 'text', disabled, label, hint, role = 'button', state, testID, hitSlop }: TapProps) {
  const { c } = useTheme();
  const still = useReducedMotion();
  const pressed = useSharedValue(1);
  const wave = useSharedValue(1);
  const [spot, setSpot] = useState({ x: 0, y: 0 });
  const [box, setBox] = useState({ w: 0, h: 0 });
  const size = Math.max(box.w, box.h) * 2.2;

  const down = useCallback((event: GestureResponderEvent) => {
    if (still) return;
    pressed.value = withTiming(scale, { duration: 160, easing: ease });
    if (!ripple) return;
    setSpot({ x: event.nativeEvent.locationX ?? 0, y: event.nativeEvent.locationY ?? 0 });
    wave.value = 0;
    wave.value = withTiming(1, { duration: 560 });
  }, [pressed, ripple, scale, still, wave]);
  const up = useCallback(() => { pressed.value = withTiming(1, { duration: 220, easing: ease }); }, [pressed]);
  const measure = useCallback((event: LayoutChangeEvent) => {
    const { width, height } = event.nativeEvent.layout;
    setBox((old) => (old.w === width && old.h === height ? old : { w: width, h: height }));
  }, []);

  const press = useAnimatedStyle(() => ({ transform: [{ scale: pressed.value }] }));
  const ring = useAnimatedStyle(() => ({ opacity: 0.22 * (1 - wave.value), transform: [{ scale: wave.value }] }));

  return (
    <AnimatedPressable
      accessibilityRole={role} accessibilityLabel={label} accessibilityHint={hint} accessibilityState={{ disabled, ...state }}
      disabled={disabled} hitSlop={hitSlop} testID={testID} onLayout={ripple ? measure : undefined}
      onPress={onPress ? () => { buzz(); onPress(); } : undefined} onPressIn={down} onPressOut={up} style={[ripple ? styles.clip : null, style, press]}
    >
      {ripple && box.w > 0 ? (
        <Ltr pointerEvents="none" style={StyleSheet.absoluteFill}>
          <Animated.View style={[{ position: 'absolute', start: spot.x - size / 2, top: spot.y - size / 2, width: size, height: size, borderRadius: size, backgroundColor: c[ripple] }, ring]} />
        </Ltr>
      ) : null}
      {children ?? <View />}
    </AnimatedPressable>
  );
}

const styles = StyleSheet.create({ clip: { overflow: 'hidden' } });
