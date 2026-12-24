import type { ChartRange } from '@meezan/core/contracts/market/ChartRange';
import { timeMachine } from '@meezan/core/planning/timeMachine';
import { useLocalSearchParams } from 'expo-router';
import { useState } from 'react';
import { PriceChart } from '@/components/charts/PriceChart';
import { SubjectRow } from '@/components/market/SubjectRow';
import { SubjectSheet } from '@/components/market/SubjectSheet';
import { Bone } from '@/components/ui/Bone';
import { Card } from '@/components/ui/Card';
import { Chip } from '@/components/ui/Chip';
import { Disclosure } from '@/components/ui/Disclosure';
import { Group } from '@/components/ui/Group';
import { Header } from '@/components/ui/Header';
import { Heading } from '@/components/ui/Heading';
import { Hint } from '@/components/ui/Hint';
import { Panel } from '@/components/ui/Panel';
import { PanelFact } from '@/components/ui/PanelFact';
import { RollingNumber } from '@/components/ui/RollingNumber';
import { Row } from '@/components/ui/Row';
import { Screen } from '@/components/ui/Screen';
import { Segmented } from '@/components/ui/Segmented';
import { Title } from '@/components/ui/Title';
import { Trouble } from '@/components/ui/Trouble';
import { Txt } from '@/components/ui/Txt';
import { Wizard } from '@/components/wizard/Wizard';
import { useDates } from '@/lib/dates/useDates';
import { formatNumber } from '@/lib/format/formatNumber';
import { formatPercent } from '@/lib/format/formatPercent';
import { isolate } from '@/lib/i18n/isolate';
import type { Subject, SubjectKind } from '@/lib/market/Subject';
import { useSubjectChart, useSubjectFund, useSubjectStock } from '@/lib/market/useSubjects';
import { goBack } from '@/lib/nav/goBack';
import { useLocale } from '@/providers/useLocale';
import { ChipLine } from '../components/ChipLine';

const PAST: readonly ChartRange[] = ['fiveYears', 'threeYears', 'year', 'sixMonths', 'month'];
const n = (v: number) => isolate(formatNumber(Math.round(v)));

/** What an amount would be now, from stored prices only. Gold and certificates are missing because no history of them is kept. */
export function TimeMachineScreen() {
  const { t } = useLocale();
  const dates = useDates();
  const params = useLocalSearchParams<{ kind?: SubjectKind; code?: string }>();
  const [kind, setKind] = useState<SubjectKind>(params.kind === 'fund' ? 'fund' : 'stock');
  const [code, setCode] = useState(params.code);
  const [amount, setAmount] = useState(10000);
  const [wanted, setWanted] = useState<ChartRange>('year');
  const [open, setOpen] = useState<'subject' | 'amount' | null>(null);
  const stock = useSubjectStock(kind === 'stock' ? code : undefined);
  const fund = useSubjectFund(kind === 'fund' ? code : undefined);
  const found = stock.data ?? fund.data;
  const subject: Subject | undefined = stock.data ? { kind, code: stock.data.ticker, name: stock.data.name, logo: stock.data.logo } : fund.data && { kind, code: fund.data.code, name: fund.data.name, logo: fund.data.logo };
  const ranges = PAST.filter((r) => found?.chartRanges.includes(r));
  const range = ranges.includes(wanted) ? wanted : ranges[0];
  const chart = useSubjectChart(kind, code ?? '', code ? range : undefined);
  const result = chart.data && timeMachine({ amount, values: chart.data.v });
  const [first, last] = [chart.data?.t[0], chart.data?.t.at(-1)];
  const failed = [stock, fund, chart].find((q) => q.isError && !q.data);

  if (open === 'amount') return <Wizard context={t('machine.title')} only="a" questions={() => [{ key: 'a', kind: 'amount', title: t('machine.amountQ'), quick: [1000, 10000, 50000, 100000] }]} initial={{ a: amount }} onExit={() => setOpen(null)} onDone={(x) => { setAmount(Number(x.a)); setOpen(null); }} />;
  return (
    <Screen testID="machine-page" gutter={16} header={<Header onBack={goBack} />}>
      <Title title={t('machine.title')} note={t('machine.note')} size={28} />
      <Segmented label={t('machine.title')} value={kind} onChange={(next) => { setKind(next); setCode(undefined); }} options={[{ key: 'stock', title: t('subject.stockOne') }, { key: 'fund', title: t('subject.fundOne') }]} style={{ marginTop: 14 }} />
      <SubjectRow kind={kind} subject={subject} onPress={() => setOpen('subject')} />
      <Group style={{ marginTop: 10 }}><Row testID="machine-amount" title={t('machine.amount')} value={n(amount)} onPress={() => setOpen('amount')} /></Group>
      {!code ? null : failed ? <Trouble error={failed.error} retry={() => void failed.refetch()} /> : found && !range ? <Hint text={t('chart.empty')} /> : (
        <>
          <Heading title={t('machine.when')} />
          <ChipLine>{ranges.map((r) => <Chip key={r} testID={`past-${r}`} title={t(`range.${r}`)} on={r === range} size={15} style={{ flexGrow: 1, paddingHorizontal: 10 }} onPress={() => setWanted(r)} />)}</ChipLine>
          {!result || !first || !last ? <Bone height={230} radius={28} /> : (
            <Panel>
              <Txt weight="semibold" color="onPanel">{t('machine.wouldBe', { date: dates.full(last) })}</Txt>
              <RollingNumber value={Math.round(result.now)} size={64} color={result.gain < 0 ? 'figureDown' : 'figureUp'} />
              <Txt color="panelMuted">{t(result.gain < 0 ? 'machine.lost' : 'machine.gained', { n: n(Math.abs(result.gain)), p: isolate(formatPercent(Math.abs(result.changePercent), { digits: 1 })) })}</Txt>
              <PanelFact title={t('machine.start')} value={dates.full(first)} />
              <PanelFact title={t('machine.cash')} value={n(amount)} />
              <PanelFact title={t('machine.lowest')} value={n(result.lowest)} />
            </Panel>
          )}
          {chart.data ? <Card style={{ paddingHorizontal: 14, paddingVertical: 14 }}><PriceChart chart={chart.data} /></Card> : null}
          <Disclosure title={t('common.howComputed')}>{t('machine.how')}</Disclosure>
        </>
      )}
      <Hint text={t('machine.foot')} />
      <SubjectSheet kind={kind} open={open === 'subject'} onClose={() => setOpen(null)} onPick={(x) => setCode(x.code)} />
    </Screen>
  );
}
