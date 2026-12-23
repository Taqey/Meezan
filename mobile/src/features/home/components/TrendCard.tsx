import { router } from 'expo-router';
import { View } from 'react-native';
import { Sparkline } from '@/components/charts/Sparkline';
import { Compare } from '@/components/money/Compare';
import { Tap } from '@/components/ui/Tap';
import { Txt } from '@/components/ui/Txt';
import { cairoToday } from '@/lib/dates/cairoToday';
import { dayParts } from '@/lib/dates/dayParts';
import { useMonthName } from '@/lib/dates/useMonthName';
import { useMoney } from '@/lib/preferences/useMoney';
import { useStats } from '@/lib/queries/useStats';
import { useLocale } from '@/providers/useLocale';
import { useTheme } from '@/providers/useTheme';

/** This month beside the same days of the last one. */
export function TrendCard({ months }: { months: readonly number[] }) {
  const { c } = useTheme();
  const { t } = useLocale();
  const money = useMoney();
  const name = useMonthName();
  const stats = useStats('month');
  const month = dayParts(cairoToday()).month;
  const total = months[months.length - 1] ?? 0;
  return (
    <Tap onPress={() => router.navigate('/expenses')} testID="trend" style={{ borderRadius: 22, backgroundColor: c.surface, paddingHorizontal: 16, paddingTop: 13, paddingBottom: 12, marginTop: 10 }}>
      <View style={{ flexDirection: 'row', flexWrap: 'wrap', justifyContent: 'space-between', alignItems: 'center', columnGap: 10 }}>
        <Txt size={15.5} weight="semibold">{t('home.spendingOf', { month: name(month), amount: money(total) })}</Txt>
        {stats.data?.compareWith ? <Compare now={total} before={stats.data.compareWith} name={name(month - 1)} size={15} short /> : null}
      </View>
      <Sparkline values={months} />
    </Tap>
  );
}
