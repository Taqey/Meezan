import type { ChartRange } from '@meezan/core/contracts/market/ChartRange';
import { useState } from 'react';
import { View } from 'react-native';
import { PriceChart } from '@/components/charts/PriceChart';
import { RangePicker } from '@/components/charts/RangePicker';
import { Bone } from '@/components/ui/Bone';
import { Card } from '@/components/ui/Card';
import { Trouble } from '@/components/ui/Trouble';
import { Txt } from '@/components/ui/Txt';
import { useLocale } from '@/providers/useLocale';
import { useGoldChart } from '../hooks/useGold';

/** One close a day, so there is no "day". */
const RANGES: readonly ChartRange[] = ['week', 'month', 'sixMonths', 'thisYear', 'year', 'fiveYears'];
const FIRST: readonly ChartRange[] = ['year', 'sixMonths', 'month', 'week'];

export function GoldChart({ ranges }: { ranges: readonly ChartRange[] }) {
  const { t } = useLocale();
  const offered = RANGES.filter((r) => ranges.includes(r));
  const [range, setRange] = useState(() => FIRST.find((r) => offered.includes(r)));
  const chart = useGoldChart(range);
  if (!range) return <Card><Txt color="muted" line={1.6}>{t('gold.noChart')}</Txt></Card>;
  return (
    <Card style={{ paddingHorizontal: 14, paddingVertical: 14 }}>
      <View style={{ minHeight: 110 }}>{chart.data ? <PriceChart chart={chart.data} /> : chart.isError ? <Trouble error={chart.error} retry={() => void chart.refetch()} /> : <Bone height={222} />}</View>
      <RangePicker value={range} ranges={RANGES} available={offered} onChange={setRange} />
    </Card>
  );
}
