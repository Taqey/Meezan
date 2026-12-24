import { money, months, percent, years } from './toolField';
import type { ToolField } from './toolField';
import type { MoreToolKey } from './toolList';

/** A rate nobody can look up for the user, so the question calls it an example. */
const example = (key: string, start: number, range?: ToolField['range']): ToolField => ({ ...percent(key, start, range), example: true });
const invested = percent('r', 18, [0, 60, 0.5], 'referenceRate');
const foreign = (key: string, start: number): ToolField => ({ key, kind: 'foreign', start });
const exchange: ToolField = { key: 'x', kind: 'rate', start: 50, range: [1, 200, 0.5], example: true };
const season = (amount: string, left: string, start: number): ToolField[] => [money(amount, 0), { ...months(left, start, 12), when: amount }];

export const moreToolFields: Record<MoreToolKey, readonly ToolField[]> = {
  card: [money('a', 20000), example('r', 3, [0, 10, 0.25]), example('l', 5, [1, 100, 1]), money('f', 0)],
  certloan: [money('a', 50000), example('r', 18), example('w', 20), months('m', 12, 60), example('p', 4, [0, 20, 0.5])],
  finish: [money('p', 1500000), money('c', 300000), money('t', 2000000), money('m', 8000), example('g', 10, [0, 50, 0.5]), invested, years('y', 5, 20)],
  carcost: [money('p', 600000), example('d', 10, [0, 40, 1]), money('f', 2500), money('u', 1000), money('l', 12000)],
  carwork: [money('p', 600000), money('i', 30000), example('c', 20, [0, 50, 1]), money('f', 8000), money('u', 2000), money('l', 12000), example('d', 12, [0, 40, 1]), invested],
  biz: [money('a', 300000), money('s', 80000), example('g', 60, [0, 100, 1]), money('f', 15000), money('w', 10000), invested],
  runway: [money('a', 0, { mine: 'savings' }), money('m', 0, { mine: 'spending' }), money('i', 0)],
  salary: [money('a', 15000), money('b', 0)],
  abroad: [foreign('s', 1500), foreign('l', 900), exchange, money('c', 0), months('k', 24, 120), money('h', 0, { mine: 'income' }), money('e', 0, { mine: 'spending' })],
  goldcert: [money('a', 100000), years('y', 3, 10), example('r', 18), example('g', 15), example('w', 4, [0, 25, 0.5]), example('s', 2, [0, 15, 0.5])],
  tbill: [money('a', 100000), example('r', 25), { key: 'd', kind: 'days', start: 364 }],
  fx: [foreign('a', 1000), exchange, months('k', 12, 60), example('g', 10, [-30, 60, 1]), invested, example('w', 3, [0, 10, 0.25])],
  wedding: [money('f', 0), money('g', 0), money('h', 0), money('e', 0), money('o', 0), money('s', 0), months('k', 12, 60)],
  edu: [money('a', 40000), example('g', 15, [0, 50, 1]), years('u', 1, 18, 0), years('y', 12, 18)],
  season: [...season('a', 'b', 2), ...season('c', 'd', 3), ...season('e', 'f', 9), ...season('g', 'h', 6)],
};
