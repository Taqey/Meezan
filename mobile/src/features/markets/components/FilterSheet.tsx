import type { FacetDto } from '@meezan/core/contracts/market/FacetDto';
import type { SizeBand } from '@meezan/core/contracts/market/SizeBand';
import { useState } from 'react';
import type { ReactNode } from 'react';
import { View } from 'react-native';
import { BottomSheet } from '@/components/ui/BottomSheet';
import { Btn } from '@/components/ui/Btn';
import { Chip } from '@/components/ui/Chip';
import { LinkBtn } from '@/components/ui/LinkBtn';
import { ListBones } from '@/components/ui/ListBones';
import { Txt } from '@/components/ui/Txt';
import type { TextKey } from '@/lib/i18n/types';
import { useLocale } from '@/providers/useLocale';
import { filterCount, noFilter, stockQuery } from '../hooks/stockFilter';
import type { StockFilter, StockScope } from '../hooks/stockFilter';
import { useFacets, useStockCount } from '../hooks/useMarket';

interface FilterSheetProps {
  open: boolean;
  onClose(): void;
  scope: StockScope;
  search: string;
  value: StockFilter;
  onApply(filter: StockFilter): void;
}

const flip = <T,>(list: readonly T[], item: T): T[] => (list.includes(item) ? list.filter((x) => x !== item) : [...list, item]);

/** Every choice carries how many stocks it leaves, and the button says the result before it is pressed. */
export function FilterSheet({ open, onClose, scope, search, value, onApply }: FilterSheetProps) {
  const { t, count } = useLocale();
  const [draft, setDraft] = useState(value);
  const query = stockQuery(scope, draft, search);
  const facets = useFacets(query, open).data;
  const total = useStockCount(query, open).data;
  const set = (change: Partial<StockFilter>) => setDraft({ ...draft, ...change });
  const group = (title: string, note: string | null, without: number, chips: ReactNode) => (
    <View key={title} accessibilityRole="radiogroup" accessibilityLabel={title} style={{ paddingTop: 8, paddingBottom: 14 }}>
      <Txt accessibilityRole="header" size={18} weight="display">{title}</Txt>
      {note ? <Txt size={14.5} color="muted">{note}</Txt> : null}
      {without ? <Txt size={14.5} color="muted">{t('filter.without', { stocks: count('stock', without) })}</Txt> : null}
      <View style={{ flexDirection: 'row', flexWrap: 'wrap', gap: 8, marginTop: 8 }}>{chips}</View>
    </View>
  );
  const chips = (list: readonly FacetDto[], name: (f: FacetDto) => string, isOn: (key: string) => boolean, tap: (key: string) => void, many?: boolean) => list.filter((f) => f.count > 0 || isOn(f.key)).map((f) => <Chip key={f.key} testID={`filter-${f.key}`} surface="sheetField" many={many} title={name(f)} extra={String(f.count)} on={isOn(f.key)} onPress={() => tap(f.key)} />);
  return (
    <BottomSheet
      open={open} onClose={onClose} title={t('filter.title')} tall
      footer={<View style={{ flexDirection: 'row', alignItems: 'center', gap: 8 }}><Btn testID="apply-filter" style={{ flex: 1 }} paired size={17} disabled={total === 0} title={total === undefined ? t('common.wait') : total ? t('filter.show', { stocks: count('stock', total) }) : t('filter.none')} onPress={() => { onApply(draft); onClose(); }} /><LinkBtn title={t('filter.clearAll')} disabled={!filterCount(draft)} onPress={() => setDraft(noFilter)} /></View>}
    >
      {!facets ? <ListBones rows={6} /> : (
        <>
          {scope.shariah ? null : group(t('filter.shariah'), t('filter.shariah.note'), 0, <Chip many surface="sheetField" testID="filter-shariah" title={t('filter.shariah.yes')} extra={String(facets.shariah)} on={draft.shariah} onPress={() => set({ shariah: !draft.shariah })} />)}
          {group(t('filter.size'), t('filter.size.note'), facets.withoutSize, chips(facets.size, (f) => t(`filter.size.${f.key}` as TextKey), (k) => draft.size.includes(k as SizeBand), (k) => set({ size: flip(draft.size, k as SizeBand) }), true))}
          {group(t('filter.fair'), t('filter.fair.note'), facets.withoutFairValue, chips(facets.fair, (f) => t(`filter.fair.${f.key}` as TextKey), (k) => draft.fair === k, (k) => set({ fair: draft.fair === k ? undefined : (k as 'below' | 'above') })))}
          {group(t('filter.profit'), t('filter.profit.note'), facets.withoutProfit, chips(facets.profit, (f) => t(`filter.profit.${f.key}` as TextKey), (k) => draft.profit === k, (k) => set({ profit: draft.profit === k ? undefined : (k as 'profit' | 'loss') })))}
          {scope.index ? null : group(t('filter.index'), null, 0, chips(facets.index, (f) => f.name ?? f.key, (k) => draft.index === k, (k) => set({ index: draft.index === k ? undefined : k })))}
          {scope.sectorId !== undefined ? null : group(t('filter.sector'), null, 0, chips(facets.sector, (f) => f.name ?? f.key, (k) => draft.sectors.includes(Number(k)), (k) => set({ sectors: flip(draft.sectors, Number(k)) }), true))}
        </>
      )}
    </BottomSheet>
  );
}
