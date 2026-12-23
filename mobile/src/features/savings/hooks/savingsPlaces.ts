import type { SavingsKind } from '@meezan/core/contracts/money/SavingsKind';

export type SavingsPlace = 'bank' | 'home' | 'wallet' | 'withinYear' | 'later' | 'unknown' | 'bars' | 'jewellery' | 'goldFund' | 'moneyMarket' | 'equityFund' | 'stocks';

/** Never a bank's name: only what matters for how fast the money can be reached. */
export const savingsPlaces: Record<SavingsKind, readonly SavingsPlace[]> = {
  cash: ['bank', 'home', 'wallet'],
  certificate: ['withinYear', 'later', 'unknown'],
  gold: ['bars', 'jewellery', 'goldFund'],
  funds: ['moneyMarket', 'equityFund', 'stocks'],
  currency: ['bank', 'home'],
};

export const savingsKinds: readonly SavingsKind[] = ['cash', 'certificate', 'gold', 'funds', 'currency'];
