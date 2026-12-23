import { useId } from 'react';
import { ClipPath, Defs, G, Path, Rect } from 'react-native-svg';
import { useTheme } from '@/providers/useTheme';
import type { Scale } from './scale';

/** A line that is red above the average and green below it. */
export function TwoTone({ scale, values, average, width, height, wash, stroke = 2.5, reveal = 1 }: { scale: Scale; values: readonly number[]; average: number; width: number; height: number; wash?: boolean; stroke?: number; reveal?: number }) {
  const { c } = useTheme();
  const id = useId().replace(/[^a-zA-Z0-9]/g, '');
  const y = scale.y(average);
  const area = `${scale.line}L${scale.x(values.length - 1)} ${y}L${scale.x(0)} ${y}Z`;
  const line = { d: scale.line, fill: 'none', strokeWidth: stroke, strokeLinecap: 'round', strokeLinejoin: 'round' } as const;
  const shown = (width + 18) * reveal;
  return (
    <>
      <Defs>
        <ClipPath id={`${id}a`}><Rect x={-9} y={-20} width={shown} height={y + 20} /></ClipPath>
        <ClipPath id={`${id}b`}><Rect x={-9} y={y} width={shown} height={height} /></ClipPath>
      </Defs>
      <G clipPath={`url(#${id}a)`}>{wash ? <Path d={area} fill={c.red} opacity={0.16} /> : null}<Path {...line} stroke={c.red} /></G>
      <G clipPath={`url(#${id}b)`}>{wash ? <Path d={area} fill={c.green} opacity={0.16} /> : null}<Path {...line} stroke={c.green} /></G>
    </>
  );
}
