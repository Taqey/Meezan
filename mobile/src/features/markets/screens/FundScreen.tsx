import type { FundDetailDto } from '@meezan/core/contracts/market/FundDetailDto';
import { router, useLocalSearchParams } from 'expo-router';
import { useState } from 'react';
import { View } from 'react-native';
import { Bone } from '@/components/ui/Bone';
import { Card } from '@/components/ui/Card';
import { Change } from '@/components/ui/Change';
import { Fact } from '@/components/ui/Fact';
import { Group } from '@/components/ui/Group';
import { Header } from '@/components/ui/Header';
import { Heading } from '@/components/ui/Heading';
import { Hint } from '@/components/ui/Hint';
import { Logo } from '@/components/ui/Logo';
import { Row } from '@/components/ui/Row';
import { Screen } from '@/components/ui/Screen';
import { Trouble } from '@/components/ui/Trouble';
import { cairoToday } from '@/lib/dates/cairoToday';
import { useDates } from '@/lib/dates/useDates';
import { formatPercent } from '@/lib/format/formatPercent';
import { useBigMoney } from '@/lib/format/useBigMoney';
import { isolate } from '@/lib/i18n/isolate';
import { WatchActions } from '@/components/watch/WatchActions';
import { goBack } from '@/lib/nav/goBack';
import { useLocale } from '@/providers/useLocale';
import { ChartCard } from '../components/ChartCard';
import { FundDay } from '../components/FundDay';
import { FundShariahSheet } from '../components/FundShariahSheet';
import { ShariahBtn } from '../components/ShariahBtn';
import { SubjectTop } from '../components/SubjectTop';
import { isOldPrice } from '../hooks/isOldPrice';
import { useFund, useFundAbout } from '../hooks/useMarket';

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
  const big = useBigMoney();
  const about = useFundAbout(fund.code).data;
  const [shariah, setShariah] = useState(false);
  const old = isOldPrice(fund.priceOn, cairoToday());
  const provider = (source: FundDetailDto['return1YSource']) => (source === 'provider' ? t('fund.fromProvider') : undefined);
  const percent = (v: number) => isolate(formatPercent(v));
  const facts: (readonly [string, string] | null)[] = [
    fund.risk ? [t('fund.risk'), t(`fund.risk.${fund.risk}`)] : null,
    fund.maxDrawdown === undefined ? null : [t('fund.drawdown'), percent(fund.maxDrawdown)],
    fund.volatility === undefined ? null : [t('fund.volatility'), percent(fund.volatility)],
    fund.size ? [t('fund.size'), big(fund.size)] : null,
    fund.fee ? [t('fund.fee'), percent(fund.fee)] : null,
    fund.minimum ? [t('fund.minimum'), fund.minimum] : null,
    fund.startYear ? [t('fund.since'), String(fund.startYear)] : null,
    fund.manager ? [t('fund.manager'), fund.manager] : null,
  ];
  return (
    <Screen gutter={GUTTER} testID="fund-page" header={<Header onBack={goBack} end={<WatchActions item={{ kind: 'fund', code: fund.code, name: fund.name, logo: fund.logo, price: fund.price, changePct: fund.changePct }} />} />}>
      <SubjectTop logo={fund.logo} letter={fund.name} code={`${fund.code} · ${fund.category}`} name={fund.name} price={fund.price} change={old ? undefined : fund.changePct} priceNote={fund.priceOn ? t('fund.priceOn', { date: dates.full(fund.priceOn) }) : undefined} />
      <ChartCard kind="funds" code={fund.code} ranges={fund.chartRanges} day={<FundDay code={fund.code} change={fund.changePct} />} />
      <ShariahBtn state={fund.isShariah ? 'compliant' : 'unknown'} text={t(fund.isShariah ? 'shariah.compliant' : 'shariah.fund.no')} onPress={() => setShariah(true)} />
      <View>
        <Heading title={t('fund.data')} />
        <Card style={{ marginTop: 0, paddingVertical: 4 }}>
          <Fact first title={t('fund.return1Y')} note={provider(fund.return1YSource)} value={<Change value={fund.return1Y} size={17} />} />
          <Fact title={t('fund.return3Y')} note={provider(fund.return3YSource)} value={<Change value={fund.return3Y} size={17} />} />
          {facts.filter((x) => x !== null).map(([title, value]) => <Fact key={title} title={title} value={value} />)}
        </Card>
      </View>
      {about?.description ? <Hint text={about.description} /> : null}
      {about?.similar.length ? <View><Heading title={t('fund.similar')} /><Group>{about.similar.map((f) => <Row key={f.code} icon={<Logo path={f.logo} name={f.name} />} title={f.name} note={f.code} end={<Change value={f.return1Y} />} onPress={() => router.push(`/markets/funds/${f.code}`)} />)}</Group></View> : null}
      <Hint text={t('fund.foot')} />
      <FundShariahSheet compliant={fund.isShariah} open={shariah} onClose={() => setShariah(false)} />
    </Screen>
  );
}
