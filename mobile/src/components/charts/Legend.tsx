import { View } from 'react-native';
import { Icon } from '../ui/icons/Icon';
import { Tap } from '../ui/Tap';
import { Txt } from '../ui/Txt';
import { useTheme } from '@/providers/useTheme';

export interface LegendItem {
  key: string;
  name: string;
  color: string;
  percent: string;
  value?: string;
  onPress?: () => void;
}

/** The exact numbers beside a donut. */
export function Legend({ items }: { items: readonly LegendItem[] }) {
  const { c } = useTheme();
  const tappable = items.some((x) => x.onPress);
  return (
    <View>
      {items.map((x, i) => {
        const row = (
          <View style={{ flexDirection: 'row', alignItems: 'center', gap: 10, minHeight: 50 }}>
            <View style={{ width: 14, height: 14, borderRadius: 5, backgroundColor: x.color }} />
            <Txt weight="semibold" style={{ flex: 1 }}>{x.name}</Txt>
            <Txt size={14.5} color="muted">{x.percent}</Txt>
            {x.value === undefined ? null : <Txt weight="semibold" align="end" style={{ minWidth: 62 }}>{x.value}</Txt>}
            {x.onPress ? <Icon name="chevron" size={18} color="muted" flip /> : tappable ? <View style={{ width: 18 }} /> : null}
          </View>
        );
        return (
          <View key={x.key} accessible={!x.onPress} accessibilityLabel={`${x.name}، ${x.percent}، ${x.value ?? ''}`} style={{ borderTopWidth: i ? 1 : 0, borderTopColor: c.separator }}>
            {x.onPress ? <Tap onPress={x.onPress} scale={0.99} testID={`legend-${x.key}`} label={`${x.name}، ${x.percent}، ${x.value ?? ''}`}>{row}</Tap> : row}
          </View>
        );
      })}
    </View>
  );
}
