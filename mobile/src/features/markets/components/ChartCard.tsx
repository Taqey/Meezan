import type { ChartRange } from '@meezan/core/contracts/market/ChartRange';
import { useState } from 'react';
import type { ReactNode } from 'react';
import { View } from 'react-native';
import { PriceChart } from '@/components/charts/PriceChart';
import { RangePicker } from '@/components/charts/RangePicker';
import { Bone } from '@/components/ui/Bone';
import { Card } from '@/components/ui/Card';
import { Trouble } from '@/components/ui/Trouble';
import { useChart } from '../hooks/useMarket';

/** Longest useful range first: a year, then whatever the history allows. */
const FIRST: readonly ChartRange[] = ['year', 'thisYear', 'sixMonths', 'month', 'week', 'day'];
/** A fund opens on this year, the number above its chart. */
const remembered: Record<'stocks' | 'funds', ChartRange> = { stocks: 'year', funds: 'thisYear' };

/** The price over a range. "Day" is drawn by the page because there is no intraday data. */
export function ChartCard({ kind, code, ranges, day }: { kind: 'stocks' | 'funds'; code: string; ranges: readonly ChartRange[]; day: ReactNode }) {
  const [range, setRange] = useState<ChartRange>(() => (ranges.includes(remembered[kind]) ? remembered[kind] : (FIRST.find((r) => ranges.includes(r)) ?? 'day')));
  const chart = useChart(kind, code, range, range !== 'day');
  const change = (next: ChartRange) => { remembered[kind] = next; setRange(next); };
  return (
    <Card style={{ paddingHorizontal: 14, paddingVertical: 14 }}>
      <View style={{ minHeight: 110 }}>{range === 'day' ? day : chart.data ? <PriceChart chart={chart.data} /> : chart.isError ? <Trouble error={chart.error} retry={() => void chart.refetch()} /> : <Bone height={222} />}</View>
      <RangePicker value={range} available={ranges} onChange={change} />
    </Card>
  );
}
