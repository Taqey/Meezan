import { View } from 'react-native';
import { Tap } from '@/components/ui/Tap';
import { Txt } from '@/components/ui/Txt';
import { useMoney } from '@/lib/preferences/useMoney';
import { useLocale } from '@/providers/useLocale';
import { useTheme } from '@/providers/useTheme';
import type { PeriodView } from '../hooks/useStatsView';

/** The same periods as plain numbers, newest first. */
export function PeriodTable({ periods, average, selected, onSelect }: { periods: readonly PeriodView[]; average: number; selected: number; onSelect(index: number): void }) {
  const { c } = useTheme();
  const { t } = useLocale();
  const money = useMoney();
  const max = Math.max(...periods.map((p) => p.value), 1);
  const key = (color: string, text: string) => <View style={{ flexDirection: 'row', alignItems: 'center', gap: 7 }}><View style={{ width: 12, height: 12, borderRadius: 4, backgroundColor: color }} /><Txt size={14.5} color="muted">{text}</Txt></View>;
  return (
    <View>
      <View style={{ flexDirection: 'row', gap: 18, marginTop: 10, marginBottom: 4 }}>{key(c.red, t('expenses.above'))}{key(c.green, t('expenses.below'))}</View>
      {periods.map((p, i) => (
        <Tap key={p.key} onPress={() => onSelect(i)} scale={0.99} label={`${p.name}: ${money(p.value)}`} state={{ selected: i === selected }} style={{ flexDirection: 'row', alignItems: 'center', gap: 12, minHeight: 48, borderRadius: 12, paddingHorizontal: 8, marginHorizontal: -8, backgroundColor: i === selected ? c.bg : 'transparent' }}>
          <Txt size={16} weight="semibold" style={{ width: 92 }}>{p.label}</Txt>
          <View style={{ flex: 1 }}><View style={{ height: 12, borderRadius: 6, width: `${Math.max(3, (p.value / max) * 100)}%`, backgroundColor: p.value > average ? c.red : c.green }} /></View>
          <Txt size={16} weight="semibold" align="end" style={{ minWidth: 62 }}>{money(p.value)}</Txt>
        </Tap>
      )).reverse()}
    </View>
  );
}
