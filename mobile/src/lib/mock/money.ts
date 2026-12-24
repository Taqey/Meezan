import type { HomeDto } from '@meezan/core/contracts/money/HomeDto';
import type { MoneyWriteResultDto } from '@meezan/core/contracts/money/MoneyWriteResultDto';
import type { MonthSummaryDto } from '@meezan/core/contracts/money/MonthSummaryDto';
import type { SetupStep } from '@meezan/core/contracts/money/SetupStep';
import { commitmentReserve } from '@meezan/core/money/commitmentReserve';
import { daysBetween } from '@meezan/core/money/dates/daysBetween';
import { monthsBetween } from '@meezan/core/money/dates/monthsBetween';
import { effectiveYearlyRate } from '@meezan/core/money/effectiveYearlyRate';
import { emergencyFund } from '@meezan/core/money/emergencyFund';
import { limitWarning } from '@meezan/core/money/limitWarning';
import { moneyInHand } from '@meezan/core/money/moneyInHand';
import { nextStep } from '@meezan/core/money/nextStep';
import { periodIncome } from '@meezan/core/money/periodIncome';
import { resolvePeriod } from '@meezan/core/money/resolvePeriod';
import type { ThreeLimitsInput } from '@meezan/core/money/ThreeLimitsInput';
import { threeLimits } from '@meezan/core/money/threeLimits';
import { usualEssentials } from '@meezan/core/money/usualEssentials';
import { usualMonth } from '@meezan/core/money/usualMonth';
import { cairoToday } from '@/lib/dates/cairoToday';
import { isEssential } from './categories';
import type { MockCommitment, MockState } from './MockState';
import { monthTotals } from './stats';

const STARTS = ['salary', 'job', 'ownerDraw'] as const;
const sum = (list: readonly { amount: number }[]) => list.reduce((total, x) => total + x.amount, 0);
export const QUESTIONS = 13;

export const usualIncome = (s: MockState) => s.income.reduce((total, x) => total + x.usualAmount, 0);
export const isMoneyMarket = (place?: string) => place === 'moneyMarket';
export const emergencySaved = (s: MockState) => sum(s.savings.filter((x) => x.kind === 'cash' || x.kind === 'currency' || (x.kind === 'funds' && isMoneyMarket(x.place))));

export function pendingSteps(s: MockState): SetupStep[] {
  const salary = s.details.incomeKinds.includes('salary') || s.details.incomeKinds.length === 0;
  const steps: [SetupStep, boolean][] = [
    ['income', usualIncome(s) > 0],
    ...(salary ? [['payday', s.income.some((x) => x.fromDay !== undefined)] as [SetupStep, boolean]] : []),
  ];
  return steps.filter(([, done]) => !done).map(([step]) => step);
}

/** Everything the money screens show, worked out from the raw records with the shared engines. */
export function picture(s: MockState) {
  const today = cairoToday();
  const lastStart = [...s.payments].reverse().find((p) => STARTS.some((k) => k === p.kind) && p.destination !== 'savings' && p.destination !== 'debt');
  const period = resolvePeriod({
    today, setupDay: s.setupDay, incomeKinds: s.details.incomeKinds, salaryFromDay: s.income.find((x) => x.kind === 'salary')?.fromDay, salaryArrived: s.salaryArrived,
    lastStart: lastStart ? { kind: lastStart.kind as (typeof STARTS)[number], on: lastStart.on } : undefined,
  });
  const inside = <T extends { on: string }>(list: readonly T[]) => list.filter((x) => x.on >= period.start && (!period.isFirst || x.on >= s.setupDay || x.on >= period.start));
  const payments = lastStart ? s.payments.slice(s.payments.indexOf(lastStart)) : inside(s.payments);
  const income = periodIncome({ isFirst: period.isFirst, share: period.share, isSalaried: s.details.incomeKinds.includes('salary'), usualIncome: usualIncome(s), payments, carriedOver: lastStart?.carriedOver });
  const isPaid = (x: MockCommitment) => x.paid !== undefined && x.paid.on >= period.start;
  const reserveOf = (x: MockCommitment) => commitmentReserve({ ...x, today, paidReserve: isPaid(x) ? x.paid?.reserve : undefined });
  const monthlyReserve = s.commitments.reduce((total, x) => total + reserveOf(x), 0);
  const commitmentsPaid = s.commitments.filter(isPaid).reduce((total, x) => total + (x.paid?.reserve ?? 0), 0);
  const expenses = inside(s.expenses);
  const essentialsSpent = sum(expenses.filter((x) => isEssential(x.categoryId)));
  const extrasSpent = sum(expenses.filter((x) => !isEssential(x.categoryId)));
  const moves = inside(s.movements);
  const taken = sum(moves.filter((m) => m.way === 'taken'));
  const moved = sum(moves.filter((m) => m.way === 'moved'));
  const before = s.expenses.filter((x) => x.on < period.start && daysBetween(x.on, period.start) <= 90);
  const essentialsFor = (of: number) => usualEssentials({
    usualIncome: of, monthlyReserve, recorded: sum(before.filter((x) => isEssential(x.categoryId))), daysWithRecords: new Set(before.map((x) => x.on)).size,
    recordedDays: before.reduce((most, x) => Math.max(most, daysBetween(x.on, period.start)), 0),
  });
  const essentials = essentialsFor(usualIncome(s));
  const guard: ThreeLimitsInput = { income, plannedEssentials: essentialsFor(period.share > 0 ? income / period.share : 0).amount, essentialsSpent, extrasSpent, monthlyReserve, share: period.share };
  const usual = usualMonth({ usualIncome: usualIncome(s), essentials: essentials.amount, monthlyReserve });
  const emergency = emergencyFund({ incomeKinds: s.details.incomeKinds, dependants: s.details.dependants, hasSecondIncome: s.details.hasSecondIncome, essentials: essentials.amount, monthlyReserve, saved: emergencySaved(s), surplus: usual.surplus });
  const inHand = moneyInHand({ income, taken, expenses: essentialsSpent + extrasSpent, commitmentsPaid, movedToSavings: moved });
  return { today, period, payments, income, monthlyReserve, commitmentsPaid, reserved: Math.max(0, monthlyReserve - commitmentsPaid), essentialsSpent, extrasSpent, taken, moved, essentials, guard, limits: threeLimits(guard), usual, emergency, inHand, isPaid, reserveOf };
}

