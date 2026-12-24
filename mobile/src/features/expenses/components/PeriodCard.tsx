import type { StatsDto } from '@meezan/core/contracts/money/StatsDto';
import { useState } from 'react';
import { View } from 'react-native';
import Svg, { Path } from 'react-native-svg';
import { LineChart } from '@/components/charts/LineChart';
import { Compare } from '@/components/money/Compare';
import { Card } from '@/components/ui/Card';
import { Enter } from '@/components/ui/Enter';
import { Hint } from '@/components/ui/Hint';
import { LinkBtn } from '@/components/ui/LinkBtn';
import { RollingNumber } from '@/components/ui/RollingNumber';
import { Txt } from '@/components/ui/Txt';
import { useMoney } from '@/lib/preferences/useMoney';
import { useLocale } from '@/providers/useLocale';
import { useTheme } from '@/providers/useTheme';
import { useStatsView } from '../hooks/useStatsView';
import { PeriodTable } from './PeriodTable';

/** One period in numbers, beside all the others: as a line or as a table. */
export function PeriodCard({ stats, reserve, selected, onSelect }: { stats: StatsDto; reserve: number; selected: number; onSelect(index: number): void }) {
  const { c } = useTheme();
  const { t } = useLocale();
  const money = useMoney();
  const [table, setTable] = useState(false);
  const { periods, now, compare } = useStatsView(stats, selected);
  if (!now) return null;
  const note = stats.unit === 'week' || stats.unit === 'day' ? t('expenses.noRent') : stats.unit === 'month' && reserve ? t('expenses.noCommitments', { amount: money(reserve) }) : '';
  return (
    <Card style={{ paddingTop: 8 }}>
      <View style={{ flexDirection: 'row', alignItems: 'center', justifyContent: 'space-between' }}>
        <Txt size={16} weight="semibold">{now.name}</Txt><LinkBtn testID="as-numbers" size={15} title={t(table ? 'expenses.asChart' : 'expenses.asNumbers')} onPress={() => setTable(!table)} />
      </View>
      <RollingNumber personal value={now.value} size={64} />
      <View style={{ minHeight: 28 }}>{compare ? <Compare now={now.value} before={compare.before} name={compare.name} /> : null}</View>
      {note ? <Hint text={note} style={{ marginTop: 2 }} /> : null}
      {periods.length < 2 ? <Txt style={{ paddingVertical: 14 }}>{t(stats.unit === 'year' ? 'expenses.needYear' : 'expenses.needMore')}</Txt> : table ? (
        <Enter key="table" from="below" distance={14}><PeriodTable periods={periods} average={stats.average} selected={selected} onSelect={onSelect} /></Enter>
      ) : (
        <View>
          <LineChart points={periods} average={stats.average} selected={selected} onSelect={onSelect} label={t('expenses.pick')} />
          {stats.average > 0 ? <View style={{ flexDirection: 'row', alignItems: 'center', gap: 7, marginTop: 6, marginBottom: 4 }}>
            <Svg width={24} height={4}><Path d="M0 2H24" stroke={c.text} strokeWidth={2} strokeDasharray="6 4" /></Svg><Txt size={14.5} color="muted">{t('expenses.average', { amount: money(stats.average) })}</Txt>
          </View> : null}
        </View>
      )}
    </Card>
  );
}
