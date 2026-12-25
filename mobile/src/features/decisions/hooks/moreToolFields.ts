import type { Season } from '@meezan/core/money/dates/nextSeason';
import { currencyOf } from './currencies';
import { money, months, percent, years } from './toolField';
import type { ToolField } from './toolField';
import type { MoreToolKey } from './toolList';

/** A rate that differs from one bank or shop to another, so the question calls it an example. */
const example = (key: string, start: number, range?: ToolField['range'], from?: ToolField['from']): ToolField => ({ ...percent(key, start, range, from), example: true });
const invested = percent('r', 20, undefined, 'safeReturn');
const foreign = (key: string, start: number): ToolField => ({ key, kind: 'foreign', start });
const currency: ToolField = { key: 'u', kind: 'currency', start: 0 };
const exchange: ToolField = { key: 'x', kind: 'rate', start: 50, range: [1, 200, 0.5], example: true, from: currencyOf };
const season = (amount: string, left: string, of: Season): ToolField[] => [money(amount, 0), { ...months(left, 1, 12), when: amount, season: of }];

export const moreToolFields: Record<MoreToolKey, readonly ToolField[]> = {
  card: [money('a', 20000), { ...percent('r', 3, [0, 10, 0.25]), note: true }, { ...percent('l', 5, [1, 100, 1]), note: true }, money('f', 100, { note: true })],
  certloan: [money('c', 100000), example('r', 18), money('b', 96000, { note: true }), money('a', 50000), example('w', 20), months('m', 12, 60)],
  finish: [money('p', 1500000), money('c', 300000), money('t', 2000000), money('m', 8000), invested, years('y', 5, 20)],
  carcost: [money('f', 2500), money('u', 1000), money('l', 12000)],
  biz: [money('a', 300000), money('b', 0, { note: true }), money('c', 100), money('f', 15000), money('w', 10000), invested],
  runway: [money('a', 0, { mine: 'reachable', note: true }), money('m', 0, { mine: 'spending' }), money('i', 0)],
  salary: [money('a', 15000), money('b', 0, { note: true })],
  abroad: [currency, exchange, foreign('s', 1500), foreign('l', 900), money('c', 0), months('k', 24, 120), money('h', 0, { mine: 'income' }), money('e', 0, { mine: 'spending' }), money('f', 0, { note: true })],
  goldcert: [money('a', 100000), years('y', 3, 10), example('r', 18.5, undefined, 'certificate'), money('b', 5800, { note: true }), money('c', 5500, { note: true })],
  tbill: [money('a', 100000), { key: 'd', kind: 'days', start: 364 }, example('r', 25, undefined, ({ d }) => (d ? `bill${d as 91 | 182 | 273 | 364}` : null))],
  fx: [currency, exchange, foreign('a', 1000), months('k', 12, 60), invested, example('w', 4, [0, 10, 0.25])],
  wedding: [money('f', 0), money('g', 0), money('h', 0), money('e', 0), money('o', 0), money('s', 0), months('k', 12, 60)],
  edu: [money('a', 40000), example('g', 10, [0, 50, 1], 'schoolFees'), years('u', 1, 18, 0), years('y', 12, 18)],
  season: [...season('a', 'b', 'ramadan'), ...season('c', 'd', 'eid'), ...season('e', 'f', 'school'), ...season('g', 'h', 'summer')],
};
