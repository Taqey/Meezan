import { View } from 'react-native';
import { useTheme } from '@/providers/useTheme';
import { Txt } from './Txt';

/** A line inside the dark box. */
export function PanelFact({ title, value }: { title: string; value: string }) {
  const { c } = useTheme();
  return (
    <View accessible style={{ flexDirection: 'row', justifyContent: 'space-between', alignItems: 'center', gap: 10, minHeight: 40, borderTopWidth: 1, borderTopColor: c.panelLine }}>
      <Txt color="onPanel" style={{ flex: 1 }}>{title}</Txt><Txt weight="semibold" color="onPanel" align="end">{value}</Txt>
    </View>
  );
}
