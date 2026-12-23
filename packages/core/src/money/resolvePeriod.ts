import type { Day } from '../contracts/common/Day';
import type { ResolvedPeriod } from './ResolvedPeriod';
import type { ResolvePeriodInput } from './ResolvePeriodInput';
import { addDays } from './dates/addDays';
import { addMonths } from './dates/addMonths';
import { daysBetween } from './dates/daysBetween';
import { latestDayOfMonth } from './dates/latestDayOfMonth';
import { monthsBetween } from './dates/monthsBetween';
import { nextDayOfMonth } from './dates/nextDayOfMonth';

const MIN_DAYS = 16;

export function resolvePeriod(input: ResolvePeriodInput): ResolvedPeriod {
  const { today, setupDay, incomeKinds, salaryFromDay, lastStart } = input;

  if (lastStart) {
    const byPayday = lastStart.kind === 'salary' && salaryFromDay !== undefined;
    const end = byPayday ? nextPayday(lastStart.on, salaryFromDay) : addMonths(lastStart.on, 1);
    return build(today, lastStart.on, end, 'payment', false, 1);
  }

  if (incomeKinds.length > 0 && incomeKinds.every((kind) => kind === 'daily')) {
    const start: Day = `${today.slice(0, 7)}-01`;
    const end = addMonths(start, 1);
    const isFirst = monthsBetween(setupDay, today) === 0;
    return build(today, start, end, 'calendar', isFirst, isFirst ? shareFrom(setupDay, start, end) : 1);
  }

  if (incomeKinds.includes('salary') && salaryFromDay !== undefined) {
    const start = firstSalaryStart(input, salaryFromDay);
    const end = nextPayday(start, salaryFromDay);
    return build(today, start, end, 'calendar', true, shareFrom(setupDay, start, end));
  }

  return build(today, setupDay, addMonths(setupDay, 1), 'calendar', true, 1);
}

function firstSalaryStart({ setupDay, salaryArrived }: ResolvePeriodInput, fromDay: number): Day {
  if (salaryArrived) return setupDay;
  return latestDayOfMonth(salaryArrived === false ? addDays(setupDay, -MIN_DAYS) : setupDay, fromDay);
}

function nextPayday(start: Day, fromDay: number): Day {
  return nextDayOfMonth(addDays(start, MIN_DAYS), fromDay);
}

function shareFrom(from: Day, start: Day, end: Day): number {
  const counted = Math.max(0, daysBetween(from > start ? from : start, end));
  return counted / daysBetween(start, end);
}

function build(today: Day, start: Day, end: Day, startedBy: 'calendar' | 'payment', isFirst: boolean, share: number): ResolvedPeriod {
  const left = daysBetween(today, end);
  return { start, expectedEnd: end, daysLeft: Math.max(0, left), startedBy, isFirst, paydayWindow: left <= 0, share };
}
