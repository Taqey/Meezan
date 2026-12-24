import type { PurificationBody } from '@meezan/core/contracts/market/PurificationBody';
import { useLocalSearchParams } from 'expo-router';
import { useState } from 'react';
import { SubjectRow } from '@/components/market/SubjectRow';
import { SubjectSheet } from '@/components/market/SubjectSheet';
import { Bone } from '@/components/ui/Bone';
import { Disclosure } from '@/components/ui/Disclosure';
import { Group } from '@/components/ui/Group';
import { Header } from '@/components/ui/Header';
import { Heading } from '@/components/ui/Heading';
import { Hint } from '@/components/ui/Hint';
import { ListBones } from '@/components/ui/ListBones';
import { Panel } from '@/components/ui/Panel';
import { RollingNumber } from '@/components/ui/RollingNumber';
import { Row } from '@/components/ui/Row';
import { Screen } from '@/components/ui/Screen';
import { Title } from '@/components/ui/Title';
import { Trouble } from '@/components/ui/Trouble';
import { Txt } from '@/components/ui/Txt';
import type { Question } from '@/components/wizard/Question';
import { Wizard } from '@/components/wizard/Wizard';
import type { Answers } from '@/components/wizard/Wizard';
import { formatNumber } from '@/lib/format/formatNumber';
import { formatPercent } from '@/lib/format/formatPercent';
import { isolate } from '@/lib/i18n/isolate';
import { useSubjectStock } from '@/lib/market/useSubjects';
import { goBack } from '@/lib/nav/goBack';
import { useLocale } from '@/providers/useLocale';
import { MethodList } from '../components/MethodList';
import { useMethods, usePurification } from '../hooks/usePurification';
import type { Method } from '../hooks/usePurification';

const FIELDS: Record<Method, readonly ('dividends' | 'capitalGain' | 'shares' | 'daysHeld')[]> = {
  musaffa: ['dividends'], sp: ['dividends', 'capitalGain'], faisal: ['dividends', 'capitalGain'], aaoifi: ['shares', 'daysHeld'],
};

/** Choose the stock, then the method, then only the numbers that method needs. The server holds the rates and does the sum. */
export function PurificationScreen() {
  const { t, count } = useLocale();
  const params = useLocalSearchParams<{ ticker?: string }>();
  const [ticker, setTicker] = useState(params.ticker);
  const [method, setMethod] = useState<Method | null>(null);
  const [answers, setAnswers] = useState<Answers>({});
  const [asking, setAsking] = useState<string | null>(null);
  const [picking, setPicking] = useState(false);
  const stock = useSubjectStock(ticker).data;
  const known = useMethods(ticker);
  const fields = method ? FIELDS[method] : [];
  const done = method !== null && fields.every((f) => answers[f] !== undefined);
  const body: PurificationBody | null = ticker && method && done ? { ticker, method, ...Object.fromEntries(fields.map((f) => [f, Number(answers[f])])) } : null;
  const result = usePurification(body);
  const rate = known.list.find((x) => x.method === method)?.rate;

  const question = (f: (typeof fields)[number]): Question => {
    const base = { key: f, title: t(`purify.${f}.q`), note: f === 'shares' ? undefined : t(`purify.${f}.note`) };
    if (f === 'daysHeld') return { ...base, kind: 'slider', min: 1, max: 365, step: 1, unit: t('purify.days') };
    return f === 'shares' ? { ...base, kind: 'amount', unit: t('purify.sharesUnit') } : { ...base, kind: 'amount', zeroOk: true };
  };
  if (method && asking !== null) return (
    <Wizard
      key={method} context={t('purify.title')} questions={() => fields.map(question)} initial={{ ...answers, ...(answers.daysHeld === undefined ? { daysHeld: 365 } : {}) }} only={asking || undefined}
      onExit={() => { setAsking(null); if (!done) setMethod(null); }} onDone={(next) => { setAnswers({ ...answers, ...Object.fromEntries(fields.map((f) => [f, next[f] ?? 0])) }); setAsking(null); }}
    />
  );
  const choose = (next: Method) => { setMethod(next); if (FIELDS[next].some((f) => answers[f] === undefined)) setAsking(''); };
  return (
    <Screen testID="purify-page" gutter={16} header={<Header onBack={goBack} />}>
      <Title title={t('purify.title')} note={t('purify.note')} size={28} />
      <SubjectRow kind="stock" subject={stock && { kind: 'stock', code: stock.ticker, name: stock.name, logo: stock.logo }} onPress={() => setPicking(true)} />
      {body && result.isError ? <Trouble error={result.error} retry={() => void result.refetch()} /> : null}
      {body && !result.data && !result.isError ? <Bone height={150} radius={28} /> : null}
      {body && result.data ? (
        <Panel>
          <Txt weight="semibold" color="onPanel">{t('purify.pay')}</Txt>
          <RollingNumber value={result.data.amount} size={64} color="figureUp" />
          <Txt color="panelMuted">{rate === undefined ? t('purify.byShare') : t('purify.rate', { n: isolate(formatPercent(rate)) })}</Txt>
        </Panel>
      ) : null}
      {done ? <><Heading title={t('decisions.yours')} /><Group>{fields.map((f) => <Row key={f} testID={`input-${f}`} title={t(`purify.${f}`)} value={f === 'daysHeld' ? count('day', Number(answers[f])) : isolate(formatNumber(Number(answers[f])))} onPress={() => setAsking(f)} />)}</Group></> : null}
      {ticker ? (
        <>
          <Heading title={t('purify.method')} />
          {known.failed ? <Trouble error={known.failed} retry={known.retry} /> : known.ready ? <MethodList items={known.list} value={method} onChoose={choose} /> : <ListBones rows={4} />}
        </>
      ) : null}
      {method ? <Disclosure title={t('common.howComputed')}>{t(`purify.${method}.how`)}</Disclosure> : null}
      <Hint text={t('purify.foot')} />
      <SubjectSheet kind="stock" open={picking} onClose={() => setPicking(false)} onPick={(x) => { setTicker(x.code); setMethod(null); setAnswers({}); }} />
    </Screen>
  );
}
