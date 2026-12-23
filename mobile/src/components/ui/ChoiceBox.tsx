import { useState } from 'react';
import type { ReactNode } from 'react';
import { Pressable, StyleSheet, View } from 'react-native';
import type { StyleProp, ViewStyle } from 'react-native';
import Animated, { useAnimatedStyle, useSharedValue, withTiming } from 'react-native-reanimated';
import { buzz } from '@/lib/haptics/buzz';
import { ease } from '@/lib/motion/easing';
import type { Palette } from '@/lib/theme/palette';
import { useTheme } from '@/providers/useTheme';
import { Fill } from './Fill';

const AnimatedPressable = Animated.createAnimatedComponent(Pressable);

interface ChoiceBoxProps {
  on: boolean;
  onPress(): void;
  children: ReactNode;
  label?: string;
  style?: StyleProp<ViewStyle>;
  surface?: keyof Palette;
  fill?: keyof Palette;
  /** Several boxes of the group can be on together. */
  many?: boolean;
  disabled?: boolean;
  testID?: string;
}

/** The shared body of chips and choice boxes. */
export function ChoiceBox({ on, onPress, children, label, style, surface = 'field', fill = 'primary', many, disabled, testID }: ChoiceBoxProps) {
  const { c } = useTheme();
  const [spot, setSpot] = useState<{ x: number; y: number } | null>(null);
  const [box, setBox] = useState({ w: 0, h: 0 });
  const pressed = useSharedValue(1);
  const press = useAnimatedStyle(() => ({ transform: [{ scale: pressed.value }] }));
  return (
    <AnimatedPressable
      accessibilityRole={many ? 'checkbox' : 'radio'} accessibilityLabel={label} accessibilityState={{ checked: on, selected: on, disabled }} disabled={disabled} testID={testID}
      onLayout={({ nativeEvent: { layout } }) => setBox((old) => (old.w === layout.width && old.h === layout.height ? old : { w: layout.width, h: layout.height }))}
      onPressIn={({ nativeEvent }) => { setSpot({ x: nativeEvent.locationX ?? 0, y: nativeEvent.locationY ?? 0 }); pressed.value = withTiming(0.95, { duration: 160, easing: ease }); }}
      onPressOut={() => { pressed.value = withTiming(1, { duration: 220, easing: ease }); }}
      onPress={() => { buzz(); onPress(); }}
      style={[styles.box, { backgroundColor: c[surface], opacity: disabled ? 0.45 : 1 }, style, press]}
    >
      <Fill on={on} color={c[fill]} x={spot?.x ?? box.w / 2} y={spot?.y ?? box.h / 2} width={box.w} height={box.h} />
      <View pointerEvents="none">{children}</View>
    </AnimatedPressable>
  );
}

const styles = StyleSheet.create({ box: { overflow: 'hidden', borderRadius: 20, justifyContent: 'center', paddingHorizontal: 18 } });
