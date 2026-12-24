import type { FundRowDto } from '@meezan/core/contracts/market/FundRowDto';
import { router } from 'expo-router';
import { memo } from 'react';
import { View } from 'react-native';
import { Change } from '@/components/ui/Change';
import { Logo } from '@/components/ui/Logo';
import { Tap } from '@/components/ui/Tap';
import { Txt } from '@/components/ui/Txt';
import type { MetricText } from '../hooks/useMetricText';
import { sameRow } from '../hooks/sameRow';
import { ListName } from './ListName';

/** Short name and code. The manager is on the fund page only. */
export const FundRow = memo(function FundRow({ row, metric, note }: { row: FundRowDto; metric: MetricText | null; note: string }) {
  return (
    <Tap onPress={() => router.push(`/markets/funds/${row.code}`)} scale={0.99} testID={`fund-${row.code}`} label={`${row.name}، ${row.code}`} style={{ flexDirection: 'row', alignItems: 'center', gap: 10, minHeight: 72, paddingVertical: 9, paddingHorizontal: 12, paddingEnd: 14 }}>
      <Logo path={row.logo} name={row.name} />
      <View style={{ flex: 1, minWidth: 0 }}><ListName name={row.name} /><Txt size={14.5} color="muted" line={1.45}>{row.code}</Txt></View>
      <View style={{ flexShrink: 0, alignItems: 'flex-end' }}>
        {metric ? <Txt size={16} weight="semibold" align="end">{metric.value}</Txt> : <Change value={row.metric} />}
        <Txt size={13} color="muted" align="end">{metric ? metric.note : note}</Txt>
      </View>
    </Tap>
  );
}, sameRow);
