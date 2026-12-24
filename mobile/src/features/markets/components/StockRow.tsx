import type { StockRowDto } from '@meezan/core/contracts/market/StockRowDto';
import type { StockSort } from '@meezan/core/contracts/market/StockSort';
import { router } from 'expo-router';
import { memo } from 'react';
import { View } from 'react-native';
import { Change } from '@/components/ui/Change';
import { Icon } from '@/components/ui/icons/Icon';
import { Logo } from '@/components/ui/Logo';
import { Tap } from '@/components/ui/Tap';
import { Txt } from '@/components/ui/Txt';
import { formatNumber } from '@/lib/format/formatNumber';
import { formatPercent } from '@/lib/format/formatPercent';
import { useTheme } from '@/providers/useTheme';
import type { MetricText } from '../hooks/useMetricText';
import { sameRow } from '../hooks/sameRow';
import { ListName } from './ListName';

interface StockRowProps {
  row: StockRowDto;
  sort: StockSort;
  metric: MetricText | null;
  picked: boolean;
  pickLabel: string;
  onPick(ticker: string): void;
}

/** Logo, name, then the price in its own width: the name takes everything that is left. */
export const StockRow = memo(function StockRow({ row, metric, picked, pickLabel, onPick }: StockRowProps) {
  const { c } = useTheme();
  const price = row.price === undefined ? '—' : formatNumber(row.price);
  return (
    <View style={{ flexDirection: 'row', alignItems: 'center' }}>
      <Tap onPress={() => router.push(`/markets/stocks/${row.ticker}`)} scale={0.99} testID={`stock-${row.ticker}`} label={`${row.name}، ${row.ticker}، ${price}، ${row.changePct === undefined ? '' : formatPercent(row.changePct, { sign: true })}`} style={{ flex: 1, flexDirection: 'row', alignItems: 'center', gap: 10, minHeight: 72, paddingVertical: 9, paddingStart: 12 }}>
        <Logo path={row.logo} name={row.ticker} />
        <View style={{ flex: 1, minWidth: 0 }}>
          <ListName name={row.name} />
          <Txt size={14.5} color="muted" line={1.45}>{metric ? `${row.ticker}  ${price}` : row.ticker}</Txt>
        </View>
        <View style={{ flexShrink: 0, alignItems: 'flex-end' }}>
          <Txt size={16} weight="semibold" line={1.4} align="end">{metric ? metric.value : price}</Txt>
          {metric ? <Txt size={13} color="muted" align="end">{metric.note}</Txt> : <Change value={row.changePct} />}
        </View>
      </Tap>
      <Tap onPress={() => onPick(row.ticker)} scale={0.86} ripple={false} testID={`pick-${row.ticker}`} label={pickLabel} state={{ selected: picked }} style={{ width: 44, height: 56, alignItems: 'center', justifyContent: 'center' }}>
        <View style={{ width: 28, height: 28, borderRadius: 28, alignItems: 'center', justifyContent: 'center', backgroundColor: picked ? c.accent : c.raised }}><Icon name={picked ? 'check' : 'plus'} size={15} color={picked ? 'onAccent' : 'text'} /></View>
      </Tap>
    </View>
  );
}, sameRow);
