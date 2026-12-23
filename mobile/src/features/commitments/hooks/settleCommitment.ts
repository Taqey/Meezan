import type { Answers } from '@/components/wizard/Wizard';
import { cairoToday } from '@/lib/dates/cairoToday';
import { monthIndex } from '@/lib/dates/monthIndex';

/** One answer can make another one wrong: a new period moves the next payment, no interest clears its numbers. */
export function settleCommitment(a: Answers, key: string, editing = false): Answers {
  if (key === 'every' && !editing) { const every = Number(a.every); return { ...a, next: monthIndex(cairoToday()) + (every || 6), left: every === 0 ? 1 : a.left }; }
  if (key === 'interest') return a.interest === 'no' ? { ...a, rate: undefined, cash: undefined, total: undefined } : a.interest === 'yes' ? { ...a, cash: undefined, total: undefined } : { ...a, rate: undefined, total: a.total ?? a.left };
  return a;
}
