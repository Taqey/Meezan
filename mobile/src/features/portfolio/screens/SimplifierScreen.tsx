import { keepPreviousData, useQuery } from '@tanstack/react-query';
import { router, useLocalSearchParams } from 'expo-router';
import { View } from 'react-native';
import { Bone } from '@/components/ui/Bone';
import { Btn } from '@/components/ui/Btn';
import { Chip } from '@/components/ui/Chip';
import { Disclosure } from '@/components/ui/Disclosure';
import { Header } from '@/components/ui/Header';
import { Hint } from '@/components/ui/Hint';
import { Panel } from '@/components/ui/Panel';
import { Screen } from '@/components/ui/Screen';
import { SourceLinks } from '@/components/ui/SourceLinks';
import type { SourceItem } from '@/components/ui/SourceLinks';
import { Title } from '@/components/ui/Title';
import { Trouble } from '@/components/ui/Trouble';
import { Txt } from '@/components/ui/Txt';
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

const WHOLE = 100;
const SIMPLIFIER_SOURCES: readonly SourceItem[] = [
  { label: 'sources.eltonGruber', url: 'https://www.wiley.com/en-us/Modern+Portfolio+Theory+and+Investment+Analysis%2C+9th+Edition-p-9781118469941' },
  { label: 'sources.cfa', url: 'https://www.cfainstitute.org/' },
  { label: 'sources.cbe', url: 'https://www.cbe.org.eg/' },
];

/** The user picks the stocks; the app splits the monthly plan stocks budget automatically without any cap. */
export function SimplifierScreen() {
  const { t } = useLocale();
  const { amount: given } = useLocalSearchParams<{ amount?: string }>();
  const { tickers, toggle } = usePicks();
  const plan = usePlan().data;
  const planBase = plan ? (plan.monthly > 0 ? plan.monthly : plan.suggestedMonthly) : 0;
  const planSyncedAmount = planBase > 0 ? Math.round((planBase * (plan && plan.stocksPercent > 0 ? plan.stocksPercent : WHOLE)) / WHOLE) : 0;
  const amount = Number(given) > 0 ? Number(given) : planSyncedAmount;
  const split = useQuery({
    queryKey: [...keys.picks, 'split', tickers, amount, WHOLE],
    enabled: tickers.length > 1 && amount > 0,
    placeholderData: keepPreviousData,
    retry: false,
    queryFn: () => portfolioApi.optimize({ tickers, amount, capPercent: WHOLE }),
  });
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
        <View style={{ marginTop: 14 }}>
          {tickers.length < 2 ? <Panel><Txt weight="semibold" color="onPanel">{t('simplifier.needTwo')}</Txt><Txt color="panelMuted">{t('simplifier.needTwoNote')}</Txt></Panel>
            : !amount ? <Hint text={t('plan.warn.closeGapNote')} />
              : data ? <ModelTable split={data} /> : split.isError ? <Trouble error={split.error} retry={() => void split.refetch()} /> : <Bone height={320} radius={28} />}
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
