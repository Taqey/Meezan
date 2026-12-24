import { useCallback, useRef, useState } from 'react';
import type { ReactNode } from 'react';
import { Pressable, StyleSheet } from 'react-native';
import type { AccessibilityRole, AccessibilityState, GestureResponderEvent, LayoutChangeEvent, StyleProp, ViewStyle } from 'react-native';
import Animated, { useAnimatedStyle, useReducedMotion, useSharedValue, withTiming } from 'react-native-reanimated';
import { buzz } from '@/lib/haptics/buzz';
import { ease } from '@/lib/motion/easing';
import { useTheme } from '@/providers/useTheme';
import type { Palette } from '@/lib/theme/palette';
import { Ripple } from './Ripple';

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
  // Kept outside the state: measuring must not draw every button on the page a second time.
  const size = useRef(0);
  const [touch, setTouch] = useState<{ x: number; y: number; size: number; run: number } | null>(null);

  const down = useCallback((event: GestureResponderEvent) => {
    if (still) return;
    pressed.set(withTiming(scale, { duration: 90, easing: ease }));
    if (!ripple) return;
    const { locationX: x = 0, locationY: y = 0 } = event.nativeEvent;
    setTouch((old) => ({ x, y, size: size.current, run: (old?.run ?? 0) + 1 }));
  }, [pressed, ripple, scale, still]);
  const up = useCallback(() => { pressed.set(withTiming(1, { duration: 160, easing: ease })); }, [pressed]);
  const measure = useCallback((event: LayoutChangeEvent) => { size.current = Math.max(event.nativeEvent.layout.width, event.nativeEvent.layout.height) * 2.2; }, []);

  const press = useAnimatedStyle(() => ({ transform: [{ scale: pressed.value }] }));

  return (
    <AnimatedPressable
      accessibilityRole={role} accessibilityLabel={label} accessibilityHint={hint} accessibilityState={{ disabled, ...state }}
      disabled={disabled} hitSlop={hitSlop} testID={testID} onLayout={ripple ? measure : undefined}
      onPress={onPress ? () => { buzz(); onPress(); } : undefined} onPressIn={down} onPressOut={up} style={[ripple ? styles.clip : null, style, press]}
    >
      {ripple && touch ? <Ripple key={touch.run} x={touch.x} y={touch.y} size={touch.size} color={c[ripple]} /> : null}
      {children}
    </AnimatedPressable>
  );
}

const styles = StyleSheet.create({ clip: { overflow: 'hidden' } });
