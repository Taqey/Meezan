import type { ToolKey } from './toolList';

export interface ToolField {
  key: string;
  kind: 'money' | 'percent' | 'months' | 'years' | 'turn' | 'debts';
  /** Shown as "for example" for money, used as the starting value for the rest. */
  start: number;
  range?: readonly [min: number, max: number, step: number];
  /** Filled from what the app already knows about the user. */
  mine?: 'savings' | 'spending' | 'gold';
  /** Filled from the server's assumptions. */
  from?: 'inflation' | 'referenceRate';
}

const money = (key: string, start: number, extra: Partial<ToolField> = {}): ToolField => ({ key, kind: 'money', start, ...extra });
const percent = (key: string, start: number, range: ToolField['range'] = [0, 60, 0.5], from?: ToolField['from']): ToolField => ({ key, kind: 'percent', start, range, from });
const months = (key: string, start: number, max: number, min = 1): ToolField => ({ key, kind: 'months', start, range: [min, max, 1] });
const years = (key: string, start: number, max: number): ToolField => ({ key, kind: 'years', start, range: [1, max, 1] });

/** What each tool asks, in order. */
export const toolFields: Record<ToolKey, readonly ToolField[]> = {
  inst: [money('p', 10000), money('d', 0), money('m', 1000), months('k', 12, 84)],
  loan: [money('a', 100000), percent('r', 14), years('y', 3, 20), percent('e', 2, [0, 15, 0.5])],
  buy: [money('p', 12000)],
  debt: [money('a', 50000), percent('r', 30), money('m', 3000), money('x', 500)],
  cert: [money('a', 100000), percent('r', 18), months('m', 12, 60), percent('p', 4, [0, 20, 0.5]), percent('w', 22)],
  rent: [money('p', 3000000), money('m', 12000), percent('g', 10, [0, 50, 0.5]), percent('r', 18, [0, 60, 0.5], 'referenceRate')],
  goal: [money('t', 120000), months('k', 24, 120), money('h', 0), percent('i', 12, [0, 50, 0.5], 'inflation')],
  gam: [money('m', 2000), months('k', 12, 36, 2), { key: 'p', kind: 'turn', start: 3 }, percent('r', 18, [0, 60, 0.5], 'referenceRate')],
  inf: [money('a', 100000), percent('i', 12, [0, 50, 0.5], 'inflation'), years('y', 5, 30)],
  zak: [money('a', 0, { mine: 'savings' }), money('g', 5600, { mine: 'gold' }), { key: 'd', kind: 'debts', start: 0 }],
  free: [money('m', 0, { mine: 'spending' }), percent('r', 4, [1, 10, 0.5])],
};
