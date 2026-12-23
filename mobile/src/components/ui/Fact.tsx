import type { ReactNode } from 'react';
import { View } from 'react-native';
import type { Palette } from '@/lib/theme/palette';
import { useTheme } from '@/providers/useTheme';
import { Txt } from './Txt';

interface FactProps {
  title: string;
  note?: string;
  value: ReactNode;
  color?: keyof Palette;
  first?: boolean;
  strong?: boolean;
}

/** A label and its value inside a card or a summary. */
export function Fact({ title, note, value, color = 'text', first, strong }: FactProps) {
  const { c } = useTheme();
  return (
    <View accessible style={{ flexDirection: 'row', alignItems: 'center', justifyContent: 'space-between', gap: 14, minHeight: 48, paddingVertical: 6, borderTopWidth: first ? 0 : strong ? 2 : 1, borderTopColor: strong ? c.text : c.separator }}>
      <View style={{ flex: 1, minWidth: 0 }}>
        <Txt size={strong ? 17 : 16.5} weight="semibold">{title}</Txt>
        {note ? <Txt size={14.5} color="muted" line={1.45}>{note}</Txt> : null}
      </View>
      {typeof value === 'string' ? <Txt size={strong ? 24 : 17} weight={strong ? 'display' : 'semibold'} color={color} align="end" style={{ maxWidth: '62%' }}>{value}</Txt> : value}
    </View>
  );
}
