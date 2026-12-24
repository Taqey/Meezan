import { View } from 'react-native';
import { Change } from '@/components/ui/Change';
import { Hint } from '@/components/ui/Hint';
import { Txt } from '@/components/ui/Txt';
import { useDates } from '@/lib/dates/useDates';
import { useLocale } from '@/providers/useLocale';
import { useChart } from '../hooks/useMarket';

/** A fund is priced once, so "day" is its last price against the one before. */
export function FundDay({ code, change }: { code: string; change?: number }) {
  const { t } = useLocale();
  const dates = useDates();
  const chart = useChart('funds', code, 'day', true).data;
  const last = chart?.t[chart.t.length - 1];
  return (
    <View>
      <View style={{ flexDirection: 'row', justifyContent: 'space-between', alignItems: 'baseline', gap: 10 }}><Txt size={16} color="muted" style={{ flex: 1 }}>{t('fund.lastPrice', { date: last ? dates.full(last) : '' }).trim()}</Txt><Change value={chart?.changePct ?? change} size={18} /></View>
      <Hint text={t('fund.pricedOnce')} />
    </View>
  );
}
