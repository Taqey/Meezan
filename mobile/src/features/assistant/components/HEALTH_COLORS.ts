import type { HealthBandCode } from '@meezan/core/assistant/HealthBandCode';
import type { Palette } from '@/lib/theme/palette';

/** One colour for each group, the same on every page. */
export const HEALTH_COLORS: Record<HealthBandCode, keyof Palette> = { weak: 'bandWeak', work: 'bandWork', good: 'bandGood', excellent: 'bandExcellent' };
