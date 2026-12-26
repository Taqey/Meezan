import { keepPreviousData, useQuery } from '@tanstack/react-query';
import { router, useLocalSearchParams } from 'expo-router';
import { useEffect, useState } from 'react';
import { View } from 'react-native';
import { Bone } from '@/components/ui/Bone';
import { Btn } from '@/components/ui/Btn';
import { Chip } from '@/components/ui/Chip';
import { Disclosure } from '@/components/ui/Disclosure';
import { Group } from '@/components/ui/Group';
import { Header } from '@/components/ui/Header';
import { Hint } from '@/components/ui/Hint';
import { Panel } from '@/components/ui/Panel';
import { Row } from '@/components/ui/Row';
import { Screen } from '@/components/ui/Screen';
import { SourceLinks } from '@/components/ui/SourceLinks';
import type { SourceItem } from '@/components/ui/SourceLinks';
import { Title } from '@/components/ui/Title';
import { Trouble } from '@/components/ui/Trouble';
import { Txt } from '@/components/ui/Txt';
import { Wizard } from '@/components/wizard/Wizard';
import { formatNumber } from '@/lib/format/formatNumber';
import { formatPercent } from '@/lib/format/formatPercent';
import { isolate } from '@/lib/i18n/isolate';
import { goBack } from '@/lib/nav/goBack';
import { usePicks } from '@/lib/portfolio/usePicks';
import { keys } from '@/lib/queries/keys';
import { usePlan } from '@/lib/queries/usePlan';
import { useLocale } from '@/providers/useLocale';
import { portfolioApi } from '../api/portfolioApi';
import { ModelTable } from '../components/ModelTable';
import { RefusedStocks } from '../components/RefusedStocks';
import { useSimplifier } from '../hooks/simplifierStore';

const WHOLE = 100;
const SIMPLIFIER_SOURCES: readonly SourceItem[] = [
  { label: 'sources.eltonGruber', url: 'https://www.wiley.com/en-us/Modern+Portfolio+Theory+and+Investment+Analysis%2C+9th+Edition-p-9781118469941' },
  { label: 'sources.cfa', url: 'https://www.cfainstitute.org/' },
  { label: 'sources.cbe', url: 'https://www.cbe.org.eg/' },
];

