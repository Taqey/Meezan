export interface ToolField {
  key: string;
  kind: 'money' | 'foreign' | 'rate' | 'percent' | 'months' | 'years' | 'days' | 'turn' | 'debts' | 'purpose';
  /** Shown as "for example" for money, used as the starting value for the rest. */
  start: number;
  range?: readonly [min: number, max: number, step: number];
  /** Filled from what the app already knows about the user. */
  mine?: 'savings' | 'zakatable' | 'spending' | 'income';
  /** A constant of the app, set by its admin: never asked, only named under the result. */
  from?: 'inflation' | 'referenceRate';
  /** The starting value is only an example, and the question says so. */
  example?: boolean;
  /** Asked only when that amount is above zero. */
  when?: string;
}

/** What the money is for. Asked first, because it changes the advice. */
export const purpose: ToolField = { key: 'w', kind: 'purpose', start: 0 };
export const money = (key: string, start: number, extra: Partial<ToolField> = {}): ToolField => ({ key, kind: 'money', start, ...extra });
export const percent = (key: string, start: number, range: ToolField['range'] = [0, 60, 0.5], from?: ToolField['from']): ToolField => ({ key, kind: 'percent', start, range, from });
export const months = (key: string, start: number, max: number, min = 1): ToolField => ({ key, kind: 'months', start, range: [min, max, 1] });
export const years = (key: string, start: number, max: number, min = 1): ToolField => ({ key, kind: 'years', start, range: [min, max, 1] });
