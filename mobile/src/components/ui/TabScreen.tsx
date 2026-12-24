import { Children, useEffect } from 'react';
import type { ReactNode } from 'react';
import { ScrollView, View } from 'react-native';
import { useIsFocused } from 'expo-router';
import Animated, { useAnimatedStyle, useReducedMotion, useSharedValue, withTiming } from 'react-native-reanimated';
import { useSafeAreaInsets } from 'react-native-safe-area-context';
import { ease } from '@/lib/motion/easing';
import { useLocale } from '@/providers/useLocale';
import { useTheme } from '@/providers/useTheme';
import { Txt } from './Txt';

let lastTab = 0;

interface TabScreenProps {
  /** Place in the dock: content comes from the side of the new section. */
  tab: number;
  title?: string;
  end?: ReactNode;
  /** Replaces the title row and paints under the status bar. */
  top?: ReactNode;
  children: ReactNode;
}

/** A section of the dock. */
export function TabScreen({ tab, title, end, top, children }: TabScreenProps) {
  const { c } = useTheme();
  const { rtl } = useLocale();
  const edge = useSafeAreaInsets();
  const focused = useIsFocused();
  const still = useReducedMotion();
  const move = useSharedValue(1);
  const from = useSharedValue(0);
  useEffect(() => {
    if (!focused || lastTab === tab) return;
    from.set(28 * (tab > lastTab ? 1 : -1) * (rtl ? -1 : 1));
    lastTab = tab;
    if (still) return;
    move.set(0);
    move.set(withTiming(1, { duration: 200, easing: ease }));
  }, [focused, from, move, rtl, still, tab]);
  const style = useAnimatedStyle(() => ({ opacity: move.value, transform: [{ translateX: from.value * (1 - move.value) }] }));
  return (
    <View style={{ flex: 1, backgroundColor: c.bg, paddingTop: top ? 0 : edge.top }}>
      <ScrollView showsVerticalScrollIndicator={false} keyboardShouldPersistTaps="handled" contentContainerStyle={{ flexGrow: 1, paddingBottom: 24 }}>
        <Animated.View style={[{ flexGrow: 1 }, style]}>
          {top}
          <View style={{ flexGrow: 1, paddingHorizontal: 24 }}>
            {title ? <View style={{ flexDirection: 'row', flexWrap: 'wrap', columnGap: 12, alignItems: 'center', justifyContent: 'space-between', minHeight: 52, marginBottom: 10 }}><Txt accessibilityRole="header" size={26} weight="display" maxFontSizeMultiplier={1.15}>{title}</Txt>{end}</View> : null}
            {Children.toArray(children)}
          </View>
        </Animated.View>
      </ScrollView>
    </View>
  );
}
