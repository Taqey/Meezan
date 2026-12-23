import type { CommitmentBody } from '@meezan/core/contracts/money/CommitmentBody';
import type { CommitmentDto } from '@meezan/core/contracts/money/CommitmentDto';
import type { CommitmentType } from '@meezan/core/contracts/money/CommitmentType';
import type { Answers } from '@/components/wizard/Wizard';
import { cairoToday } from '@/lib/dates/cairoToday';
import { dayParts } from '@/lib/dates/dayParts';
import { monthDay } from '@/lib/dates/monthDay';
import { monthIndex } from '@/lib/dates/monthIndex';
import { commitmentKinds } from './commitmentKinds';

/** Answers of the commitment questions. Months are month indexes; day 0 means it is not known. */
export type CommitmentDraft = Answers;

const num = (value: string | number | undefined) => Number(value ?? 0);

export function newDraft(type: CommitmentType): CommitmentDraft {
  const { family, every } = commitmentKinds[type];
  const now = monthIndex(cairoToday());
  if (family === 'gameya') return { start: now - 1, payoutMonth: now + 3, paid: undefined };
  return { every, next: now + every, left: family === 'loan' ? (every === 12 ? 12 : 12 / every) : undefined, have: 0 };
}

export function draftOf(x: CommitmentDto): CommitmentDraft {
  const day = x.dueDayKnown ? dayParts(x.nextDue).day : 0;
  if (x.gameya) return { amount: x.amount, start: monthIndex(x.gameya.startMonth), day, payout: x.gameya.payout, payoutMonth: monthIndex(x.gameya.payoutMonth), paid: x.isPaidThisMonth ? 'yes' : 'no' };
  return {
    name: x.name, amount: x.amount, every: x.everyMonths, next: monthIndex(x.nextDue), day, left: x.paymentsLeft, interest: x.yearlyRate ? 'yes' : x.cashPrice && x.paymentsTotal ? 'calc' : 'no',
    rate: x.yearlyRate, cash: x.cashPrice, total: x.paymentsTotal, have: x.alreadyReserved,
  };
}

export function bodyOf(type: CommitmentType, d: CommitmentDraft): CommitmentBody {
  const { family } = commitmentKinds[type];
  const day = num(d.day);
  const on = (month: number) => monthDay(month, day || 1);
  const amount = num(d.amount);
  if (family === 'gameya') {
    const now = monthIndex(cairoToday());
    return { type, amount, everyMonths: 1, nextDue: on(Math.max(num(d.start), now)), dueDayKnown: day > 0, alreadyReserved: 0, paidThisMonth: d.paid === 'yes', gameya: { startMonth: monthDay(num(d.start)), payout: num(d.payout), payoutMonth: monthDay(num(d.payoutMonth)) } };
  }
  const card = family === 'card';
  const every = card ? 1 : num(d.every);
  return {
    type, name: d.name ? String(d.name) : undefined, amount, everyMonths: every, nextDue: on(num(d.next)), dueDayKnown: day > 0, paymentsLeft: family === 'loan' ? (every === 0 ? 1 : num(d.left)) : undefined,
    yearlyRate: (card || d.interest === 'yes') && num(d.rate) ? num(d.rate) : undefined, cashPrice: card || d.interest === 'calc' ? num(d.cash) || undefined : undefined, paymentsTotal: d.interest === 'calc' ? num(d.total) || undefined : undefined,
    alreadyReserved: every === 1 ? 0 : num(d.have),
  };
}
