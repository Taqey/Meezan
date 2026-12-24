import { router } from 'expo-router';
import { Row } from '@/components/ui/Row';
import { useDates } from '@/lib/dates/useDates';
import type { DividendNews } from '@/lib/dividends/dividendNews';
import { perShare } from '@/lib/dividends/perShare';
import { isolateName } from '@/lib/i18n/isolateName';
import { useLocale } from '@/providers/useLocale';

/** A coming dividend of a saved stock. It opens the stock, and only states facts. */
export function DividendRow({ news: { kind, dividend } }: { news: DividendNews }) {
  const { t } = useLocale();
  const dates = useDates();
  return (
    <Row
      testID={`dividend-${dividend.code}`} title={t(kind === 'soon' ? 'notices.dividendSoon' : 'notices.dividendNew', { name: isolateName(dividend.name) })}
      note={t('notices.dividendNote', { amount: perShare(dividend.amount), day: dates.withWeekday(dividend.exDay) })} onPress={() => router.push(`/markets/stocks/${dividend.code}`)}
    />
  );
}
