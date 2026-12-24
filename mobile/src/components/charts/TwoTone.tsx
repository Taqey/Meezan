import { Path } from 'react-native-svg';
import { useTheme } from '@/providers/useTheme';
import type { Scale } from './scale';
import { splitLine } from './splitLine';

/** A line that is red above the average and green below it, and all green while there is no average yet. */
export function TwoTone({ scale, values, average, width, wash, stroke = 2.5, reveal = 1 }: { scale: Scale; values: readonly number[]; average: number; width: number; wash?: boolean; stroke?: number; reveal?: number }) {
  const { c } = useTheme();
  const parts = splitLine(values.map((v, i) => ({ x: scale.x(i), y: scale.y(v) })), scale.y(average), reveal >= 1 ? Infinity : width * reveal);
  const over = average > 0 ? c.red : c.green;
  const line = { fill: 'none', strokeWidth: stroke, strokeLinecap: 'round', strokeLinejoin: 'round' } as const;
  return (
    <>
      {wash && parts.aboveArea ? <Path d={parts.aboveArea} fill={over} opacity={0.16} /> : null}
      {wash && parts.belowArea ? <Path d={parts.belowArea} fill={c.green} opacity={0.16} /> : null}
      {parts.above ? <Path {...line} d={parts.above} stroke={over} /> : null}
      {parts.below ? <Path {...line} d={parts.below} stroke={c.green} /> : null}
    </>
  );
}
