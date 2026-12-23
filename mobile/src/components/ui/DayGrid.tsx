import { View } from 'react-native';
import { useTheme } from '@/providers/useTheme';
import { Tap } from './Tap';
import { Txt } from './Txt';

/** Days 1 to 31. `isOn` marks one day or a range. */
export function DayGrid({ isOn, onPick, label }: { isOn(day: number): boolean; onPick(day: number): void; label: string }) {
  const { c } = useTheme();
  return (
    <View accessibilityLabel={label} style={{ flexDirection: 'row', flexWrap: 'wrap', marginTop: 14 }}>
      {Array.from({ length: 31 }, (_, i) => i + 1).map((day) => {
        const on = isOn(day);
        return (
          <View key={day} style={{ width: `${100 / 7}%`, padding: 1.5 }}>
            <Tap onPress={() => onPick(day)} label={String(day)} state={{ selected: on }} style={{ minHeight: 46, borderRadius: 14, alignItems: 'center', justifyContent: 'center', backgroundColor: on ? c.primary : 'transparent' }}>
              <Txt weight="semibold" align="center" color={on ? 'onPrimary' : 'text'}>{String(day)}</Txt>
            </Tap>
          </View>
        );
      })}
    </View>
  );
}
