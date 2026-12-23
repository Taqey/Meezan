import type { Palette } from '@/lib/theme/palette';

/** Tile colour by today's change. */
export function heatColor(change: number | undefined): keyof Palette {
  if (change === undefined || Math.abs(change) < 0.005) return 'heatFlat';
  if (change > 0) return change >= 3 ? 'heatUp3' : change >= 0.5 ? 'heatUp2' : 'heatUp1';
  return change <= -3 ? 'heatDown3' : change <= -0.5 ? 'heatDown2' : 'heatDown1';
}
