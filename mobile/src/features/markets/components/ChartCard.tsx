import type { ChartRange } from '@meezan/core/contracts/market/ChartRange';
import { useState } from 'react';
import type { ReactNode } from 'react';
import { View } from 'react-native';
import { PriceChart } from '@/components/charts/PriceChart';
import { RangePicker } from '@/components/charts/RangePicker';
import { Bone } from '@/components/ui/Bone';
import { Card } from '@/components/ui/Card';
import { Trouble } from '@/components/ui/Trouble';
import { Txt } from '@/components/ui/Txt';
import { useLocale } from '@/providers/useLocale';
import { useChart } from '../hooks/useMarket';

type Kind = 'stocks' | 'funds' | 'indices';

/** Funds and indices have one price a day at most, so they have no "day". */
const RANGES: Record<Kind, readonly ChartRange[]> = {
  stocks: ['day', 'week', 'month', 'sixMonths', 'thisYear', 'year', 'fiveYears'],
  funds: ['week', 'month', 'sixMonths', 'thisYear', 'year', 'fiveYears'],
  indices: ['week', 'month', 'sixMonths', 'thisYear', 'year', 'fiveYears'],
};
/** Longest useful range first: a year, then whatever the history allows. */
const FIRST: readonly ChartRange[] = ['year', 'thisYear', 'sixMonths', 'month', 'week', 'day'];
/** A fund opens on this year, the number of the lists. */
const remembered: Record<Kind, ChartRange> = { stocks: 'year', funds: 'thisYear', indices: 'year' };

/** The price over a range. "Day" of a stock is drawn by the page because there is no intraday data. */
export function ChartCard({ kind, code, ranges, day }: { kind: Kind; code: string; ranges: readonly ChartRange[]; day?: ReactNode }) {
  const { t } = useLocale();
  const offered = RANGES[kind].filter((r) => ranges.includes(r));
  const [range, setRange] = useState<ChartRange | undefined>(() => (offered.includes(remembered[kind]) ? remembered[kind] : FIRST.find((r) => offered.includes(r))));
  const chart = useChart(kind, code, range ?? 'day', range !== undefined && range !== 'day');
  const change = (next: ChartRange) => { remembered[kind] = next; setRange(next); };
  if (!range) return <Card><Txt color="muted" line={1.6}>{t('chart.empty')}</Txt></Card>;
  return (
    <Card style={{ paddingHorizontal: 14, paddingVertical: 14 }}>
      <View style={{ minHeight: 110 }}>{range === 'day' ? day : chart.data ? <PriceChart chart={chart.data} /> : chart.isError ? <Trouble error={chart.error} retry={() => void chart.refetch()} /> : <Bone height={222} />}</View>
      <RangePicker value={range} ranges={RANGES[kind]} available={offered} onChange={change} />
    </Card>
  );
}
