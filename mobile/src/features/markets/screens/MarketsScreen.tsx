import { router } from 'expo-router';
import { useState } from 'react';
import { View } from 'react-native';
import { TourSpot } from '@/components/tour/TourSpot';
import { Btn } from '@/components/ui/Btn';
import { Field } from '@/components/ui/Field';
import { Group } from '@/components/ui/Group';
import { Heading } from '@/components/ui/Heading';
import { IconTile } from '@/components/ui/icons/IconTile';
import { ListBones } from '@/components/ui/ListBones';
import { Row } from '@/components/ui/Row';
import { TabScreen } from '@/components/ui/TabScreen';
import { Trouble } from '@/components/ui/Trouble';
import { useSettled } from '@/lib/motion/useSettled';
import { usePicks } from '@/lib/portfolio/usePicks';
import { useLocale } from '@/providers/useLocale';
import { FundRow } from '../components/FundRow';
import { NothingFound } from '../components/NothingFound';
import { StockRow } from '../components/StockRow';
import { useSearch } from '../hooks/useMarket';

/** The root shows lists only. Results appear while searching. */
export function MarketsScreen() {
  const { t } = useLocale();
  const [text, setText] = useState('');
  const q = useSettled(text.trim());
  const search = useSearch(q);
  const picks = usePicks();
  const found = search.data;
  const group = { marginHorizontal: -14, borderRadius: 20 };
  return (
    <TabScreen tab={4} title={t('dock.markets')}>
      <View style={{ marginBottom: 12 }}><Field testID="search" label={t('markets.search')} value={text} onChange={setText} returnKeyType="search" /></View>
      {!q ? (
        <TourSpot name="markets">
        <Group>
          <Row tall testID="open-stocks" icon={<IconTile kind="stocks" />} title={t('markets.stocks')} note={t('markets.stocksNote')} onPress={() => router.push('/markets/stocks')} />
          <Row tall testID="open-funds" icon={<IconTile kind="funds" />} title={t('markets.funds')} note={t('markets.fundsNote')} onPress={() => router.push('/markets/funds')} />
          <Row tall testID="open-indices" icon={<IconTile kind="indices" />} title={t('markets.indices')} note={t('markets.indicesNote')} onPress={() => router.push('/markets/indices')} />
          <Row tall testID="open-gold" icon={<IconTile kind="goldPrice" />} title={t('gold.title')} note={t('gold.note')} onPress={() => router.push('/markets/gold')} />
          <Row tall testID="open-favourites" icon={<IconTile kind="favourites" />} title={t('favourites.title')} note={t('favourites.note')} onPress={() => router.push('/markets/favourites')} />
        </Group>
        </TourSpot>
      ) : !found ? (search.isError ? <Trouble error={search.error} retry={() => void search.refetch()} /> : <ListBones rows={5} rowHeight={72} />) : !found.stocksTotal && !found.fundsTotal ? <NothingFound title={t('markets.noResult')} ways={[{ title: t('markets.clearSearch'), onPress: () => setText('') }]} /> : (
        <View testID="results">
          {found.stocks.length ? <Heading title={t('markets.found', { name: t('markets.stocks'), n: found.stocksTotal })} /> : null}
          {found.stocks.length ? <Group style={group}>{found.stocks.map((x) => <StockRow key={x.ticker} row={x} sort="name" metric={null} picked={picks.has(x.ticker)} pickLabel={picks.label(x.ticker, x.name)} onPick={picks.toggle} />)}</Group> : null}
          {found.stocksTotal > found.stocks.length ? <Btn kind="second" title={t('markets.allStocksFound')} style={{ marginTop: 10 }} onPress={() => router.push({ pathname: '/markets/stocks/list', params: { q } })} /> : null}
          {found.funds.length ? <Heading title={t('markets.found', { name: t('markets.funds'), n: found.fundsTotal })} /> : null}
          {found.funds.length ? <Group style={group}>{found.funds.map((x) => <FundRow key={x.code} row={x} metric={null} note={t('metric.returnYtd')} />)}</Group> : null}
          {found.fundsTotal > found.funds.length ? <Btn kind="second" title={t('markets.allFundsFound')} style={{ marginTop: 10 }} onPress={() => router.push({ pathname: '/markets/funds/list', params: { q } })} /> : null}
        </View>
      )}
    </TabScreen>
  );
}
