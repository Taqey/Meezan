import { View } from 'react-native';
import { Icon } from '@/components/ui/icons/Icon';
import { LinkBtn } from '@/components/ui/LinkBtn';
import { Tap } from '@/components/ui/Tap';
import { Txt } from '@/components/ui/Txt';
import { useLocale } from '@/providers/useLocale';
import { useTheme } from '@/providers/useTheme';
import { noFilter } from '../hooks/stockFilter';
import type { StockFilter } from '../hooks/stockFilter';
import { useSectors } from '../hooks/useMarket';

/** What is filtering the list right now; each one can be taken off alone. */
export function ActiveFilters({ value, onChange }: { value: StockFilter; onChange(filter: StockFilter): void }) {
  const { c } = useTheme();
  const { t } = useLocale();
  const sectors = useSectors().data ?? [];
  const list: { name: string; without: StockFilter }[] = [
    ...(value.shariah ? [{ name: t('filter.shariah.yes'), without: { ...value, shariah: false } }] : []),
    ...value.size.map((s) => ({ name: t(`filter.size.${s}.on`), without: { ...value, size: value.size.filter((x) => x !== s) } })),
    ...(value.fair ? [{ name: t(`filter.fair.${value.fair}.on`), without: { ...value, fair: undefined } }] : []),
    ...(value.profit ? [{ name: t(`filter.profit.${value.profit}`), without: { ...value, profit: undefined } }] : []),
    ...(value.index ? [{ name: value.index, without: { ...value, index: undefined } }] : []),
    ...value.sectors.map((id) => ({ name: sectors.find((s) => s.id === id)?.name ?? '', without: { ...value, sectors: value.sectors.filter((x) => x !== id) } })),
  ];
  if (!list.length) return null;
  return (
    <View style={{ flexDirection: 'row', flexWrap: 'wrap', alignItems: 'center', gap: 8, marginBottom: 10 }}>
      {list.map((x) => <Tap key={x.name} onPress={() => onChange(x.without)} label={t('filter.remove', { name: x.name })} style={{ flexDirection: 'row', alignItems: 'center', gap: 8, minHeight: 44, paddingHorizontal: 14, borderRadius: 14, backgroundColor: c.field }}><Txt size={15} weight="semibold">{x.name}</Txt><Icon name="close" size={16} color="muted" /></Tap>)}
      {list.length > 2 ? <LinkBtn size={15} title={t('filter.clearAll')} onPress={() => onChange(noFilter)} /> : null}
    </View>
  );
}
