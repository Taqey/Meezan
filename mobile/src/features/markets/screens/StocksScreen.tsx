import { router } from 'expo-router';
import { Group } from '@/components/ui/Group';
import { Header } from '@/components/ui/Header';
import { IconTile } from '@/components/ui/icons/IconTile';
import { Row } from '@/components/ui/Row';
import { Screen } from '@/components/ui/Screen';
import { Title } from '@/components/ui/Title';
import { goBack } from '@/lib/nav/goBack';
import { usePicks } from '@/lib/portfolio/usePicks';
import { useLocale } from '@/providers/useLocale';
import { noFilter, stockQuery } from '../hooks/stockFilter';
import { useStockCount } from '../hooks/useMarket';

export function StocksScreen() {
  const { t, count } = useLocale();
  const { tickers } = usePicks();
  const all = useStockCount(stockQuery({}, noFilter)).data;
  const shariah = useStockCount(stockQuery({ shariah: true }, noFilter)).data;
  const text = (n: number | undefined) => (n === undefined ? undefined : String(n));
  return (
    <Screen header={<Header onBack={goBack} />}>
      <Title title={t('markets.stocks')} note={t('stocks.how')} />
      <Group style={{ marginTop: 16 }}>
        <Row tall testID="shariah" icon={<IconTile kind="shariah" />} title={t('stocks.shariah')} value={text(shariah)} onPress={() => router.push({ pathname: '/markets/stocks/list', params: { shariah: '1' } })} />
        <Row tall testID="sectors" icon={<IconTile kind="sectors" />} title={t('stocks.bySector')} note={t('stocks.bySectorNote')} onPress={() => router.push('/markets/sectors')} />
        <Row tall testID="all" icon={<IconTile kind="all" />} title={t('stocks.all')} value={text(all)} onPress={() => router.push('/markets/stocks/list')} />
      </Group>
      <Group style={{ marginTop: 12 }}><Row tall testID="simplifier" icon={<IconTile kind="simplifier" />} title={t('stocks.simplifier')} note={tickers.length ? t('stocks.picked', { stocks: count('stock', tickers.length) }) : t('stocks.simplifierNote')} onPress={() => router.push('/simplifier')} /></Group>
    </Screen>
  );
}
