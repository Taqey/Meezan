import type { CommitmentBody } from '@meezan/core/contracts/money/CommitmentBody';
import { addMonths } from '@meezan/core/money/dates/addMonths';
import type { Answers } from '@/components/wizard/Wizard';
import { monthDay } from '@/lib/dates/monthDay';
import type { MoneyFrom } from './MoneyFrom';

const TYPES = { loan: 'loan', card: 'creditCard', person: 'borrowed' } as const;

/** Borrowed money as a commitment. What was not answered becomes one payment next month, which the person can change later. */
export function debtBody(from: MoneyFrom, a: Answers, today: string): CommitmentBody | undefined {
  if (from === 'emergency' || from === 'savings') return undefined;
  const type = TYPES[from];
  const amount = Number(a.amount);
  const once: CommitmentBody = { type, amount, everyMonths: 0, nextDue: addMonths(today, 1), dueDayKnown: false, paymentsLeft: 1, alreadyReserved: 0 };
  if (a.terms !== 'now') return once;
  const day = Number(a.day ?? 0);
  const nextDue = monthDay(Number(a.next), day || 1);
  if (from === 'person') return { ...once, nextDue, dueDayKnown: day > 0 };
  if (from === 'card') {
    const left = Number(a.left);
    return { ...once, amount: Math.ceil(amount / left), everyMonths: 1, nextDue, dueDayKnown: day > 0, paymentsLeft: left, yearlyRate: Number(a.rate) || undefined };
  }
  const every = Number(a.every);
  const left = every === 0 ? 1 : Number(a.left);
  // The amount that arrived is the cash price, so the real rate is worked out and never asked for.
  return { ...once, amount: Number(a.repay), everyMonths: every, nextDue, dueDayKnown: day > 0, paymentsLeft: left, paymentsTotal: every === 0 ? undefined : left, cashPrice: every === 0 ? undefined : amount };
}
