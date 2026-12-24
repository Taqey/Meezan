import { useEffect, useState } from 'react';
import { View } from 'react-native';
import Animated, { useAnimatedStyle, useSharedValue, withTiming } from 'react-native-reanimated';
import { useSafeAreaInsets } from 'react-native-safe-area-context';
import { ease } from '@/lib/motion/easing';
import { useLocale } from '@/providers/useLocale';
import { useTheme } from '@/providers/useTheme';
import { Icon } from './icons/Icon';
import type { IconName } from './icons/iconPaths';
import { Ltr } from './Ltr';
import { Tap } from './Tap';
import { Txt } from './Txt';

export interface DockItem {
  key: string;
  title: string;
  icon: IconName;
}

/** The lean of the logo's bars. The word and the icon stay upright. */
const SLANT = '-12deg';

/** Five icons joined to the bottom edge. Only the open section shows its word, and the green slides to it. */
export function Dock({ items, active, onSelect }: { items: readonly DockItem[]; active: number; onSelect(index: number): void }) {
  const { c } = useTheme();
  const { t } = useLocale();
  const edge = useSafeAreaInsets();
  const [places, setPlaces] = useState<Record<string, { x: number; width: number }>>({});
  const x = useSharedValue(-1);
  const width = useSharedValue(0);
  const place = places[items[active]?.key ?? ''];
  useEffect(() => {
    if (!place) return;
    const first = x.value < 0;
    x.set(first ? place.x : withTiming(place.x, { duration: 240, easing: ease }));
    width.set(first ? place.width : withTiming(place.width, { duration: 240, easing: ease }));
  }, [place, width, x]);
  const marker = useAnimatedStyle(() => ({ width: width.value, transform: [{ translateX: x.value }, { skewX: SLANT }] }));
  return (
    <View accessibilityRole="tablist" accessibilityLabel={t('dock.label')} style={{ backgroundColor: c.dock, borderTopWidth: 1, borderTopColor: c.separator, paddingBottom: Math.max(edge.bottom, 14), paddingTop: 8 }}>
      <View style={{ flexDirection: 'row', justifyContent: 'space-around', paddingHorizontal: 10 }}>
        <Ltr pointerEvents="none" style={{ position: 'absolute', top: 0, bottom: 0, start: 0, end: 0 }}><Animated.View style={[{ position: 'absolute', start: 0, top: 0, bottom: 0, borderRadius: 14, backgroundColor: c.accent }, marker]} /></Ltr>
        {items.map((item, i) => {
          const on = i === active;
          return (
            <View key={item.key} onLayout={({ nativeEvent: { layout } }) => setPlaces((old) => (old[item.key]?.x === layout.x && old[item.key]?.width === layout.width ? old : { ...old, [item.key]: { x: layout.x, width: layout.width } }))}>
              <Tap onPress={() => onSelect(i)} ripple={false} scale={0.9} role="tab" state={{ selected: on }} label={item.title} testID={`tab-${item.key}`} style={{ flexDirection: 'row', alignItems: 'center', justifyContent: 'center', minHeight: 50, minWidth: 46, paddingHorizontal: on ? 12 : 0, gap: 6 }}>
                <Icon name={item.icon} size={24} color={on ? 'onAccent' : 'dockText'} />
                {on ? <Txt size={15} weight="semibold" color="onAccent" maxFontSizeMultiplier={1.1}>{item.title}</Txt> : null}
              </Tap>
            </View>
          );
        })}
      </View>
    </View>
  );
}
