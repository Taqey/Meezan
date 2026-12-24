import { readFileSync } from 'node:fs';
import { describe, expect, it } from 'vitest';
import type { FundLimitDto } from '../src/contracts/market/FundLimitDto';
import { fundMix } from '../src/funds/fundMix';

const limit = (name: string, min: number, max: number, isDefensive = true): FundLimitDto => ({ name, min, max, isDefensive });
const shares = (parts: readonly { percent: number }[] | null | undefined) => parts?.map((x) => x.percent);

describe('fundMix', () => {
  it('gives an index fund all it may in stocks, and its least when the market is rough', () => {
    const mix = fundMix([limit('stocks', 90, 100, false), limit('cash', 0, 10)]);
    expect(shares(mix?.usual)).toEqual([100, 0]);
    expect(shares(mix?.rough)).toEqual([90, 10]);
  });

  it('keeps the least cash on a usual day', () => {
    const mix = fundMix([limit('stocks', 0, 95, false), limit('debt', 0, 70), limit('cash', 5, 100)]);
    expect(shares(mix?.usual)).toEqual([95, 0, 5]);
    expect(shares(mix?.rough)).toEqual([0, 70, 30]);
  });

  it('joins the kinds whose split the prospectus leaves open', () => {
    const mix = fundMix([limit('stocks', 60, 95, false), limit('debt', 0, 40), limit('deposits', 0, 40)]);
    expect(mix?.usual.map((x) => [x.percent, x.limits.length, x.at])).toEqual([[95, 1, 0], [5, 2, 1]]);
    expect(shares(mix?.rough)).toEqual([60, 40]);
  });

  it('has no second case for a fund that cannot move', () => {
    expect(fundMix([limit('gold', 100, 100, false)])?.rough).toBeNull();
  });

  it('refuses limits that cannot make a whole', () => {
    expect(fundMix([])).toBeNull();
    expect(fundMix([limit('stocks', 0, 95, false)])).toBeNull();
    expect(fundMix([limit('stocks', 60, 95, false), limit('debt', 50, 60)])).toBeNull();
  });

  it('works for every fund we have limits for, and always makes 100 inside them', () => {
    const { funds } = JSON.parse(readFileSync(new URL('../../../backend/data/seed/fund-policies.json', import.meta.url), 'utf8')) as { funds: { code: string; limits?: (FundLimitDto & { nameAr: string })[] }[] };
    const known = funds.filter((x) => x.limits);
    expect(known.length).toBeGreaterThan(70);
    for (const { code, limits } of known) {
      const mix = fundMix(limits!);
      expect(mix, code).not.toBeNull();
      for (const parts of [mix!.usual, mix!.rough ?? mix!.usual]) {
        expect(parts.reduce((s, x) => s + x.percent, 0), code).toBe(100);
        for (const x of parts) expect(x.percent, code).toBeLessThanOrEqual(Math.min(100, x.limits.reduce((s, l) => s + l.max, 0)));
      }
    }
  });
});
