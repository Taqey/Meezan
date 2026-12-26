import type { FundDetailDto } from '@meezan/core/contracts/market/FundDetailDto';
import { router, useLocalSearchParams } from 'expo-router';
import { useState } from 'react';
import { View } from 'react-native';
import { Bone } from '@/components/ui/Bone';
import { Change } from '@/components/ui/Change';
import { Disclosure } from '@/components/ui/Disclosure';
import { Group } from '@/components/ui/Group';
import { Header } from '@/components/ui/Header';
import { Heading } from '@/components/ui/Heading';
import { Hint } from '@/components/ui/Hint';
import { Logo } from '@/components/ui/Logo';
import { Row } from '@/components/ui/Row';
import { Screen } from '@/components/ui/Screen';
import { Trouble } from '@/components/ui/Trouble';
import { Txt } from '@/components/ui/Txt';
import { cairoToday } from '@/lib/dates/cairoToday';
import { useDates } from '@/lib/dates/useDates';
import { formatPercent } from '@/lib/format/formatPercent';
import { isolate } from '@/lib/i18n/isolate';
import { WatchActions } from '@/components/watch/WatchActions';
import { goBack } from '@/lib/nav/goBack';
import { useLocale } from '@/providers/useLocale';
import { ChartCard } from '../components/ChartCard';
import { FundLimits } from '../components/FundLimits';
import { FundPapers } from '../components/FundPapers';
import { FundShariahSheet } from '../components/FundShariahSheet';
import { FundStory } from '../components/FundStory';
import { ShariahBtn } from '../components/ShariahBtn';
import { SubjectTop } from '../components/SubjectTop';
import { isOldPrice } from '../hooks/isOldPrice';
import { useFund, useFundAbout, useFundCategories } from '../hooks/useMarket';

const GUTTER = 16;

export function FundScreen() {
  const { code } = useLocalSearchParams<{ code: string }>();
  const fund = useFund(code);
  if (fund.data) return <Details fund={fund.data} />;
  return <Screen gutter={GUTTER} header={<Header onBack={goBack} />}>{fund.isError ? <Trouble error={fund.error} retry={() => void fund.refetch()} /> : <View testID="loading" style={{ gap: 12 }}><Bone width="70%" height={56} radius={16} /><Bone width="40%" height={62} radius={14} /><Bone height={350} radius={24} /><Bone height={70} /></View>}</Screen>;
}

function Details({ fund }: { fund: FundDetailDto }) {
  const { t } = useLocale();
  const dates = useDates();
  const about = useFundAbout(fund.code);
  const categories = useFundCategories().data;
  const isSector = !!categories?.some((c) => c.slug.startsWith('sector') && c.name === fund.category);
  const [shariah, setShariah] = useState(false);
  const old = isOldPrice(fund.priceOn, cairoToday());
  const text = about.data;
  const young = fund.returnYtd !== undefined && !fund.chartRanges.includes('thisYear');
  return (
    <Screen gutter={GUTTER} testID="fund-page" header={<Header onBack={goBack} end={<WatchActions item={{ kind: 'fund', code: fund.code, name: fund.name, logo: fund.logo, price: fund.price, changePct: fund.changePct }} />} />}>
      <SubjectTop logo={fund.logo} letter={fund.name} code={`${fund.code} · ${fund.category}`} name={fund.name} by={fund.manager} price={fund.price} change={old ? undefined : fund.changePct} priceNote={fund.priceOn ? t('fund.priceOn', { date: dates.full(fund.priceOn) }) : undefined} />
      {young ? <Txt size={15.5} color="muted">{t('fund.ytdFrom', { n: isolate(formatPercent(fund.returnYtd ?? 0, { sign: true })) })}</Txt> : null}
      <ChartCard kind="funds" code={fund.code} ranges={fund.chartRanges} />
      {fund.isShariah ? <ShariahBtn state="compliant" text={t('shariah.compliant')} onPress={() => setShariah(true)} /> : null}
      {isSector ? <Hint text={t('sector.shariahDisclaimer')} style={{ marginTop: 8 }} /> : null}
      {text ? <FundPapers fee={fund.fee} papers={text.documents} /> : about.isError ? <Trouble error={about.error} retry={() => void about.refetch()} /> : <Bone height={116} radius={22} style={{ marginTop: 12 }} />}
      {text?.limits.length ? <FundLimits limits={text.limits} /> : null}
      {text?.description ? <FundStory text={text.description} /> : null}
      {text?.rules.length ? <Disclosure title={t('fund.rules')}><View style={{ gap: 10 }}>{text.rules.map((rule) => <Txt key={rule} size={15.5} line={1.6}>{rule}</Txt>)}</View></Disclosure> : null}
      {text?.similar.length ? <View><Heading title={t('fund.similar')} /><Group>{text.similar.map((f) => <Row key={f.code} icon={<Logo path={f.logo} name={f.name} />} title={f.name} note={f.code} end={<Change value={f.returnYtd} />} onPress={() => router.push(`/markets/funds/${f.code}`)} />)}</Group><Hint text={t('fund.similar.note')} style={{ marginTop: 8 }} /></View> : null}
      <Hint text={t('fund.foot')} />
      {fund.isShariah ? <FundShariahSheet open={shariah} onClose={() => setShariah(false)} /> : null}
    </Screen>
  );
}
