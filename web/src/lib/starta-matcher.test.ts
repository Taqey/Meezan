import fs from 'node:fs';
import path from 'node:path';
import { describe, expect, it } from 'vitest';
import apiFunds from './__fixtures__/api-funds.json';
import {
  createStartaMatcher,
  matchStartaFund,
  matchStartaFundLinear,
  type StartaFundSnapshot,
} from './fund-description';

const starta: StartaFundSnapshot[] = JSON.parse(
  fs.readFileSync(path.resolve(__dirname, '../../public/data/starta-funds.json'), 'utf8')
).funds;

const probes = [
  ...apiFunds,
  // Starta's own rows must find themselves (exact slug path).
  ...starta.map((s) => ({ slug: s.slug, nameAr: s.nameAr, nameEn: s.nameEn })),
  // Edge inputs: empty, slug suffix after a dash, unknown, whitespace/case noise.
  {},
  { slug: '' },
  { slug: 'abc-bank-egypt-fund' },
  { slug: '  2738-ABC-Bank-Egypt-Fund  ' },
  { slug: 'definitely-not-a-fund', nameAr: 'شيء غير موجود', nameEn: 'Nothing here' },
  { nameAr: 'صندوق بنك ABC مصر' },
  { nameEn: 'Bank ABC Egypt Fund' },
];

describe('createStartaMatcher equivalence with the linear reference', () => {
  const matcher = createStartaMatcher(starta);

  it('returns the exact same snapshot (same reference) as the linear algorithm for every probe', () => {
    let hits = 0;
    for (const probe of probes) {
      const expected = matchStartaFundLinear(probe, starta);
      const actual = matcher.match(probe);
      expect(actual, JSON.stringify(probe)).toBe(expected);
      if (expected) hits++;
    }
    expect(hits).toBeGreaterThan(100);
  });

  it('returns null for an empty list', () => {
    expect(createStartaMatcher([]).match({ slug: 'x', nameAr: 'y' })).toBeNull();
  });

  it('keeps the public matchStartaFund wrapper identical to the linear reference', () => {
    for (const probe of probes) {
      expect(matchStartaFund(probe, starta)).toBe(matchStartaFundLinear(probe, starta));
    }
  });
});

describe('createStartaMatcher speed', () => {
  it('matches all probes at least 5x faster than the linear algorithm (build cost included)', () => {
    const t0 = performance.now();
    for (const probe of probes) matchStartaFundLinear(probe, starta);
    const linearMs = performance.now() - t0;

    const t1 = performance.now();
    const matcher = createStartaMatcher(starta);
    for (const probe of probes) matcher.match(probe);
    const indexedMs = performance.now() - t1;

    console.log(`SPEED linear=${linearMs.toFixed(1)}ms indexed(build+match)=${indexedMs.toFixed(1)}ms probes=${probes.length}`);
    expect(indexedMs * 5).toBeLessThan(linearMs);
  });

  it('serves repeated lookups through the wrapper in constant time per call', () => {
    matchStartaFund({ slug: 'warm' }, starta); // builds and caches the index for this list
    const t = performance.now();
    for (let i = 0; i < 3000; i++) matchStartaFund(probes[i % probes.length], starta);
    const ms = performance.now() - t;
    console.log(`SPEED 3000 wrapper calls=${ms.toFixed(1)}ms`);
    expect(ms).toBeLessThan(250);
  });
});
