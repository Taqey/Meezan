import type { SavedAmount } from './SavedAmount';
import { roundMoney } from './roundMoney';

/** Only what can be used within days: cash, currency and money market funds. */
export function savedForEmergency(savings: SavedAmount[]): number {
  const usable = savings.filter(({ kind, isMoneyMarket }) => kind === 'cash' || kind === 'currency' || (kind === 'funds' && isMoneyMarket));
  return roundMoney(usable.reduce((total, { amount }) => total + amount, 0));
}