export type Picture = ReturnType<typeof picture>;

export const rateOf = (x: MockCommitment) => effectiveYearlyRate({ amount: x.amount, everyMonths: x.everyMonths, yearlyRate: x.yearlyRate, cashPrice: x.type === 'creditCard' ? undefined : x.cashPrice, paymentsTotal: x.paymentsTotal });
export const topDebt = (s: MockState) => s.commitments.filter((x) => x.paymentsLeft !== 0 && rateOf(x) > 0).sort((a, b) => rateOf(b) - rateOf(a))[0];

/** Unpaid payments of the next days, nearest first. */
export function soonDue(s: MockState, p: Picture, days = 7) {
  return s.commitments.filter((x) => x.dueDayKnown && !p.isPaid(x) && x.paymentsLeft !== 0 && daysBetween(p.today, x.nextDue) <= days).sort((a, b) => a.nextDue.localeCompare(b.nextDue));
}

export function nextStepOf(s: MockState, p: Picture, name: (x: MockCommitment) => string) {
  const due = soonDue(s, p, 2)[0];
  const debt = topDebt(s);
  return nextStep({
    today: p.today, setupDone: pendingSteps(s).length === 0, usualSurplus: p.usual.surplus, income: p.income, inHand: p.inHand, extrasSpent: p.extrasSpent, extrasLimit: p.limits.extrasLimit,
    savingsExpected: p.limits.savingsExpected, savingsTarget: p.limits.savingsTarget, due: due ? { name: name(due), amount: due.amount, on: due.nextDue } : undefined,
    topDebt: debt ? { name: name(debt), rate: rateOf(debt) } : undefined, emergencyTransfer: p.emergency.suggestedTransfer, movedThisPeriod: p.moved > 0, planDone: Object.keys(s.answers).length >= QUESTIONS,
  });
}

export function homeOf(s: MockState, name: (x: MockCommitment) => string, hasNotices: boolean): HomeDto {
  const p = picture(s);
  const pending = pendingSteps(s);
  const { essentialsNeed: _, ...limits } = p.limits;
  const { share: __, ...period } = p.period;
  return {
    ready: pending.length === 0, pending, period, inHand: p.inHand, reserved: p.reserved, monthlyShortfall: p.usual.shortfall || undefined, limits,
    nextStep: nextStepOf(s, p, name), recentExpenses: [...s.expenses].sort((a, b) => b.on.localeCompare(a.on) || b.id - a.id).slice(0, 3), monthTrend: monthTotals(s, p.today).slice(-6).map((m) => m.total), hasNotices,
  };
}

export function monthOf(s: MockState): MonthSummaryDto {
  const p = picture(s);
  const extraIncome = sum(p.payments.filter((x) => (x.kind === 'bonus' || x.kind === 'other') && (x.destination ?? 'keep') === 'keep'));
  const { share: _, ...period } = p.period;
  return { period, received: p.income - extraIncome, extraIncome, fromSavings: p.taken, essentials: p.essentialsSpent, extras: p.extrasSpent, commitments: p.monthlyReserve, movedToSavings: p.moved, left: Math.max(0, p.inHand - p.reserved), isClosed: s.closedPeriod === p.period.start };
}

/** Runs a write and tells whether it crossed a limit. */
export function write(s: MockState, work: () => number | undefined): MoneyWriteResultDto {
  const before = picture(s).guard;
  const id = work();
  const after = picture(s);
  return { id, inHand: after.inHand, warning: limitWarning({ before, after: after.guard }) };
}

export const monthsAway = (from: string, to: string) => monthsBetween(from, to);