/** The user picks the stocks; the app only splits the amount. */
export function SimplifierScreen() {
  const { t, count } = useLocale();
  const { amount: given } = useLocalSearchParams<{ amount?: string }>();
  const { tickers, toggle } = usePicks();
  const { amount, cap, customAmount, set } = useSimplifier();
  const plan = usePlan().data;
  const [editing, setEditing] = useState<'amount' | 'cap' | null>(null);
  const planBase = plan ? (plan.monthly > 0 ? plan.monthly : plan.suggestedMonthly) : 0;
  const planSyncedAmount = planBase > 0 ? Math.round((planBase * (plan && plan.stocksPercent > 0 ? plan.stocksPercent : WHOLE)) / WHOLE) : 0;
  const isPlanSynced = !customAmount && planSyncedAmount > 0 && amount === planSyncedAmount;
  useEffect(() => {
    if (Number(given) > 0) {
      set({ amount: Number(given), customAmount: true });
    } else if (!customAmount && planSyncedAmount > 0 && planSyncedAmount !== amount) {
      set({ amount: planSyncedAmount });
    }
  }, [amount, customAmount, given, planSyncedAmount, set]);
  const split = useQuery({ queryKey: [...keys.picks, 'split', tickers, amount, cap], enabled: tickers.length > 1 && amount > 0, placeholderData: keepPreviousData, retry: false, queryFn: () => portfolioApi.optimize({ tickers, amount, capPercent: cap }) });
  if (editing) {
    return (
      <Wizard
        only={editing} initial={{ amount, cap }} context={t('simplifier.title')} onExit={() => setEditing(null)} onDone={(a) => { set({ amount: Number(a.amount), cap: Number(a.cap), ...(editing === 'amount' ? { customAmount: true } : {}) }); setEditing(null); }}
        questions={() => [{ key: 'amount', kind: 'amount', title: t('simplifier.askAmount'), quick: [5000, 20000, 50000, 100000] }, { key: 'cap', kind: 'slider', title: t('simplifier.askCap'), note: t('simplifier.askCapNote'), min: 10, max: 100, step: 5, unit: '%' }]}
      />
    );
  }
  const data = split.data;
  return (
    <Screen testID="simplifier-page" header={<Header onBack={goBack} />}>
      <Title title={t('simplifier.title')} note={t('simplifier.note')} />
      <View style={{ flexDirection: 'row', flexWrap: 'wrap', gap: 8, marginTop: 14 }}>
        {tickers.map((x) => <Chip key={x} on title={`${x} ×`} label={t('simplifier.removeOne', { name: x })} onPress={() => toggle(x)} />)}
      </View>
      {tickers.length ? <View style={{ flexDirection: 'row', gap: 10, marginTop: 12 }}><Btn small paired kind="second" title={t('simplifier.bySector')} testID="by-sector" style={{ flex: 1 }} onPress={() => router.push('/simplifier/sectors')} /><Btn small paired kind="second" title={t('simplifier.add')} testID="add-stock" style={{ flex: 1 }} onPress={() => router.push('/markets/stocks/list')} /></View> : null}
      {data ? <RefusedStocks refused={data.refused} /> : null}
      {!tickers.length ? <View style={{ gap: 14 }}><Txt color="muted">{t('simplifier.empty')}</Txt><Btn testID="by-sector" title={t('simplifier.bySector')} onPress={() => router.push('/simplifier/sectors')} /><Btn kind="second" testID="add-stock" title={t('simplifier.add')} onPress={() => router.push('/markets/stocks/list')} /></View> : (
        <View>
          <Group style={{ marginTop: 14 }}>
            <Row testID="split-amount" title={t('simplifier.amount')} note={isPlanSynced ? t('simplifier.fromPlan') : undefined} value={amount ? formatNumber(amount) : t('simplifier.typeAmount')} onPress={() => setEditing('amount')} />
            <Row title={t('simplifier.cap')} value={cap >= WHOLE ? t('simplifier.noCap') : formatPercent(cap)} onPress={() => setEditing('cap')} />
          </Group>
          {customAmount && planSyncedAmount > 0 && planSyncedAmount !== amount ? (
            <View style={{ alignItems: 'flex-start', marginTop: 8 }}>
              <Chip title={t('simplifier.resetToPlan', { amount: isolate(formatNumber(planSyncedAmount)) })} onPress={() => set({ amount: planSyncedAmount, customAmount: false })} />
            </View>
          ) : null}
          {tickers.length > 1 && tickers.length * cap < WHOLE ? <Hint text={t('simplifier.capFloor', { stocks: count('stock', tickers.length), n: isolate(formatPercent(WHOLE / tickers.length, { digits: 0 })) })} /> : null}
          {tickers.length < 2 ? <Panel><Txt weight="semibold" color="onPanel">{t('simplifier.needTwo')}</Txt><Txt color="panelMuted">{t('simplifier.needTwoNote')}</Txt></Panel>
            : !amount ? null : data ? <ModelTable split={data} /> : split.isError ? <Trouble error={split.error} retry={() => void split.refetch()} /> : <Bone height={320} radius={28} style={{ marginTop: 14 }} />}
          {data && tickers.length > 1 ? (
            <Disclosure title={t('common.howComputed')}>
              {data.fallback || data.correlated.fallback ? <Txt line={1.6}>{t('simplifier.methodFallback')}</Txt> : null}
              <Txt line={1.6}>{t('simplifier.simHow')}</Txt>
              <Txt line={1.6}>{t('simplifier.ccmHow')}</Txt>
              <Txt line={1.6}>{t('simplifier.expected')}</Txt>
              <Txt line={1.6}>{t('simplifier.safe', { rate: isolate(formatPercent(data.safeRate)) })}</Txt>
              <SourceLinks items={SIMPLIFIER_SOURCES} />
            </Disclosure>
          ) : null}
        </View>
      )}
      <Hint text={t('simplifier.foot')} />
    </Screen>
  );
}
