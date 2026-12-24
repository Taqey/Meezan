import { useState } from 'react';
import { View } from 'react-native';
import { Gesture, GestureDetector } from 'react-native-gesture-handler';
import Svg, { Circle, Path } from 'react-native-svg';
import { formatNumber } from '@/lib/format/formatNumber';
import { buzz } from '@/lib/haptics/buzz';
import { useTween } from '@/lib/motion/useTween';
import { useLocale } from '@/providers/useLocale';
import { useTheme } from '@/providers/useTheme';
import { Ltr } from '../ui/Ltr';
import { Txt } from '../ui/Txt';
import { scale } from './scale';
import type { Scale } from './scale';
import { TwoTone } from './TwoTone';

interface LineChartProps {
  points: readonly { key: string; label: string; name: string; value: number }[];
  average: number;
  selected: number;
  onSelect(index: number): void;
  label: string;
}

const HEIGHT = 240;
const PAD = { left: 48, right: 18, top: 40, bottom: 32 };

/** Periods against the average. Touch or drag to pick one; time runs left to right in both languages. */
export function LineChart({ points, average, selected, onSelect, label }: LineChartProps) {
  const { c } = useTheme();
  const { t } = useLocale();
  const [width, setWidth] = useState(0);
  const values = points.map((p) => p.value);
  const last = points.length - 1;
  const pick = (index: number) => {
    const next = Math.max(0, Math.min(last, index));
    if (next !== selected) { buzz(); onSelect(next); }
  };
  const at = (x: number) => pick(Math.round(((x - PAD.left) / (width - PAD.left - PAD.right || 1)) * last));
  const gesture = Gesture.Race(
    Gesture.Pan().runOnJS(true).activeOffsetX([-6, 6]).failOffsetY([-12, 12]).onUpdate((e) => at(e.x)),
    Gesture.Tap().runOnJS(true).onEnd((e) => at(e.x)),
  );
  const colorOf = (v: number) => (average > 0 && v > average ? c.red : c.green);
  const g = scale(values, width || 1, HEIGHT, PAD);
  // As many names as fit beside each other.
  const wide = Math.max(...points.map((p) => p.label.length)) * 6.5 + 6;
  const every = Math.max(1, Math.ceil((wide * last) / (width - PAD.left - PAD.right || 1)));
  const value = values[selected] ?? 0;
  const x = g.x(selected);
  const bubble = Math.max(64, formatNumber(value).length * 9 + 24);
  const place = (center: number, w: number, over = 0) => Math.max(-over, Math.min(width - w + over, center - w / 2));
  const thousands = (v: number) => (v >= 1000 ? t('chart.thousands', { n: formatNumber(v / 1000, 1) }) : formatNumber(v));
  return (
    <GestureDetector gesture={gesture}>
      <View
        accessible accessibilityRole="adjustable" accessibilityLabel={label} accessibilityValue={{ min: 0, max: last, now: selected, text: `${points[selected]?.name ?? ''}: ${formatNumber(value)}` }} accessibilityActions={[{ name: 'increment' }, { name: 'decrement' }]}
        onAccessibilityAction={(e) => pick(selected + (e.nativeEvent.actionName === 'increment' ? 1 : -1))} onLayout={(e) => setWidth(e.nativeEvent.layout.width)} testID="line-chart" style={{ marginTop: 8 }}
      >
        <Ltr style={{ height: HEIGHT }}>
          {width > 0 ? (
            <>
              <Svg width={width} height={HEIGHT}>
                {g.ticks.map((v) => <Path key={v} d={`M${PAD.left} ${g.y(v)}H${width}`} stroke={c.separator} />)}
                {average > 0 ? <Path d={`M${PAD.left} ${g.y(average)}H${width}`} stroke={c.text} strokeWidth={1.5} strokeDasharray="6 5" /> : null}
                <Path d={`M${x} 30V${HEIGHT - PAD.bottom}`} stroke={c.text} strokeOpacity={0.25} strokeWidth={1.5} />
                <Marks key={points.map((p) => p.key).join()} scale={g} values={values} average={average} width={width} colorOf={colorOf} />
                <Circle cx={x} cy={g.y(value)} r={8} fill={colorOf(value)} stroke={c.surface} strokeWidth={3} />
              </Svg>
              {g.ticks.map((v) => <Txt key={v} size={13} color="placeholder" align="end" numberOfLines={1} maxFontSizeMultiplier={1} style={{ position: 'absolute', start: 0, width: PAD.left - 7, top: g.y(v) - 10 }}>{thousands(v)}</Txt>)}
              {points.map((p, i) => ((last - i) % every === 0 || i === selected) && (i === selected || Math.abs(i - selected) >= every + (p.label.length + (points[selected]?.label.length ?? 0) > 13 ? 1 : 0)) ? (
                <Txt key={p.key} size={13} weight={i === selected ? 'semibold' : 'medium'} color={i === selected ? 'text' : 'placeholder'} align="center" numberOfLines={1} maxFontSizeMultiplier={1} style={{ position: 'absolute', width: 72, start: place(g.x(i), 72, 24), top: HEIGHT - 24 }}>{p.label}</Txt>
              ) : null)}
              <View style={{ position: 'absolute', top: 1, start: place(x, bubble), width: bubble, height: 29, borderRadius: 10, backgroundColor: c.primary, alignItems: 'center', justifyContent: 'center' }}>
                <Txt size={14.5} weight="semibold" color="onPrimary" align="center" maxFontSizeMultiplier={1}>{formatNumber(value)}</Txt>
              </View>
            </>
          ) : null}
        </Ltr>
      </View>
    </GestureDetector>
  );
}

/** Only the line draws itself in, so only the line is drawn again while it does. */
function Marks({ scale: g, values, average, width, colorOf }: { scale: Scale; values: readonly number[]; average: number; width: number; colorOf(value: number): string }) {
  const { c } = useTheme();
  const reveal = useTween('in', 420);
  return (
    <>
      <TwoTone scale={g} values={values} average={average} width={width} wash stroke={3.5} reveal={reveal} />
      {values.map((v, i) => <Circle key={i} cx={g.x(i)} cy={g.y(v)} r={4.5} fill={colorOf(v)} stroke={c.surface} strokeWidth={2} opacity={reveal * values.length > i ? 1 : 0} />)}
    </>
  );
}
