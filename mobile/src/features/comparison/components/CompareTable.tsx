import { Fragment } from 'react';
import { View } from 'react-native';
import { Card } from '@/components/ui/Card';
import { ListBones } from '@/components/ui/ListBones';
import { Trouble } from '@/components/ui/Trouble';
import { Txt } from '@/components/ui/Txt';
import { useTheme } from '@/providers/useTheme';
import type { CompareRow } from '../hooks/useCompared';

interface CompareTableProps {
  names: readonly [string, string];
  /** Null while either side loads. */
  rows: readonly CompareRow[] | null;
  failed: unknown;
  retry(): void;
}

/** The name of each figure above its two values, both in the same colour: the reader decides. */
export function CompareTable({ names, rows, failed, retry }: CompareTableProps) {
  const { c } = useTheme();
  if (failed) return <Trouble error={failed} retry={retry} />;
  if (!rows) return <View style={{ marginTop: 12 }}><ListBones rows={6} rowHeight={62} /></View>;
  return (
    <Card style={{ paddingVertical: 4 }}>
      {rows.map((row, i) => (
        <View key={row.title} accessible accessibilityLabel={`${row.title}. ${names[0]}: ${row.values[0]}. ${names[1]}: ${row.values[1]}`} style={{ paddingVertical: 10, borderTopWidth: i ? 1 : 0, borderTopColor: c.separator }}>
          <Txt size={14.5} color="muted" align="center">{row.title}</Txt>
          <View style={{ flexDirection: 'row', marginTop: 2 }}>
            {row.values.map((value, side) => <Fragment key={side}>{side ? <View style={{ width: 1, backgroundColor: c.separator, marginHorizontal: 8 }} /> : null}<Txt size={17} weight="semibold" align="center" line={1.4} style={{ flex: 1, minWidth: 0 }}>{value}</Txt></Fragment>)}
          </View>
        </View>
      ))}
    </Card>
  );
}
