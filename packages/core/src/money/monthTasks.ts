import type { Day } from '../contracts/common/Day';
import type { MonthTaskDto } from '../contracts/money/MonthTaskDto';
import type { MonthTaskInput } from './MonthTaskInput';
import { DEBT_RATES } from '../assistant/DEBT_RATES';
import { monthsBetween } from './dates/monthsBetween';

interface MonthTasksInput {
  today: Day;
  /** The first day of the next month of the user. */
  monthEnd: Day;
  items: MonthTaskInput[];
}

/**
 * What is due this month: overdue first, then cards and costly debts, then by date.
 * A done one keeps the place it had, because the order uses the due date it covered.
 */
export function monthTasks({ today, monthEnd, items }: MonthTasksInput): MonthTaskDto[] {
  const rows = items.flatMap((x) => {
    const dueOn = x.paid?.dueOn ?? x.nextDue;
    const isDueNow = dueOn < monthEnd;
    const waits = !x.isFinished && (x.monthlyReserve > 0 || (isDueNow && x.reservedSoFar > 0));
    if (!x.paid && !waits && !x.isSetAside) return [];
    const kind = !x.paid && !isDueNow && x.everyMonths !== 1 && x.type !== 'creditCard' ? 'setAside' : 'pay';
    const whole = x.paid?.amount ?? x.amount;
    const day = x.paid?.on ?? today;
    const isOverdue = kind === 'pay' && (x.dueDayKnown ? dueOn < day : monthsBetween(dueOn, day) > 0);
    const task: MonthTaskDto = {
      commitmentId: x.id, kind, type: x.type, name: x.name, amount: x.monthlyReserve, total: whole === x.monthlyReserve ? undefined : whole,
      dueOn, dueDayKnown: x.dueDayKnown, isOverdue, isDone: x.paid !== undefined || (kind === 'setAside' && x.isSetAside), rate: x.yearlyRate > 0 ? x.yearlyRate : undefined,
    };
    return [{ task, rank: isOverdue ? 0 : x.type === 'creditCard' || x.yearlyRate > DEBT_RATES.high ? 1 : 2 }];
  });
  return rows.sort((a, b) => a.rank - b.rank || a.task.dueOn.localeCompare(b.task.dueOn) || a.task.commitmentId - b.task.commitmentId).map((x) => x.task);
}
