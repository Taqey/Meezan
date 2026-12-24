import { useState } from 'react';
import type { ReactNode } from 'react';
import { View } from 'react-native';
import { Gesture, GestureDetector } from 'react-native-gesture-handler';
import Svg, { Path } from 'react-native-svg';
import { useTween } from '@/lib/motion/useTween';
import type { Palette } from '@/lib/theme/palette';
import { useTheme } from '@/providers/useTheme';
import { arcPath } from './arcPath';

export interface Slice {
  key: string;
  value: number;
  color: string;
  onPress?: () => void;
}

interface Arc extends Slice {
  a: number;
  b: number;
  fade: number;
}

interface DonutProps {
  slices: readonly Slice[];
  /** Where we are in the tree. Going deeper opens the tapped slice to the full circle. */
  path?: readonly string[];
  children?: ReactNode;
  size?: number;
  back?: keyof Palette;
}

const toArcs = (slices: readonly Slice[]): Arc[] => {
  const total = slices.reduce((sum, s) => sum + s.value, 0) || 1;
  let at = 0;
  return slices.map((s) => { const arc = { ...s, a: at, b: at + s.value / total, fade: 1 }; at = arc.b; return arc; });
};

const HOME: readonly string[] = [];

/** Shares of a whole. It grows on first sight and zooms when its path changes. */
export function Donut({ slices, path = HOME, children, size = 228, back = 'surface' }: DonutProps) {
  const { c } = useTheme();
  const next = toArcs(slices);
  const key = `${path.join('/')}|${next.map((x) => `${x.key}:${x.b.toFixed(4)}`).join(',')}`;
  const [scene, setScene] = useState<{ key: string; arcs: Arc[]; path: readonly string[]; before: Arc[] | null; from: readonly string[] }>({ key, arcs: next, path, before: null, from: path });
  if (scene.key !== key) setScene({ key, arcs: next, path, before: scene.arcs, from: scene.path });
  const e = useTween(key, scene.before ? 340 : 420);
  const arcs = frame(scene, e, next);
  const tap = Gesture.Tap().runOnJS(true).onEnd(({ x, y }) => {
    const [dx, dy] = [(x / size) * 228 - 114, (y / size) * 228 - 114];
    if (Math.hypot(dx, dy) < 50 || Math.hypot(dx, dy) > 114) return;
    const share = (Math.atan2(dy, dx) / (Math.PI * 2) + 1.25) % 1;
    next.find((s) => share >= s.a && share < s.b)?.onPress?.();
  });
  return (
    <View style={{ width: size, height: size, alignSelf: 'center', marginVertical: 6 }}>
      <GestureDetector gesture={tap}><View collapsable={false}><Svg width={size} height={size} viewBox="0 0 228 228">
        {arcs.map((x, i) => <Path key={`${x.key}${i}`} d={arcPath(x.a, x.b)} fill={x.color} opacity={x.fade} stroke={c[back]} strokeWidth={arcs.length > 1 ? 2 : 0} strokeLinejoin="round" />)}
      </Svg></View></GestureDetector>
      <View pointerEvents="box-none" style={{ position: 'absolute', top: 50, bottom: 50, start: 50, end: 50, alignItems: 'center', justifyContent: 'center' }}>{children}</View>
    </View>
  );
}

function frame(scene: { before: Arc[] | null; path: readonly string[]; from: readonly string[] }, e: number, next: Arc[]): Arc[] {
  const { before, path, from } = scene;
  if (e >= 1) return next;
  if (!before) return next.map((x) => ({ ...x, a: x.a * e, b: x.b * e }));
  const deep = path.length - from.length;
  if (deep !== 0) {
    const [outer, inner] = deep > 0 ? [before, next] : [next, before];
    const key = deep > 0 ? path[path.length - 1] : from[path.length];
    const door = outer.find((x) => x.key === key) ?? { a: 0, b: 1 };
    const wide = door.b - door.a || 1;
    const open = deep > 0 ? e : 1 - e;
    const zoom = (x: number) => x + (Math.max(0, Math.min(1, (x - door.a) / wide)) - x) * open;
    return [
      ...outer.map((x) => ({ ...x, a: zoom(x.a), b: zoom(x.b) })),
      ...inner.map((x) => ({ ...x, a: zoom(door.a + x.a * wide), b: zoom(door.a + x.b * wide), fade: Math.min(1, open * 1.5) })),
    ];
  }
  return next.map((x) => { const old = before.find((z) => z.key === x.key) ?? { a: x.a, b: x.a }; return { ...x, a: old.a + (x.a - old.a) * e, b: old.b + (x.b - old.b) * e }; });
}
