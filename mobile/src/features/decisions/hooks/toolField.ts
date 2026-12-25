import type { RateKey } from '@meezan/core/contracts/assistant/RateKey';
import type { Season } from '@meezan/core/money/dates/nextSeason';
import type { Answers } from '@/components/wizard/Wizard';

export interface ToolField {
  key: string;
  kind: 'money' | 'foreign' | 'currency' | 'rate' | 'percent' | 'months' | 'years' | 'days' | 'turn' | 'debts' | 'purpose';
  /** Shown as "for example" for money, used as the starting value for the rest. */
  start: number;
  range?: readonly [min: number, max: number, step: number];
  /** Filled from what the app already knows about the user. */
  mine?: 'savings' | 'zakatable' | 'reachable' | 'spending' | 'income';
  /**
   * A constant of the app, set by its admin: named under the result with its date. Asked only when the admin has not set it.
   * Which one can depend on an answer: null before that answer, undefined when there is no constant for it.
   */
  from?: RateKey | ((answers: Answers) => RateKey | undefined | null);
  /** Months until this season, from the calendar. Shown beside the result, where it can be corrected. */
  season?: Season;
  /** The starting value is only an example, and the question says so. */
  example?: boolean;
  /** A line of its own under the question. */
  note?: boolean;
  /** Needed only when that amount is above zero. */
  when?: string;
}

/** What the money is for. Asked first, because it changes the advice. */
export const purpose: ToolField = { key: 'w', kind: 'purpose', start: 0 };
export const money = (key: string, start: number, extra: Partial<ToolField> = {}): ToolField => ({ key, kind: 'money', start, ...extra });
export const percent = (key: string, start: number, range: ToolField['range'] = [0, 60, 0.5], from?: ToolField['from']): ToolField => ({ key, kind: 'percent', start, range, from });
export const months = (key: string, start: number, max: number, min = 1): ToolField => ({ key, kind: 'months', start, range: [min, max, 1] });
export const years = (key: string, start: number, max: number, min = 1): ToolField => ({ key, kind: 'years', start, range: [min, max, 1] });
