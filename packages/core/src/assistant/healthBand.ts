import type { HealthBandCode } from './HealthBandCode';
import { HEALTH_BANDS } from './HEALTH_BANDS';

/** The group of a score out of 100. */
export function healthBand(score: number): HealthBandCode {
  return HEALTH_BANDS.findLast((band) => score >= band.from)?.code ?? 'weak';
}
