import type { StockSort } from '@meezan/core/contracts/market/StockSort';
import { router, useLocalSearchParams } from 'expo-router';
import { useMemo, useState } from 'react';
import { View } from 'react-native';
import { Treemap } from '@/components/charts/Treemap';
import { Field } from '@/components/ui/Field';
import { ListBones } from '@/components/ui/ListBones';
import { Title } from '@/components/ui/Title';
import { Trouble } from '@/components/ui/Trouble';
import { Txt } from '@/components/ui/Txt';
import { useSettled } from '@/lib/motion/useSettled';
import { usePicks } from '@/lib/portfolio/usePicks';
import { useLocale } from '@/providers/useLocale';
import { ActiveFilters } from '../components/ActiveFilters';
import { ChartCard } from '../components/ChartCard';
import { BarBtn } from '../components/BarBtn';
import { FilterSheet } from '../components/FilterSheet';
import { MarketList } from '../components/MarketList';
import { NothingFound } from '../components/NothingFound';
import { SortSheet } from '../components/SortSheet';
import { StockRow } from '../components/StockRow';
import { ViewSwitch } from '../components/ViewSwitch';
import { indexName } from '../hooks/indexName';
import { useMarketView } from '../hooks/marketViewStore';
import { filterCount, noFilter, stockQuery } from '../hooks/stockFilter';
import type { StockScope } from '../hooks/stockFilter';
import { useFacets, useIndices, useMap, useSectors, useStockCount, useStockPages } from '../hooks/useMarket';
import { useMetricText } from '../hooks/useMetricText';

const SORTS: readonly StockSort[] = ['name', 'rise', 'fall', 'size', 'fairValue', 'pe'];

/** One list for every way in: compliant, one sector, one index, or all. */
export function StockListScreen() {
  const { t, count } = useLocale();
  const params = useLocalSearchParams<{ shariah?: string; sectorId?: string; index?: string; q?: string }>();
  const scope = useMemo<StockScope>(() => ({ shariah: params.shariah === '1' || undefined, sectorId: params.sectorId ? Number(params.sectorId) : undefined, index: params.index }), [params.index, params.sectorId, params.shariah]);
  const [search, setSearch] = useState(params.q ?? '');
  const [sort, setSort] = useState<StockSort>('name');
  const [filter, setFilter] = useState(noFilter);
  const [sheet, setSheet] = useState<'sort' | 'filter' | null>(null);
  const settled = useSettled(search);
  const { map: wantsMap } = useMarketView();
  const picks = usePicks();
  const metrics = useMetricText();
  const sector = useSectors().data?.find((s) => s.id === scope.sectorId);
  const index = useIndices().data?.find((i) => i.code === scope.index);
  const group = scope.sectorId !== undefined || scope.index !== undefined;
  const map = group && wantsMap && !settled && !filterCount(filter);
  const tiles = useMap(scope.index !== undefined ? `index:${scope.index}` : `sector:${scope.sectorId}`, map);
  const query = stockQuery(scope, filter, settled);
  const pages = useStockPages({ ...query, sort }, !map);
  const whole = useStockCount(stockQuery(scope, noFilter)).data;
  const facets = useFacets(query, sheet === 'sort').data;
  const rows = pages.data?.pages.flatMap((p) => p.items) ?? [];
  const total = pages.data?.pages[0]?.totalItems ?? 0;
  const filters = filterCount(filter);
  const title = scope.shariah ? t('stocks.shariah') : scope.sectorId !== undefined ? (sector?.name ?? '') : scope.index !== undefined ? indexName(scope.index, index?.name ?? scope.index) : t('stocks.all');
  const without = (key: StockSort) => { const n = key === 'size' ? facets?.withoutSize : key === 'fairValue' ? facets?.withoutFairValue : key === 'pe' ? facets?.withoutPe : 0; return n ? t('sort.without', { stocks: count('stock', n) }) : undefined; };
  const top = (
    <View>
      <Title title={title} />
      {index?.chartRanges?.length ? <View style={{ marginBottom: 12 }}><ChartCard kind="indices" code={index.code} ranges={index.chartRanges} /></View> : null}
      {group ? <ViewSwitch /> : null}
      {map ? null : <View style={{ marginTop: group ? -8 : 2, marginBottom: 12 }}><Field testID="search" label={t('stocks.search')} value={search} onChange={setSearch} returnKeyType="search" /></View>}
      <View style={{ flexDirection: 'row', gap: 8, marginBottom: 10 }}>
        {map ? null : <BarBtn grow icon="sort" testID="open-sort" title={t(`sort.${sort}.short`)} label={t('sort.label', { name: t(`sort.${sort}`) })} onPress={() => setSheet('sort')} />}
        <BarBtn icon="filter" testID="open-filter" title={filters ? `${t('filter.button')} ${filters}` : t('filter.button')} label={filters ? t('filter.on', { n: filters }) : t('filter.button')} on={filters > 0} onPress={() => setSheet('filter')} />
      </View>
      <ActiveFilters value={filter} onChange={setFilter} />
      {map ? (tiles.data ? <Treemap tiles={tiles.data} lead="key" onPress={(ticker) => router.push(`/markets/stocks/${ticker}`)} onRest={() => useMarketView.getState().set(false)} /> : tiles.isError ? <Trouble error={tiles.error} retry={() => void tiles.refetch()} /> : <ListBones rows={6} />) : pages.data ? (
        <View style={{ flexDirection: 'row', flexWrap: 'wrap', justifyContent: 'space-between', columnGap: 10, marginBottom: 8, marginHorizontal: 2 }}>
          <Txt size={14.5} color="muted" accessibilityLiveRegion="polite">{whole !== undefined && total < whole ? t('stocks.countOf', { stocks: count('stock', total), n: whole }) : count('stock', total)}</Txt><Txt size={14.5} color="muted">{t('markets.study')}</Txt>
        </View>
      ) : null}
      <SortSheet open={sheet === 'sort'} onClose={() => setSheet(null)} value={sort} onChange={(key: StockSort) => setSort(key)} options={SORTS.map((key) => ({ key, title: t(`sort.${key}`), note: t(`sort.${key}.note`), without: without(key) }))} />
      <FilterSheet key={String(sheet === 'filter')} open={sheet === 'filter'} onClose={() => setSheet(null)} scope={scope} search={settled} value={filter} onApply={setFilter} />
    </View>
  );
  const ways = [...(filters ? [{ title: t('stocks.clearFilter'), onPress: () => setFilter(noFilter) }] : []), ...(settled ? [{ title: t('markets.clearSearch'), onPress: () => setSearch('') }] : [])];
  const empty = map ? null : pages.isPending ? <ListBones rows={8} rowHeight={72} /> : pages.isError ? <Trouble error={pages.error} retry={() => void pages.refetch()} /> : <NothingFound title={t(filters ? 'stocks.noneFiltered' : 'stocks.noneNamed')} ways={ways} />;
  return (
    <MarketList
      items={map ? [] : rows} keyOf={(x) => x.ticker} top={top} empty={empty} endText={`${t('stocks.end')} ${t('markets.delayed')}`} more={{ has: !map && pages.hasNextPage, loading: pages.isFetchingNextPage, load: () => void pages.fetchNextPage() }}
      row={(x) => <StockRow row={x} sort={sort} metric={metrics.stock(x, sort)} picked={picks.has(x.ticker)} pickLabel={picks.label(x.ticker, x.name)} onPick={picks.toggle} />}
    />
  );
}
