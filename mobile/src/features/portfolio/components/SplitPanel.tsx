import type { OptimizeDto } from '@meezan/core/contracts/market/OptimizeDto';
import { View } from 'react-native';
import { Bar } from '@/components/ui/Bar';
import { Panel } from '@/components/ui/Panel';
import { RollingNumber } from '@/components/ui/RollingNumber';
import { Txt } from '@/components/ui/Txt';
import { formatNumber } from '@/lib/format/formatNumber';
import { formatPercent } from '@/lib/format/formatPercent';
import { useLocale } from '@/providers/useLocale';
import { useTheme } from '@/providers/useTheme';

/** How the amount falls on the chosen stocks: share, whole shares, cost, and the cash that is left. */
export function SplitPanel({ split }: { split: OptimizeDto }) {
  const { c } = useTheme();
  const { t, count } = useLocale();
  return (
    <Panel>
      <Txt weight="semibold" color="onPanel">{t('simplifier.used')}</Txt>
      <RollingNumber value={Math.round(split.used)} size={60} color="figureUp" />
      <Txt color="panelMuted">{t('simplifier.cash', { n: Math.round(split.cash) })}</Txt>
      {split.rows.map((r) => (
        <View key={r.ticker} accessible accessibilityLabel={`${r.name}: ${formatPercent(r.percent)}`} style={{ borderTopWidth: 1, borderTopColor: c.panelLine, paddingVertical: 10, marginTop: r === split.rows[0] ? 10 : 0, gap: 6 }}>
          <View style={{ flexDirection: 'row', justifyContent: 'space-between' }}><Txt weight="semibold" color="onPanel">{r.ticker}</Txt><Txt weight="semibold" color="onPanel">{formatPercent(r.percent)}</Txt></View>
          <Bar height={8} percent={r.percent} color="figureUp" track="panelButton" />
          <View style={{ flexDirection: 'row', justifyContent: 'space-between' }}><Txt color="onPanel">{r.shares ? count('share', r.shares) : t(r.percent > 0 ? 'simplifier.tooSmall' : 'simplifier.notIn')}</Txt><Txt weight="semibold" color="onPanel">{formatNumber(Math.round(r.cost))}</Txt></View>
        </View>
      ))}
    </Panel>
  );
}
