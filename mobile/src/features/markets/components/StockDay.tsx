import type { StockDetailDto } from '@meezan/core/contracts/market/StockDetailDto';
import { useId } from 'react';
import { View } from 'react-native';
import Svg, { Defs, LinearGradient, Rect, Stop } from 'react-native-svg';
import { Change } from '@/components/ui/Change';
import { Ltr } from '@/components/ui/Ltr';
import { Txt } from '@/components/ui/Txt';
import { useLocale } from '@/providers/useLocale';
import { useTheme } from '@/providers/useTheme';

/** Today between its lowest and highest price, with the open marked. */
export function StockDay({ stock }: { stock: StockDetailDto }) {
  const { c } = useTheme();
  const { t } = useLocale();
  const id = useId().replace(/[^a-zA-Z0-9]/g, '');
  const { low, high, open, price } = stock;
  const at = (v: number) => `${Math.max(0, Math.min(100, ((v - (low ?? 0)) / ((high ?? 0) - (low ?? 0) || 1)) * 100))}%` as const;
  return (
    <View>
      <View style={{ flexDirection: 'row', justifyContent: 'space-between', alignItems: 'baseline' }}><Txt size={16} color="muted">{t('stock.today')}</Txt><Change value={stock.changePct} size={18} /></View>
      {low && high && price ? (
        <View accessible accessibilityLabel={`${t('chart.low', { n: low })}، ${t('chart.high', { n: high })}`}>
          <Ltr style={{ height: 26, marginTop: 20, marginBottom: 10, marginHorizontal: 13, justifyContent: 'center' }}>
            <Svg width="100%" height={12}><Defs><LinearGradient id={id}><Stop offset="0" stopColor={c.red} /><Stop offset="0.5" stopColor={c.scaleMid} /><Stop offset="1" stopColor={c.green} /></LinearGradient></Defs><Rect width="100%" height={12} rx={6} fill={`url(#${id})`} /></Svg>
            {open ? <View style={{ position: 'absolute', start: at(open), width: 3, height: 20, marginStart: -1, borderRadius: 2, backgroundColor: c.text, opacity: 0.55 }} /> : null}
            <View style={{ position: 'absolute', start: at(price), width: 26, height: 26, marginStart: -13, borderRadius: 26, backgroundColor: c.text, borderWidth: 4, borderColor: c.surface }} />
          </Ltr>
          <Ltr style={{ flexDirection: 'row', justifyContent: 'space-between' }}><Txt size={14.5} color="muted">{t('chart.low', { n: low })}</Txt>{open ? <Txt size={14.5} color="muted">{t('stock.open', { n: open })}</Txt> : null}<Txt size={14.5} color="muted">{t('chart.high', { n: high })}</Txt></Ltr>
        </View>
      ) : <Txt size={14.5} color="muted">{t('stock.noToday')}</Txt>}
    </View>
  );
}
