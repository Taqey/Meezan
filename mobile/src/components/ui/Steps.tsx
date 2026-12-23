import type { ReactNode } from 'react';
import { View } from 'react-native';
import { useTheme } from '@/providers/useTheme';
import { Txt } from './Txt';

/** A numbered list in green circles. */
export function Steps({ items }: { items: readonly ReactNode[] }) {
  const { c } = useTheme();
  return (
    <View style={{ gap: 12, marginTop: 10 }}>
      {items.map((item, i) => (
        <View key={i} style={{ flexDirection: 'row', gap: 12 }}>
          <View style={{ width: 28, height: 28, borderRadius: 28, backgroundColor: c.accent, alignItems: 'center', justifyContent: 'center' }}><Txt size={15} weight="display" color="onAccent" align="center">{String(i + 1)}</Txt></View>
          <View style={{ flex: 1 }}>{typeof item === 'string' ? <Txt>{item}</Txt> : item}</View>
        </View>
      ))}
    </View>
  );
}
