import type { CommitmentBody } from '@meezan/core/contracts/money/CommitmentBody';
import { monthsBetween } from '@meezan/core/money/dates/monthsBetween';
import { gameyaStatus } from '@meezan/core/money/gameyaStatus';
import type { TextKey } from '@/lib/i18n/types';

/** What is missing or cannot be right, as a text key. */
export function checkCommitment(body: CommitmentBody, today: string): TextKey | null {
  if (!body.amount) return 'commitments.e.amount';
  const { gameya } = body;
  if (gameya) {
    if (!gameya.payout) return 'commitments.e.payout';
    if (gameya.payoutMonth < gameya.startMonth) return 'commitments.e.payoutBefore';
    if (gameya.payoutMonth > gameyaStatus({ today, amount: body.amount, gameya, paidThisMonth: false }).endMonth) return 'commitments.e.payoutAfter';
    return null;
  }
  if (monthsBetween(today, body.nextDue) < 0) return 'commitments.e.past';
  return body.paymentsLeft === 0 ? 'commitments.e.left' : null;
}
