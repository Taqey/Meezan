import type { FundSort } from '@meezan/core/contracts/market/FundSort';
import { useLocalSearchParams } from 'expo-router';
import { useState } from 'react';
import { View } from 'react-native';
import { ListBones } from '@/components/ui/ListBones';
import { Title } from '@/components/ui/Title';
import { Trouble } from '@/components/ui/Trouble';
import { Txt } from '@/components/ui/Txt';
import { useLocale } from '@/providers/useLocale';
import { BarBtn } from '../components/BarBtn';
import { FundRow } from '../components/FundRow';
import { MarketList } from '../components/MarketList';
import { NothingFound } from '../components/NothingFound';
import { SortSheet } from '../components/SortSheet';
import { useFundCategories, useFundPages } from '../hooks/useMarket';
import { useMetricText } from '../hooks/useMetricText';

const SORTS: readonly FundSort[] = ['returnYtd', 'fee', 'name'];

export function FundListScreen() {
  const { t, count } = useLocale();
  const { category, shariah, q } = useLocalSearchParams<{ category?: string; shariah?: string; q?: string }>();
  const [sort, setSort] = useState<FundSort>('returnYtd');
  const [sheet, setSheet] = useState(false);
  const metrics = useMetricText();
  const here = useFundCategories().data?.find((x) => x.slug === category);
  const pages = useFundPages({ category, q, shariah: shariah === undefined ? undefined : shariah === '1', sort });
  const rows = pages.data?.pages.flatMap((p) => p.items) ?? [];
  const kind = shariah === undefined ? '' : `${t(shariah === '1' ? 'fund.shariah' : 'fund.conventional')} · `;
  const top = (
    <View>
      <Title title={here?.name ?? t('markets.funds')} />
      <View style={{ marginTop: 14, marginBottom: 10 }}><BarBtn icon="sort" testID="open-sort" title={t(`sort.${sort}.short`)} label={t('sort.label', { name: t(`sort.${sort}`) })} onPress={() => setSheet(true)} /></View>
      {pages.data ? <View style={{ flexDirection: 'row', flexWrap: 'wrap', justifyContent: 'space-between', columnGap: 10, marginBottom: 8, marginHorizontal: 2 }}><Txt size={14.5} color="muted">{kind}{count('fund', pages.data.pages[0]?.totalItems ?? 0)}</Txt><Txt size={14.5} color="muted">{t('fund.past')}</Txt></View> : null}
      {category?.startsWith('sector') ? <Txt testID="sector-shariah-disclaimer" size={14} color="muted" style={{ marginBottom: 10, marginHorizontal: 2 }}>{t('sector.shariahDisclaimer')}</Txt> : null}
      <SortSheet open={sheet} onClose={() => setSheet(false)} value={sort} onChange={(key: FundSort) => setSort(key)} options={SORTS.map((key) => ({ key, title: t(`sort.${key}`), note: t(`sort.${key}.note`) }))} />
    </View>
  );
  const empty = pages.isPending ? <ListBones rows={8} rowHeight={72} /> : pages.isError ? <Trouble error={pages.error} retry={() => void pages.refetch()} /> : <NothingFound title={t('fund.none')} ways={[]} />;
  return (
    <MarketList
      items={rows} keyOf={(x) => x.code} top={top} empty={empty} endText={t('stocks.end')} more={{ has: pages.hasNextPage, loading: pages.isFetchingNextPage, load: () => void pages.fetchNextPage() }}
      row={(x) => <FundRow row={x} metric={metrics.fund(x.metric, sort)} note={t('metric.returnYtd')} />}
    />
  );
}
