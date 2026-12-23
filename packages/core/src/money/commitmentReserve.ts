import type { Day } from '../contracts/common/Day';
import type { CommitmentState } from './CommitmentState';
import { monthsBetween } from './dates/monthsBetween';
import { gameyaStatus } from './gameyaStatus';

/** What to set aside this month. */
export function commitmentReserve(input: CommitmentState & { today: Day }): number {
  const { today, type, amount, everyMonths, nextDue, reservedSoFar, paymentsLeft, paidReserve, gameya } = input;
  if (paidReserve !== undefined) return paidReserve;
  if (gameya) {
    const started = monthsBetween(gameya.startMonth, today) >= 0;
    const ended = monthsBetween(gameyaStatus({ today, amount, gameya, paidThisMonth: false }).endMonth, today) > 0;
    return started && !ended ? amount : 0;
  }
  if (paymentsLeft === 0) return 0;

  const monthsLeft = monthsBetween(today, nextDue);
  if (everyMonths === 1 || type === 'creditCard') return monthsLeft <= 1 ? amount : 0;
  return Math.max(0, Math.ceil((amount - reservedSoFar) / Math.max(1, monthsLeft)));
}
