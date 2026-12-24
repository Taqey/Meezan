import type { BreakdownSliceDto } from '@meezan/core/contracts/money/BreakdownSliceDto';
import type { StatsDto } from '@meezan/core/contracts/money/StatsDto';
import type { StatsPeriodDto } from '@meezan/core/contracts/money/StatsPeriodDto';
import type { StatsUnit } from '@meezan/core/contracts/money/StatsUnit';
import type { Day } from '@meezan/core/contracts/common/Day';
import { addDays } from '@meezan/core/money/dates/addDays';
import { statsAverage } from '@meezan/core/money/statsAverage';
import { cairoToday } from '@/lib/dates/cairoToday';
import { dayParts } from '@/lib/dates/dayParts';
import { monthDay } from '@/lib/dates/monthDay';
import { monthIndex } from '@/lib/dates/monthIndex';
import { categoryId, parentOf } from './categories';
import type { MockState } from './MockState';

const RENT = categoryId('rent');
const WEEK_STARTS = [1, 8, 15, 22];

const startOf = (unit: StatsUnit, on: Day): Day => {
  const p = dayParts(on);
  if (unit === 'day') return on;
  if (unit === 'year') return `${p.year}-01-01`;
  if (unit === 'month') return monthDay(monthIndex(on));
  return monthDay(monthIndex(on), [...WEEK_STARTS].reverse().find((d) => d <= p.day) ?? 1);
};

const keyOf = (unit: StatsUnit, start: Day) => (unit === 'year' ? start.slice(0, 4) : unit === 'month' ? start.slice(0, 7) : start);
/** Days and weeks are compared without the rent, which falls in one of them. */
const counts = (unit: StatsUnit, id: number) => (unit !== 'week' && unit !== 'day') || id !== RENT;

function periods(s: MockState, unit: StatsUnit, today: Day): StatsPeriodDto[] {
  const totals = new Map<Day, number>();
  s.expenses.filter((x) => counts(unit, x.categoryId)).forEach((x) => { const k = startOf(unit, x.on); totals.set(k, (totals.get(k) ?? 0) + x.amount); });
  const first = s.expenses.reduce((min, x) => (x.on < min ? x.on : min), today);
  const starts: Day[] = [];
  if (unit === 'day') for (let back = 13; back >= 0; back--) { const day = addDays(today, -back); if (back < 7 || day >= first) starts.push(day); }
  else if (unit === 'year') for (let y = dayParts(first).year; y <= dayParts(today).year; y++) starts.push(`${y}-01-01`);
  else if (unit === 'month') for (let m = Math.max(monthIndex(first), monthIndex(today) - 11); m <= monthIndex(today); m++) starts.push(monthDay(m));
  else for (let m = monthIndex(today) - 1; m <= monthIndex(today); m++) WEEK_STARTS.forEach((d) => { const day = monthDay(m, d); if (day <= today && day >= startOf('week', first)) starts.push(day); });
  return starts.map((start) => ({ key: keyOf(unit, start), start, total: totals.get(start) ?? 0 }));
}

export const monthTotals = (s: MockState, today: Day) => periods(s, 'month', today);

export function statsOf(s: MockState, unit: StatsUnit): StatsDto {
  const today = cairoToday();
  const list = periods(s, unit, today);
  const previous = list[list.length - 2];
  const day = dayParts(today).day;
  const sameDays = previous && unit === 'month' ? s.expenses.filter((x) => startOf('month', x.on) === previous.start && dayParts(x.on).day <= day).reduce((t, x) => t + x.amount, 0) : undefined;
  return { unit, average: statsAverage(list.map((x, i) => ({ total: x.total, isComplete: i < list.length - 1 }))) || (list[list.length - 1]?.total ?? 0), periods: list, compareWith: sameDays };
}

export function breakdownOf(s: MockState, unit: StatsUnit, key: string, parentId?: number): BreakdownSliceDto[] {
  const totals = new Map<number, number>();
  for (const x of s.expenses) {
    if (!counts(unit, x.categoryId) || keyOf(unit, startOf(unit, x.on)) !== key) continue;
    const parent = parentOf(x.categoryId);
    if (parentId !== undefined && parent !== parentId) continue;
    const id = parentId === undefined ? parent : x.categoryId;
    totals.set(id, (totals.get(id) ?? 0) + x.amount);
  }
  return [...totals].map(([categoryId_, total]) => ({ categoryId: categoryId_, total, hasChildren: parentId === undefined })).sort((a, b) => b.total - a.total);
}
