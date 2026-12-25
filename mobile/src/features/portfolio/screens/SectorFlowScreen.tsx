import type { SectorRowDto } from '@meezan/core/contracts/market/SectorRowDto';
import { useQuery } from '@tanstack/react-query';
import { router, useIsFocused } from 'expo-router';
import { useState } from 'react';
import { Btn } from '@/components/ui/Btn';
import { Dots } from '@/components/ui/Dots';
import { Header } from '@/components/ui/Header';
import { LinkBtn } from '@/components/ui/LinkBtn';
import { ListBones } from '@/components/ui/ListBones';
import { Load } from '@/components/ui/Load';
import { Screen } from '@/components/ui/Screen';
import { Title } from '@/components/ui/Title';
import { isolateName } from '@/lib/i18n/isolateName';
import { useBackButton } from '@/lib/motion/useBackButton';
import { goBack } from '@/lib/nav/goBack';
import { usePicks } from '@/lib/portfolio/usePicks';
import { keys } from '@/lib/queries/keys';
import { useLocale } from '@/providers/useLocale';
import { portfolioApi } from '../api/portfolioApi';
import { RankStep } from '../components/RankStep';
import { SectorStep } from '../components/SectorStep';
import { StocksStep } from '../components/StocksStep';
import { useSectorFlow } from '../hooks/sectorFlowStore';

type Step = 'sector' | 'stocks' | 'rank';

const STEPS: readonly Step[] = ['sector', 'stocks', 'rank'];
const FEWEST = 2;
/** What one question to the server may hold. */
const MOST = 20;

/** Sector by sector: choose one, put its shares side by side, keep one, and go on to the next. The last step compares what was kept. */
export function SectorFlowScreen() {
  const { t, count } = useLocale();
  const { tickers, swap } = usePicks();
  const { sectors, change } = useSectorFlow();
  const [step, setStep] = useState<Step>('sector');
  const [way, setWay] = useState<1 | -1>(1);
  const [sector, setSector] = useState<SectorRowDto | null>(null);
  const [marked, setMarked] = useState<string>();
  const mine = sector ? sectors[sector.id] : undefined;
  const compared = mine?.compared ?? [];
  const stocks = useQuery({ queryKey: [...keys.market, 'sectorStocks', sector?.id], enabled: sector !== null, queryFn: ({ signal }) => portfolioApi.stocks(sector?.id ?? 0, signal) });
  const rank = useQuery({ queryKey: [...keys.picks, 'rank', [...compared].sort()], enabled: step === 'rank' && compared.length >= FEWEST, retry: false, queryFn: () => portfolioApi.rank(compared) });
  const go = (next: Step) => { setWay(STEPS.indexOf(next) > STEPS.indexOf(step) ? 1 : -1); setStep(next); };
  const back = () => { if (step === 'sector') goBack(); else go(step === 'rank' ? 'stocks' : 'sector'); };
  useBackButton(back, useIsFocused());
  const open = (next: SectorRowDto) => { setSector(next); setMarked(sectors[next.id]?.kept?.ticker); go('stocks'); };
  const toggle = (ticker: string) => { if (!sector) return; setMarked(undefined); change(sector.id, { compared: compared.includes(ticker) ? compared.filter((x) => x !== ticker) : [...compared, ticker].slice(-MOST) }); };
  const finish = (kept: { ticker: string; name: string } | null) => { if (!sector) return; swap(mine?.kept?.ticker, kept?.ticker); change(sector.id, { kept }); go('sector'); };

  const rows = rank.data?.rows ?? [];
  const chosen = rows.find((r) => r.ticker === marked) ?? rows[0];
  const footer = step === 'sector'
    ? tickers.length >= FEWEST ? <Btn testID="flow-compare" title={t('sectors.compare', { stocks: count('stock', tickers.length) })} onPress={() => router.dismissTo('/simplifier')} /> : undefined
    : step === 'stocks'
      ? <><Btn testID="flow-rank" disabled={compared.length < FEWEST} title={compared.length < FEWEST ? t('simplifier.needTwo') : t('sectors.rank', { stocks: count('stock', compared.length) })} onPress={() => go('rank')} /><LinkBtn title={t('sectors.skip')} onPress={() => finish(null)} /></>
      : <>{chosen ? <Btn testID="flow-keep" title={t('sectors.keep', { name: isolateName(chosen.name) })} onPress={() => finish({ ticker: chosen.ticker, name: chosen.name })} /> : null}<LinkBtn testID="flow-skip" title={t('sectors.skip')} onPress={() => finish(null)} /></>;
  return (
    <Screen key={step} way={way} testID={`flow-${step}`} header={<Header onBack={back} middle={<Dots at={STEPS.indexOf(step) + 1} of={STEPS.length} />} />} footer={footer}>
      {step === 'sector' ? <Title title={t('sectors.title')} note={t('sectors.note')} />
        : step === 'stocks' ? <Title context={sector?.name} title={t('sectors.choose')} note={t('sectors.chooseNote')} />
          : <Title context={sector?.name} title={t('sectors.order')} note={t('sectors.orderNote')} />}
      {step === 'sector' ? <SectorStep picks={tickers} onOpen={open} /> : step === 'stocks' ? <StocksStep stocks={stocks} chosen={compared} onToggle={toggle} />
        : <Load query={rank} bones={<ListBones rows={compared.length} rowHeight={130} />}>{(data) => <RankStep rank={data} kept={chosen?.ticker} onKeep={(r) => setMarked(r.ticker)} />}</Load>}
    </Screen>
  );
}
