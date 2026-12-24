import type { StockDividendDto } from '@meezan/core/contracts/market/StockDividendDto';
import { View } from 'react-native';
import { Card } from '@/components/ui/Card';
import { Heading } from '@/components/ui/Heading';
import { Txt } from '@/components/ui/Txt';
import { cairoToday } from '@/lib/dates/cairoToday';
import { useDates } from '@/lib/dates/useDates';
import { perShare } from '@/lib/dividends/perShare';
import { formatNumber } from '@/lib/format/formatNumber';
import { isolate } from '@/lib/i18n/isolate';
import { useLocale } from '@/providers/useLocale';
import { useTheme } from '@/providers/useTheme';

/** Cash a company paid or will pay for each share: the coming one, then the last ones. Facts only, never a reason to buy. */
export function DividendsCard({ dividends }: { dividends: readonly StockDividendDto[] }) {
  const { c } = useTheme();
  const { t } = useLocale();
  const dates = useDates();
  const today = cairoToday();
  const coming = dividends.filter((x) => x.exDay > today).sort((a, b) => a.exDay.localeCompare(b.exDay));
  const past = dividends.filter((x) => x.exDay <= today);
  const kind = (x: StockDividendDto) => (x.exDay > today ? t('dividends.next') : x === past[0] ? t('dividends.last') : dates.full(x.exDay));
  const who = (x: StockDividendDto) => (x.exDay > today ? t('dividends.holdBefore', { day: dates.withWeekday(x.exDay) }) : t('dividends.heldBefore', { day: dates.full(x.exDay) }));
  const paid = (x: StockDividendDto) => (x.paidOn ? t(x.paidOn > today ? 'dividends.willPay' : 'dividends.paid', { day: dates.full(x.paidOn) }) : '');
  return (
    <View testID="dividends">
      <Heading title={t('dividends.title')} />
      <Card style={{ marginTop: 0, paddingVertical: 4 }}>
        {[...coming, ...past].map((x, i) => (
          <View key={x.exDay} accessible style={{ paddingVertical: 11, borderTopWidth: i ? 1 : 0, borderTopColor: c.separator }}>
            <View style={{ flexDirection: 'row', flexWrap: 'wrap', justifyContent: 'space-between', alignItems: 'baseline', columnGap: 12 }}>
              <Txt size={16.5} weight="semibold">{kind(x)}</Txt>
              <Txt size={17} weight="semibold">{t('dividends.perShare', { amount: perShare(x.amount) })}</Txt>
            </View>
            <Txt size={14.5} color="muted" line={1.5}>{[who(x), paid(x)].filter(Boolean).join(' ')}</Txt>
            {x.yieldPct === undefined ? null : <Txt size={14.5} color="muted" line={1.5}>{t('dividends.yield', { n: isolate(`${formatNumber(x.yieldPct, 1)}%`) })}</Txt>}
          </View>
        ))}
      </Card>
    </View>
  );
}
