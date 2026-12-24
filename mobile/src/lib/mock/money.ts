import type { EmergencyFact } from '@meezan/core/contracts/money/EmergencyFact';
import type { HomeDto } from '@meezan/core/contracts/money/HomeDto';
import type { MoneyWriteResultDto } from '@meezan/core/contracts/money/MoneyWriteResultDto';
import type { MonthSummaryDto } from '@meezan/core/contracts/money/MonthSummaryDto';
import type { SetupStep } from '@meezan/core/contracts/money/SetupStep';
import { commitmentReserve } from '@meezan/core/money/commitmentReserve';
import { daysBetween } from '@meezan/core/money/dates/daysBetween';
import { monthsBetween } from '@meezan/core/money/dates/monthsBetween';
import { effectiveYearlyRate } from '@meezan/core/money/effectiveYearlyRate';
import { divideMoney } from '@meezan/core/money/divideMoney';
import { emergencyTransfer } from '@meezan/core/money/emergencyTransfer';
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

export const pendingSteps = (s: MockState): SetupStep[] => (usualIncome(s) > 0 ? [] : ['income']);

/** Everything the money screens show, worked out from the raw records with the shared engines. */
export function picture(s: MockState) {
  const today = cairoToday();
  const lastStart = [...s.payments].reverse().find((p) => STARTS.some((k) => k === p.kind) && p.destination !== 'savings' && p.destination !== 'debt');
  const period = resolvePeriod({
    today, setupDay: s.setupDay, incomeKinds: s.details.incomeKinds,
    lastStart: lastStart ? { kind: lastStart.kind as (typeof STARTS)[number], on: lastStart.on } : undefined,
  });
  const inside = <T extends { on: string }>(list: readonly T[]) => list.filter((x) => x.on >= period.start && (!period.isFirst || x.on >= s.setupDay || x.on >= period.start));
  const payments = lastStart ? s.payments.slice(s.payments.indexOf(lastStart)) : inside(s.payments);
  const income = periodIncome({ payments, carriedOver: lastStart?.carriedOver });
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
  const essentials = usualEssentials({
    usualIncome: usualIncome(s), monthlyReserve, recorded: sum(before.filter((x) => isEssential(x.categoryId))), daysWithRecords: new Set(before.map((x) => x.on)).size,
    recordedDays: before.reduce((most, x) => Math.max(most, daysBetween(x.on, period.start)), 0),
  });
  const guard: ThreeLimitsInput = { income, essentialsSpent, extrasSpent, monthlyReserve };
  const usual = usualMonth({ usualIncome: usualIncome(s), essentials: essentials.amount, monthlyReserve });
  const emergency = emergencyFund({ incomeKinds: s.details.incomeKinds, dependants: s.details.dependants, hasSecondIncome: s.details.hasSecondIncome, essentials: essentials.amount, monthlyReserve, saved: emergencySaved(s) });
  const inHand = moneyInHand({ income, taken, expenses: essentialsSpent + extrasSpent, commitmentsPaid, movedToSavings: moved });
  const debt = topDebt(s);
  const reserved = Math.max(0, monthlyReserve - commitmentsPaid);
  const carriedOver = lastStart?.carriedOver ?? 0;
  const transfer = emergencyTransfer({ incomeKinds: s.details.incomeKinds, income: income - carriedOver, carriedOver, usualIncome: usualIncome(s), essentials: essentials.amount, isEstimate: essentials.isEstimate, monthlyReserve, monthlyNeed: emergency.monthlyNeed, target: emergency.target, saved: emergencySaved(s), moved, topDebtRate: debt ? rateOf(debt) : 0 });
  const division = divideMoney({ income, inHand, reserved, emergencyDue: transfer.due });
  const facts: EmergencyFact[] = division.emergency < transfer.due ? [...transfer.facts, 'spent'] : transfer.facts;
  return { transfer, division, facts, today, period, payments, income, monthlyReserve, commitmentsPaid, reserved, essentialsSpent, extrasSpent, taken, moved, essentials, guard, limits: threeLimits(guard), usual, emergency, inHand, isPaid, reserveOf };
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
    today: p.today, setupDone: pendingSteps(s).length === 0, usualSurplus: p.usual.surplus, income: p.income, toCover: p.division.toCover, extrasSpent: p.extrasSpent, extrasLimit: p.limits.extrasLimit,
    savingsExpected: p.limits.savingsExpected, savingsTarget: p.limits.savingsTarget, due: due ? { name: name(due), amount: due.amount, on: due.nextDue } : undefined,
    topDebt: debt ? { name: name(debt), rate: rateOf(debt) } : undefined, emergencyTransfer: p.division.emergency, hasFirstMonth: emergencySaved(s) >= p.emergency.monthlyNeed, extraForDebt: Math.min(p.transfer.forDebt, Math.max(0, p.division.left)), planDone: Object.keys(s.answers).length >= QUESTIONS,
  });
}

function divisionOf(p: Picture): HomeDto['division'] {
  if (p.income <= 0) return undefined;
  const { reserved, emergency, left, toCover } = p.division;
  const isFull = p.transfer.facts.length === 0 && p.moved === 0;
  return { reserved, left, toCover: toCover || undefined, emergency: isFull ? undefined : { amount: emergency, moved: p.moved, percent: p.transfer.percent, facts: p.facts } };
}

export function homeOf(s: MockState, name: (x: MockCommitment) => string, hasNotices: boolean): HomeDto {
  const p = picture(s);
  const pending = pendingSteps(s);
  const { essentialsNeed: _, ...limits } = p.limits;
  return {
    ready: pending.length === 0, pending, period: p.period, inHand: p.inHand, division: divisionOf(p), monthlyShortfall: p.usual.shortfall || undefined, limits,
    nextStep: nextStepOf(s, p, name), recentExpenses: [...s.expenses].sort((a, b) => b.on.localeCompare(a.on) || b.id - a.id).slice(0, 3), monthTrend: monthTotals(s, p.today).slice(-6).map((m) => m.total), hasNotices,
  };
}

export function monthOf(s: MockState): MonthSummaryDto {
  const p = picture(s);
  const extraIncome = sum(p.payments.filter((x) => (x.kind === 'bonus' || x.kind === 'other') && (x.destination ?? 'keep') === 'keep'));
  return { period: p.period, received: p.income - extraIncome, extraIncome, fromSavings: p.taken, essentials: p.essentialsSpent, extras: p.extrasSpent, commitments: p.monthlyReserve, movedToSavings: p.moved, left: Math.max(0, p.inHand - p.reserved), isClosed: s.closedPeriod === p.period.start };
}

/** Runs a write and tells whether it crossed a limit. */
export function write(s: MockState, work: () => number | undefined): MoneyWriteResultDto {
  const before = picture(s).guard;
  const id = work();
  const after = picture(s);
  return { id, inHand: after.inHand, warning: limitWarning({ before, after: after.guard }) };
}

export const monthsAway = (from: string, to: string) => monthsBetween(from, to);
