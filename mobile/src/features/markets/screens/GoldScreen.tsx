import type { GoldDto } from '@meezan/core/contracts/market/GoldDto';
import { View } from 'react-native';
import { Bone } from '@/components/ui/Bone';
import { Change } from '@/components/ui/Change';
import { Header } from '@/components/ui/Header';
import { Heading } from '@/components/ui/Heading';
import { Hint } from '@/components/ui/Hint';
import { RollingNumber } from '@/components/ui/RollingNumber';
import { Screen } from '@/components/ui/Screen';
import { Title } from '@/components/ui/Title';
import { Trouble } from '@/components/ui/Trouble';
import { Txt } from '@/components/ui/Txt';
import { useDates } from '@/lib/dates/useDates';
import { usePriceTime } from '@/lib/dates/usePriceTime';
import { isolate } from '@/lib/i18n/isolate';
import { goBack } from '@/lib/nav/goBack';
import { useLocale } from '@/providers/useLocale';
import { GoldCalculator } from '../components/GoldCalculator';
import { GoldChart } from '../components/GoldChart';
import { GoldTable } from '../components/GoldTable';
import { useGold } from '../hooks/useGold';

/** The price of gold in Egypt. Never a reason to buy or to sell. */
export function GoldScreen() {
  const { t } = useLocale();
  const gold = useGold();
  return (
    <Screen testID="gold-page" header={<Header onBack={goBack} />}>
      <Title title={t('gold.title')} />
      {gold.data ? <Content gold={gold.data} /> : gold.isError ? <Trouble error={gold.error} retry={() => void gold.refetch()} /> : <View testID="loading" style={{ gap: 12, marginTop: 12 }}><Bone width="50%" height={62} radius={14} /><Bone height={300} radius={24} /><Bone height={330} radius={22} /></View>}
    </Screen>
  );
}

function Content({ gold }: { gold: GoldDto }) {
  const { t } = useLocale();
  const dates = useDates();
  const when = usePriceTime();
  const main = gold.karats.find((x) => x.karat === 21);
  if (!main) return null;
  return (
    <View>
      <Txt weight="semibold" color="muted" style={{ marginTop: 10 }}>{t('gold.main')}</Txt>
      <RollingNumber value={main.sell} size={64} price />
      <Txt testID="gold-time" size={16}>{t('gold.when', { time: when(gold.on, gold.at) })}</Txt>
      {gold.changePct !== undefined && gold.changeFrom ? <View style={{ flexDirection: 'row', flexWrap: 'wrap', alignItems: 'baseline', gap: 8, marginTop: 4 }}><Change value={gold.changePct} size={17} /><Txt size={15.5} color="muted">{t('gold.since', { day: dates.withWeekday(gold.changeFrom) })}</Txt></View> : null}
      <GoldChart ranges={gold.chartRanges} />
      {gold.pastUntil && gold.pastSource ? <Hint text={t('gold.past', { day: dates.plain(gold.pastUntil), source: isolate(gold.pastSource) })} /> : gold.historyFrom ? <Hint text={t('gold.starts', { day: dates.full(gold.historyFrom) })} /> : null}
      <Heading title={t('gold.karats')} />
      <GoldTable gold={gold} />
      <Hint text={t('gold.bare', { source: isolate(gold.source) })} />
      {main.buy ? <><Heading title={t('gold.calculator')} /><GoldCalculator buy21={main.buy} /></> : null}
      <Hint text={t('gold.foot')} style={{ marginTop: 18 }} />
    </View>
  );
}
