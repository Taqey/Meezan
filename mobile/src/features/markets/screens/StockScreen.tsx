import type { StockDetailDto } from '@meezan/core/contracts/market/StockDetailDto';
import { router, useLocalSearchParams } from 'expo-router';
import { useState } from 'react';
import { View } from 'react-native';
import { Bone } from '@/components/ui/Bone';
import { Btn } from '@/components/ui/Btn';
import { Card } from '@/components/ui/Card';
import { Fact } from '@/components/ui/Fact';
import { Header } from '@/components/ui/Header';
import { Heading } from '@/components/ui/Heading';
import { Hint } from '@/components/ui/Hint';
import { Later } from '@/components/ui/Later';
import { LinkBtn } from '@/components/ui/LinkBtn';
import { Screen } from '@/components/ui/Screen';
import { Trouble } from '@/components/ui/Trouble';
import { WatchActions } from '@/components/watch/WatchActions';
import { goBack } from '@/lib/nav/goBack';
import { usePicks } from '@/lib/portfolio/usePicks';
import { useLocale } from '@/providers/useLocale';
import { ChartCard } from '../components/ChartCard';
import { DividendsCard } from '../components/DividendsCard';
import { FairValueCard } from '../components/FairValueCard';
import { FigureGrid } from '../components/FigureGrid';
import { FigureSheet } from '../components/FigureSheet';
import { LevelsCard } from '../components/LevelsCard';
import { ShariahBtn } from '../components/ShariahBtn';
import { ShariahSheet } from '../components/ShariahSheet';
import { StockDay } from '../components/StockDay';
import { SubjectTop } from '../components/SubjectTop';
import { indexName } from '../hooks/indexName';
import type { FigureKey } from '../hooks/stockFigures';
import { useStock } from '../hooks/useMarket';

const GUTTER = 16;

export function StockScreen() {
  const { ticker } = useLocalSearchParams<{ ticker: string }>();
  const stock = useStock(ticker);
  if (stock.data) return <Details stock={stock.data} />;
  return <Screen gutter={GUTTER} header={<Header onBack={goBack} />}>{stock.isError ? <Trouble error={stock.error} retry={() => void stock.refetch()} /> : <View testID="loading" style={{ gap: 12 }}><Bone width="70%" height={56} radius={16} /><Bone width="40%" height={62} radius={14} /><Bone height={350} radius={24} /><Bone height={70} /></View>}</Screen>;
}

function Details({ stock }: { stock: StockDetailDto }) {
  const { t } = useLocale();
  const picks = usePicks();
  const [figure, setFigure] = useState<FigureKey | null>(null);
  const [shariah, setShariah] = useState(false);
  const picked = picks.has(stock.ticker);
  return (
    <Screen
      gutter={GUTTER} testID="stock-page" header={<Header onBack={goBack} end={<WatchActions item={{ kind: 'stock', code: stock.ticker, name: stock.name, logo: stock.logo, price: stock.price, changePct: stock.changePct }} />} />}
      footer={<><Btn testID="pick" kind={picked ? 'second' : 'primary'} title={t(picked ? 'stock.removeFull' : 'stock.addFull')} onPress={() => picks.toggle(stock.ticker)} />{picks.tickers.length ? <LinkBtn title={t('stocks.simplifier')} onPress={() => router.push('/simplifier')} /> : null}</>}
    >
      <SubjectTop logo={stock.logo} letter={stock.ticker} code={stock.ticker} name={stock.name} price={stock.price} change={stock.changePct} />
      <ChartCard kind="stocks" code={stock.ticker} ranges={stock.chartRanges} day={<StockDay stock={stock} />} />
      <ShariahBtn state={stock.shariah} text={t(`shariah.${stock.shariah}`)} settled={stock.hasBoard ? t('shariah.board') : undefined} onPress={() => setShariah(true)} />
      <Later>
        <View><Heading title={t('figures.title')} /><FigureGrid stock={stock} onOpen={setFigure} /></View>
        <FairValueCard stock={stock} onOpen={setFigure} />
        {stock.dividends?.length ? <DividendsCard dividends={stock.dividends} /> : null}
        {stock.levels ? <LevelsCard levels={stock.levels} /> : null}
        <Card style={{ paddingVertical: 4 }}>
          <Fact first title={t('stock.sector')} value={stock.sector ?? t('common.notAvailable')} />
          {stock.indices.length ? <Fact title={t('stock.indices')} value={stock.indices.slice(0, 3).map((i) => indexName(i, i)).join('، ')} /> : null}
        </Card>
        <Hint text={t('markets.studyLong')} />
      </Later>
      <FigureSheet stock={stock} figure={figure} onClose={() => setFigure(null)} />
      <ShariahSheet ticker={stock.ticker} open={shariah} onClose={() => setShariah(false)} />
    </Screen>
  );
}
