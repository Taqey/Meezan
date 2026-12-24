export interface SplitLine {
  /** Parts of the line on each side of the level, as path data. */
  above: string;
  below: string;
  /** The same parts closed down to the level. */
  aboveArea: string;
  belowArea: string;
}

interface Point { x: number; y: number }

const n = (v: number) => v.toFixed(1);

/**
 * Cuts a line where it crosses a level, so each side can have its own colour. `until` hides what lies beyond that x while the line draws itself.
 * This is geometry and not a clip path because Android keeps the first clip it draws, which left the line hidden for good.
 */
export function splitLine(points: readonly Point[], level: number, until = Infinity): SplitLine {
  const out: SplitLine = { above: '', below: '', aboveArea: '', belowArea: '' };
  let last: 'above' | 'below' | null = null;
  const add = (from: Point, to: Point) => {
    const side = (from.y + to.y) / 2 < level ? 'above' : 'below';
    out[side] += `${side === last ? '' : `M${n(from.x)} ${n(from.y)}`}L${n(to.x)} ${n(to.y)}`;
    out[`${side}Area`] += `M${n(from.x)} ${n(level)}L${n(from.x)} ${n(from.y)}L${n(to.x)} ${n(to.y)}L${n(to.x)} ${n(level)}Z`;
    last = side;
  };
  for (let i = 1; i < points.length; i++) {
    const from = points[i - 1]!;
    let to = points[i]!;
    if (from.x >= until) break;
    if (to.x > until) to = { x: until, y: from.y + ((to.y - from.y) * (until - from.x)) / (to.x - from.x) };
    if ((from.y - level) * (to.y - level) < 0) {
      const cross = { x: from.x + ((to.x - from.x) * (level - from.y)) / (to.y - from.y), y: level };
      add(from, cross);
      add(cross, to);
    } else add(from, to);
  }
  return out;
}
