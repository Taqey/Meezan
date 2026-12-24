import type { ChartDto } from '@meezan/core/contracts/market/ChartDto';
import { daysBetween } from '@meezan/core/money/dates/daysBetween';
import { useState } from 'react';
import { View } from 'react-native';
import { Gesture, GestureDetector } from 'react-native-gesture-handler';
import Animated, { FadeIn, useReducedMotion } from 'react-native-reanimated';
import Svg, { Circle, Path } from 'react-native-svg';
import { useDates } from '@/lib/dates/useDates';
import { formatNumber } from '@/lib/format/formatNumber';
import { useLocale } from '@/providers/useLocale';
import { useTheme } from '@/providers/useTheme';
import { Change } from '../ui/Change';
import { Ltr } from '../ui/Ltr';
import { Txt } from '../ui/Txt';

const HEIGHT = 164;
const PAD = 14;

/** Price over a range. Drag to read a day. */
export function PriceChart({ chart }: { chart: ChartDto }) {
  const { c } = useTheme();
  const { t } = useLocale();
  const dates = useDates();
  const [width, setWidth] = useState(0);
  const [touched, setTouched] = useState<number | null>(null);
  const still = useReducedMotion();
  const { t: days, v: values } = chart;
  const first = days[0];
  const last = days[days.length - 1];
  if (!first || !last || values.length < 2) return <Txt size={14.5} color="muted">{t('chart.empty')}</Txt>;
  const span = daysBetween(first, last) || 1;
  const x = (day: string) => 6 + (daysBetween(first, day) / span) * (width - 12);
  const y = (v: number) => PAD + (1 - (v - chart.low) / (chart.high - chart.low || 1)) * (HEIGHT - PAD * 2);
  const up = chart.changePct >= 0;
  const color = up ? c.green : c.red;
  const line = days.map((d, i) => `${x(d).toFixed(1)} ${y(values[i] ?? 0).toFixed(1)}`).join('L');
  const read = (px: number) => {
    const want = ((px - 6) / (width - 12 || 1)) * span;
    let best = 0;
    days.forEach((d, i) => { if (Math.abs(daysBetween(first, d) - want) < Math.abs(daysBetween(first, days[best] ?? first) - want)) best = i; });
    setTouched(best);
  };
  const gesture = Gesture.Pan().runOnJS(true).minDistance(0).activeOffsetX([-4, 4]).failOffsetY([-12, 12]).onBegin((e) => read(e.x)).onUpdate((e) => read(e.x)).onFinalize(() => setTouched(null));
  const on = touched === null ? null : { day: days[touched] ?? last, value: values[touched] ?? 0 };
  const long = span > 300;
  const name = (day: string) => (long ? dates.monthYear(day) : first.slice(0, 4) === last.slice(0, 4) ? dates.plain(day) : dates.full(day));
  return (
    <View>
      <View style={{ flexDirection: 'row', justifyContent: 'space-between', alignItems: 'baseline', gap: 10 }}>
        <Txt size={16} color="muted" style={{ flex: 1 }}>{on ? dates.full(on.day) : t('chart.fromTo', { from: name(first), to: name(last) })}</Txt>
        {on ? <Txt size={18} weight="semibold">{formatNumber(on.value)}</Txt> : <Change value={chart.changePct} size={18} />}
      </View>
      <GestureDetector gesture={gesture}>
        <View accessible accessibilityRole="image" accessibilityLabel={t('chart.price')} testID="price-chart" onLayout={(e) => setWidth(e.nativeEvent.layout.width)} style={{ marginTop: 8 }}>
          <Ltr style={{ height: HEIGHT }}>
            {width > 0 ? (
              <Animated.View key={chart.range} entering={still ? undefined : FadeIn.duration(260)}><Svg width={width} height={HEIGHT}>
                <Path d={`M${line}L${x(last)} ${HEIGHT}L${x(first)} ${HEIGHT}Z`} fill={color} opacity={0.12} />
                <Path d={`M${line}`} fill="none" stroke={color} strokeWidth={2.5} strokeLinejoin="round" strokeLinecap="round" />
                {values.length < 9 ? days.map((d, i) => <Circle key={d} cx={x(d)} cy={y(values[i] ?? 0)} r={4} fill={color} />) : <Circle cx={x(last)} cy={y(values[values.length - 1] ?? 0)} r={4.5} fill={color} />}
                {on ? <><Path d={`M${x(on.day)} 0V${HEIGHT}`} stroke={c.text} strokeOpacity={0.35} /><Circle cx={x(on.day)} cy={y(on.value)} r={6} fill={color} stroke={c.surface} strokeWidth={2.5} /></> : null}
              </Svg></Animated.View>
            ) : null}
          </Ltr>
        </View>
      </GestureDetector>
      <Ltr style={{ flexDirection: 'row', justifyContent: 'space-between', marginTop: 4 }}>
        <Txt size={14.5} color="muted">{t('chart.low', { n: chart.low })}</Txt><Txt size={14.5} color="muted">{t('chart.high', { n: chart.high })}</Txt>
      </Ltr>
    </View>
  );
}
