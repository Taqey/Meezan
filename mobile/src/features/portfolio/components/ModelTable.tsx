import type { OptimizeDto } from '@meezan/core/contracts/market/OptimizeDto';
import type { OptimizeModelDto } from '@meezan/core/contracts/market/OptimizeModelDto';
import { View } from 'react-native';
import { Panel } from '@/components/ui/Panel';
import { Txt } from '@/components/ui/Txt';
import { formatNumber } from '@/lib/format/formatNumber';
import { formatPercent } from '@/lib/format/formatPercent';
import { useLocale } from '@/providers/useLocale';
import { useTheme } from '@/providers/useTheme';

interface Line {
  key: string;
  title: string;
  values: [string, string];
  notes?: [string, string];
}

/** The same money by both models, side by side: shares of each stock, then what the whole is expected to do. */
export function ModelTable({ split }: { split: OptimizeDto }) {
  const { c } = useTheme();
  const { t, count } = useLocale();
  const both: [OptimizeModelDto, OptimizeModelDto] = [split, split.correlated];
  const each = (value: (m: OptimizeModelDto) => string): [string, string] => [value(both[0]), value(both[1])];
  const rowOf = (m: OptimizeModelDto, ticker: string) => m.rows.find((r) => r.ticker === ticker);
  const shares = (m: OptimizeModelDto, ticker: string) => { const r = rowOf(m, ticker); return r?.shares ? count('share', r.shares) : t((r?.percent ?? 0) > 0 ? 'simplifier.tooSmall' : 'simplifier.notIn'); };
  const stocks: Line[] = split.rows.map((r) => ({ key: r.ticker, title: r.name, values: each((m) => formatPercent(rowOf(m, r.ticker)?.percent ?? 0, { digits: 0 })), notes: each((m) => shares(m, r.ticker)) }));
  const money = (n: number) => formatNumber(Math.round(n));
  const totals: Line[] = [
    { key: 'used', title: t('simplifier.used'), values: each((m) => money(m.used)) },
    { key: 'cash', title: t('simplifier.cashLeft'), values: each((m) => money(m.cash)) },
    { key: 'return', title: t('simplifier.return'), values: each((m) => formatPercent(m.expectedReturn, { digits: 1 })) },
    { key: 'risk', title: t('simplifier.volatility'), values: each((m) => formatPercent(m.volatility, { digits: 1 })) },
    { key: 'sharpe', title: t('simplifier.sharpe'), values: each((m) => formatNumber(m.sharpe, 2, true)) },
  ];
  const names: [string, string] = [t('simplifier.sim'), t('simplifier.ccm')];
  const line = ({ key, title, values, notes }: Line, strong: boolean) => (
    <View key={key} accessible accessibilityLabel={`${title}. ${names.map((n, i) => `${n}: ${values[i]} ${notes?.[i] ?? ''}`).join('. ')}`} style={{ borderTopWidth: strong ? 2 : 1, borderTopColor: strong ? c.panelOutline : c.panelLine, paddingVertical: 10 }}>
      <Txt size={15.5} color="panelMuted">{title}</Txt>
      <View style={{ flexDirection: 'row', gap: 12, marginTop: 2 }}>
        {values.map((v, i) => <View key={i} style={{ flex: 1 }}><Txt size={19} weight="semibold" color="onPanel">{v}</Txt>{notes ? <Txt size={14.5} color="panelMuted">{notes[i]}</Txt> : null}</View>)}
      </View>
    </View>
  );
  return (
    <Panel>
      <View testID="models" style={{ flexDirection: 'row', gap: 12, paddingBottom: 10 }}>{names.map((n) => <Txt key={n} size={16} weight="display" color="onPanel" style={{ flex: 1 }}>{n}</Txt>)}</View>
      {stocks.map((x) => line(x, false))}
      {totals.map((x, i) => line(x, i === 0))}
    </Panel>
  );
}
