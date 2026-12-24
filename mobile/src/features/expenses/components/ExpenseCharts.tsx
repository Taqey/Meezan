import type { StatsUnit } from '@meezan/core/contracts/money/StatsUnit';
import { useState } from 'react';
import { View } from 'react-native';
import { Bone } from '@/components/ui/Bone';
import { Segmented } from '@/components/ui/Segmented';
import { Trouble } from '@/components/ui/Trouble';
import { useMoneySetup } from '@/lib/queries/useMoneySetup';
import { useStats } from '@/lib/queries/useStats';
import { useCommitments } from '@/lib/queries/useCommitments';
import { useLocale } from '@/providers/useLocale';
import { PeriodCard } from './PeriodCard';
import { SpendingCard } from './SpendingCard';

/** Day, week, month or year scopes both cards; the donut follows the period picked on the line. */
export function ExpenseCharts({ first = 'month' }: { first?: StatsUnit }) {
  const { t } = useLocale();
  const [unit, setUnit] = useState<StatsUnit>(first);
  const [picked, setPicked] = useState<number | null>(null);
  const stats = useStats(unit);
  const setup = useMoneySetup();
  const reserve = useCommitments().data?.monthlyReserve ?? 0;
  const at = stats.data ? Math.min(picked ?? stats.data.periods.length - 1, stats.data.periods.length - 1) : 0;
  const period = stats.data?.periods[at];
  return (
    <View>
      <Segmented label={t('expenses.unit')} value={unit} onChange={(u) => { setUnit(u); setPicked(null); }} options={[{ key: 'day', title: t('expenses.unit.day') }, { key: 'week', title: t('expenses.unit.week') }, { key: 'month', title: t('expenses.unit.month') }, { key: 'year', title: t('expenses.unit.year') }]} />
      {stats.data && period ? (
        <>
          <PeriodCard stats={stats.data} reserve={setup.data ? reserve : 0} selected={at} onSelect={setPicked} />
          <SpendingCard key={unit} unit={unit} period={period.key} total={period.total} />
        </>
      ) : stats.isError ? <Trouble error={stats.error} retry={() => void stats.refetch()} /> : <View testID="loading" style={{ gap: 12, marginTop: 12 }}><Bone height={430} radius={24} /><Bone height={420} radius={24} /></View>}
    </View>
  );
}
