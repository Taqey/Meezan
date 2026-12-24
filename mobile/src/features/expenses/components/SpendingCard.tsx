import type { BreakdownSliceDto } from '@meezan/core/contracts/money/BreakdownSliceDto';
import type { StatsUnit } from '@meezan/core/contracts/money/StatsUnit';
import { router } from 'expo-router';
import { useState } from 'react';
import { View } from 'react-native';
import { Donut } from '@/components/charts/Donut';
import { Legend } from '@/components/charts/Legend';
import { Bone } from '@/components/ui/Bone';
import { Card } from '@/components/ui/Card';
import { Tap } from '@/components/ui/Tap';
import { Txt } from '@/components/ui/Txt';
import type { CategoryBook } from '@/lib/expenses/useCategories';
import { useCategories } from '@/lib/expenses/useCategories';
import { formatPercent } from '@/lib/format/formatPercent';
import { buzz } from '@/lib/haptics/buzz';
import { useMoney } from '@/lib/preferences/useMoney';
import { useLocale } from '@/providers/useLocale';
import { useTheme } from '@/providers/useTheme';
import { REST, spendingSlices } from '../hooks/spendingSlices';
import type { SpendingSlice } from '../hooks/spendingSlices';
import { useBreakdown } from '../hooks/useBreakdown';

interface SpendingCardProps {
  unit: StatsUnit;
  period: string;
  total: number;
  /** Made-up numbers instead of the server's. */
  example?(book: CategoryBook, key: string, parentId?: number): BreakdownSliceDto[];
}

/** Where the money of the chosen period went. A slice opens into its parts and the centre goes back. */
export function SpendingCard({ unit, period, total, example }: SpendingCardProps) {
  const { c } = useTheme();
  const { t } = useLocale();
  const money = useMoney();
  const book = useCategories();
  const [path, setPath] = useState<readonly string[]>([]);
  const last = path[path.length - 1];
  const parentId = last === undefined || last === REST ? undefined : Number(last);
  const data = useBreakdown(unit, period, parentId, !example);
  const list = example ? example(book, period, parentId) : data.data;
  if (!list || !book.all.length) return <Card><Bone height={420} /></Card>;
  // While the next level loads, the old one stays on screen.
  const fits = parentId === undefined ? list.every((x) => book.byId(x.categoryId)?.parentId === undefined) : list.every((x) => book.byId(x.categoryId)?.parentId === parentId);
  const slices = fits ? spendingSlices(list, path, book, c, t('expenses.rest')) : [];
  const whole = slices.reduce((sum, x) => sum + x.value, 0) || 1;
  const nameOf = (key: string) => (key === REST ? t('expenses.rest') : (book.byId(Number(key))?.name ?? ''));
  const open = (x: SpendingSlice) => { if (x.opens) { buzz(); setPath([...path, x.key]); } else if (x.id !== undefined && !example) router.push({ pathname: '/expense/all', params: { categoryId: x.id } }); };
  const top = slices.filter((x) => x.key !== REST).sort((a, b) => b.value - a.value)[0];
  const share = (value: number) => { const p = Math.round((value / whole) * 100); return p ? formatPercent(p) : '<1%'; };
  return (
    <Card style={{ paddingTop: 8 }}>
      <View style={{ flexDirection: 'row', flexWrap: 'wrap', alignItems: 'center', gap: 4, minHeight: 44 }}>
        <Crumb title={t('expenses.whereDidItGo')} onPress={path.length ? () => setPath([]) : undefined} />
        {path.map((key, i) => <View key={key} style={{ flexDirection: 'row', gap: 4 }}><Txt size={18} weight="display" color="muted">{'‹'}</Txt><Crumb title={nameOf(key)} onPress={i < path.length - 1 ? () => setPath(path.slice(0, i + 1)) : undefined} /></View>)}
      </View>
      <Donut path={path} slices={slices.map((x) => ({ key: x.key, value: x.value, color: x.color, onPress: () => open(x) }))}>
        {last !== undefined ? (
          <Tap testID="donut-back" onPress={() => setPath(path.slice(0, -1))} ripple={false} label={`${t('expenses.goBack')}: ${nameOf(last)}`} style={{ alignItems: 'center', justifyContent: 'center', width: 116, height: 116 }}>
            <Txt size={15} weight="semibold" align="center" numberOfLines={1}>{nameOf(last)}</Txt><Txt size={24} weight="display" align="center">{money(whole)}</Txt><Txt size={14} weight="semibold" color="positive" align="center" underline>{t('expenses.goBack')}</Txt>
          </Tap>
        ) : top ? <View pointerEvents="none" style={{ alignItems: 'center' }}><Txt size={15} weight="semibold" align="center">{t('expenses.most')}</Txt><Txt size={21} weight="display" align="center">{top.name}</Txt><Txt size={15} weight="semibold" align="center">{share(top.value)}</Txt></View> : null}
      </Donut>
      <Legend items={slices.map((x) => ({ key: x.key, name: x.name, color: x.color, percent: share(x.value), value: money(x.value), onPress: x.opens || !example ? () => open(x) : undefined }))} />
      {slices.length || total ? null : <Txt align="center" color="muted">{t('expenses.allNone')}</Txt>}
    </Card>
  );
}

function Crumb({ title, onPress }: { title: string; onPress?: () => void }) {
  const text = <Txt size={18} weight="display" color={onPress ? 'positive' : 'text'}>{title}</Txt>;
  return onPress ? <Tap onPress={onPress} ripple={false} label={title} style={{ minHeight: 44, justifyContent: 'center' }}>{text}</Tap> : <View style={{ minHeight: 44, justifyContent: 'center' }}>{text}</View>;
}
