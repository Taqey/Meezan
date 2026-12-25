import type { GoldDto } from '@meezan/core/contracts/market/GoldDto';
import { View } from 'react-native';
import { Group } from '@/components/ui/Group';
import { Txt } from '@/components/ui/Txt';
import { formatNumber } from '@/lib/format/formatNumber';
import { useLocale } from '@/providers/useLocale';

/** As wide as the longest price, so the name keeps its line on a small phone. */
const NUMBER = { width: 66 } as const;

/** What a shop asks and what it pays, for every karat and the gold pound. */
export function GoldTable({ gold }: { gold: GoldDto }) {
  const { t } = useLocale();
  const pounds = (value: number | undefined) => (value === undefined ? t('common.notAvailable') : formatNumber(value, 0));
  const lines = [
    ...gold.karats.map((x) => ({ key: String(x.karat), title: t('gold.karat', { n: x.karat }), sell: x.sell, buy: x.buy })),
    { key: 'pound', title: t('gold.pound'), sell: gold.poundSell, buy: gold.poundBuy },
  ];
  return (
    <Group>
      <Line cells={[t('gold.gram'), t('gold.sell'), t('gold.buy')]} head />
      {lines.map((x) => <Line key={x.key} testID={`gold-${x.key}`} label={t('gold.line', { name: x.title, sell: pounds(x.sell), buy: pounds(x.buy) })} cells={[x.title, pounds(x.sell), pounds(x.buy)]} />)}
    </Group>
  );
}

function Line({ cells: [name, sell, buy], head, label, testID }: { cells: [string, string, string]; head?: boolean; label?: string; testID?: string }) {
  const size = head ? 14.5 : 16.5;
  const color = head ? 'muted' : 'text';
  return (
    <View accessible accessibilityLabel={label} testID={testID} style={{ flexDirection: 'row', alignItems: 'center', minHeight: head ? 46 : 54, paddingHorizontal: 16, gap: 8 }}>
      <Txt size={size} weight="semibold" color={color} style={{ flex: 1 }}>{name}</Txt>
      <Txt size={size} weight={head ? 'medium' : 'semibold'} color={color} align="end" style={NUMBER}>{sell}</Txt>
      <Txt size={size} weight={head ? 'medium' : 'semibold'} color={color} align="end" style={NUMBER}>{buy}</Txt>
    </View>
  );
}
