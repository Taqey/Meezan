import type { FundCategoryDto } from '@meezan/core/contracts/market/FundCategoryDto';

const PASSIVE = 'equity-passive';

/** Passive funds are divided by index, so nothing under them asks "Shariah or conventional" (owner, 2026-12-24). */
export function isPassive(all: readonly FundCategoryDto[], slug?: string): boolean {
  for (let at = slug; at; at = all.find((x) => x.slug === at)?.parent) if (at === PASSIVE) return true;
  return false;
}

/** The number of the index a passive list stands for, shown in place of an icon as in the list of indices. */
export const indexNumber = (x: FundCategoryDto) => (x.parent === PASSIVE ? /\d+/.exec(x.name)?.[0] : undefined);
