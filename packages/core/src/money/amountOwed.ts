import type { Day } from '../contracts/common/Day';
import type { CommitmentType } from '../contracts/money/CommitmentType';
import type { CommitmentState } from './CommitmentState';
import { monthsBetween } from './dates/monthsBetween';
import { gameyaStatus } from './gameyaStatus';

const DATED: readonly CommitmentType[] = ['carLicence', 'insurance', 'eid', 'ramadan', 'summer', 'other'];

/** Real debt only, all of it or what falls within the given months. A gam'eya becomes a debt once its payout is received. */
export function amountOwed(input: CommitmentState & { today: Day; withinMonths?: number }): number {
  const { today, withinMonths, type, amount, everyMonths, nextDue, paymentsLeft = 0, paidReserve, cashPrice = 0, gameya } = input;
  if (DATED.includes(type)) return 0;
  if (type === 'creditCard') return withinMonths === undefined ? cashPrice : Math.min(cashPrice, amount * withinMonths);
  if (gameya) {
    const status = gameyaStatus({ today, amount, gameya, paidThisMonth: paidReserve !== undefined });
    return status.payoutReached ? amount * Math.min(status.left, withinMonths ?? status.left) : 0;
  }
  if (withinMonths === undefined || everyMonths === 0) return amount * paymentsLeft;
  const inTime = Math.max(0, Math.ceil((withinMonths - monthsBetween(today, nextDue) + 1) / everyMonths));
  return amount * Math.min(paymentsLeft, inTime);
}
