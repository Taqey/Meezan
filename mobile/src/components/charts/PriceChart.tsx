import type { ChartDto } from '@meezan/core/contracts/market/ChartDto';
import { daysBetween } from '@meezan/core/money/dates/daysBetween';
import { useMemo, useState } from 'react';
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
import { groupMarks } from './groupMarks';
import { useChartEventText } from './useChartEventText';

const HEIGHT = 164;
const PAD = 14;
/** Marks stand under the line, and a finger this near reads the event. */
const MARK_Y = HEIGHT - 7;
const APART = 14;
const REACH = 9;
const MOST_READ = 2;

/** Price over a range. Drag to read a day, or what happened to the share on it. */
export function PriceChart({ chart }: { chart: ChartDto }) {
  const { c } = useTheme();
  const { t } = useLocale();
  const dates = useDates();
  const [width, setWidth] = useState(0);
  const [touched, setTouched] = useState<{ at: number; markX?: number } | null>(null);
  const still = useReducedMotion();
  const eventText = useChartEventText();
  const events = useMemo(() => chart.events ?? [], [chart.events]);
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
  const marks = groupMarks(events, (e) => x(e.t), APART);
  const read = (px: number) => {
    const near = marks.find((m) => Math.abs(m.x - px) <= REACH);
    const want = (((near?.x ?? px) - 6) / (width - 12 || 1)) * span;
    let best = 0;
    days.forEach((d, i) => { if (Math.abs(daysBetween(first, d) - want) < Math.abs(daysBetween(first, days[best] ?? first) - want)) best = i; });
    setTouched({ at: best, markX: near?.x });
  };
  const gesture = Gesture.Pan().runOnJS(true).minDistance(0).activeOffsetX([-4, 4]).failOffsetY([-12, 12]).onBegin((e) => read(e.x)).onUpdate((e) => read(e.x)).onFinalize(() => setTouched(null));
  const on = touched === null ? null : { day: days[touched.at] ?? last, value: values[touched.at] ?? 0 };
  const mark = touched?.markX === undefined ? undefined : marks.find((m) => m.x === touched.markX);
  const long = span > 300;
  const spoken = events.length ? `${t('chart.price')}. ${t('chart.events', { list: events.map((e) => `${dates.full(e.t)}: ${eventText(e)}`).join('، ') })}` : t('chart.price');
  const name = (day: string) => (long ? dates.monthYear(day) : first.slice(0, 4) === last.slice(0, 4) ? dates.plain(day) : dates.full(day));
  return (
    <View>
      <View style={{ flexDirection: 'row', justifyContent: 'space-between', alignItems: 'baseline', gap: 10 }}>
        <Txt size={16} color="muted" style={{ flex: 1 }}>{on ? dates.full(on.day) : t('chart.fromTo', { from: name(first), to: name(last) })}</Txt>
        {on ? <Txt size={18} weight="semibold">{formatNumber(on.value)}</Txt> : <Change value={chart.changePct} size={18} />}
      </View>
      <GestureDetector gesture={gesture}>
        <View accessible accessibilityRole="image" accessibilityLabel={spoken} testID="price-chart" onLayout={(e) => setWidth(e.nativeEvent.layout.width)} style={{ marginTop: 8 }}>
          <Ltr style={{ height: HEIGHT }}>
            {width > 0 ? (
              <Animated.View key={chart.range} entering={still ? undefined : FadeIn.duration(260)}><Svg width={width} height={HEIGHT}>
                <Path d={`M${line}L${x(last)} ${HEIGHT}L${x(first)} ${HEIGHT}Z`} fill={color} opacity={0.12} />
                <Path d={`M${line}`} fill="none" stroke={color} strokeWidth={2.5} strokeLinejoin="round" strokeLinecap="round" />
                {values.length < 9 ? days.map((d, i) => <Circle key={d} cx={x(d)} cy={y(values[i] ?? 0)} r={4} fill={color} />) : <Circle cx={x(last)} cy={y(values[values.length - 1] ?? 0)} r={4.5} fill={color} />}
                {marks.map((m) => <Circle key={m.x} testID="chart-mark" cx={m.x} cy={MARK_Y} r={m === mark ? 5 : 3.5} fill={m === mark ? c.text : c.surface} stroke={c.text} strokeWidth={1.5} strokeOpacity={m === mark ? 1 : 0.7} />)}
                {on ? <><Path d={`M${x(on.day)} 0V${HEIGHT}`} stroke={c.text} strokeOpacity={0.35} /><Circle cx={x(on.day)} cy={y(on.value)} r={6} fill={color} stroke={c.surface} strokeWidth={2.5} /></> : null}
              </Svg></Animated.View>
            ) : null}
          </Ltr>
        </View>
      </GestureDetector>
      <View style={{ minHeight: events.length ? 42 : undefined, marginTop: 4 }}>
      {mark ? <Txt testID="chart-event" size={14.5} weight="semibold" line={1.4}>{mark.events.slice(-MOST_READ).map((e) => (e.t === on?.day ? eventText(e) : `${dates.plain(e.t)}: ${eventText(e)}`)).join(' ')}</Txt> : <Ltr style={{ flexDirection: 'row', justifyContent: 'space-between' }}>
        <Txt size={14.5} color="muted">{t('chart.low', { n: chart.low })}</Txt><Txt size={14.5} color="muted">{t('chart.high', { n: chart.high })}</Txt>
      </Ltr>}
      </View>
    </View>
  );
}
