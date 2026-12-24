import { expect, it } from 'vitest';
import { HEALTH_BANDS } from '../src/assistant/HEALTH_BANDS';
import { healthBand } from '../src/assistant/healthBand';

it.each([[0, 'weak'], [39, 'weak'], [40, 'work'], [59, 'work'], [60, 'good'], [79, 'good'], [80, 'excellent'], [100, 'excellent']])('puts %i in %s', (score, band) => {
  expect(healthBand(score)).toBe(band);
});

it('covers 0 to 100 without a hole or an overlap', () => {
  expect(HEALTH_BANDS.flatMap(({ from, to }) => Array.from({ length: to - from + 1 }, (_, i) => from + i))).toEqual(Array.from({ length: 101 }, (_, i) => i));
});

it('keeps a score outside the range in the nearest group', () => {
  expect([healthBand(-1), healthBand(101)]).toEqual(['weak', 'excellent']);
});
