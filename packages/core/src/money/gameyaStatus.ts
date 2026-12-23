import type { GameyaStatusResult } from './GameyaStatusResult';
import type { GameyaStatusInput } from './GameyaStatusInput';
import { addMonths } from './dates/addMonths';
import { monthsBetween } from './dates/monthsBetween';

/** Everything follows from the start, the instalment, the payout and its month. */
export function gameyaStatus({ today, amount, paidThisMonth, gameya }: GameyaStatusInput): GameyaStatusResult {
  const { startMonth, payout, payoutMonth } = gameya;
  const total = Math.max(1, Math.round(payout / Math.max(1, amount)));
  const endMonth = addMonths(startMonth, total - 1);
  const elapsed = monthsBetween(startMonth, today);
  const paid = Math.min(total, Math.max(0, elapsed) + (paidThisMonth && elapsed >= 0 ? 1 : 0));
  return {
    total,
    paid,
    left: total - paid,
    endMonth,
    owedAfterPayout: Math.max(0, monthsBetween(payoutMonth, endMonth)) * amount,
    payoutReached: monthsBetween(payoutMonth, today) >= 0,
  };
}
