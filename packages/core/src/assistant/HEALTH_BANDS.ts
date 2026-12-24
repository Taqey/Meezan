import type { HealthBandCode } from './HealthBandCode';

/** The four groups of the score out of 100, lowest first. `to` is the last whole score inside. */
export const HEALTH_BANDS: readonly { code: HealthBandCode; from: number; to: number }[] = [
  { code: 'weak', from: 0, to: 39 },
  { code: 'work', from: 40, to: 59 },
  { code: 'good', from: 60, to: 79 },
  { code: 'excellent', from: 80, to: 100 },
];
