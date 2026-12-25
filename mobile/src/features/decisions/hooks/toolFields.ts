import { moreToolFields } from './moreToolFields';
import { money, months, percent, purpose, years } from './toolField';
import type { ToolField } from './toolField';
import type { ToolKey } from './toolList';

/** What each tool asks, in order. */
export const toolFields: Record<ToolKey, readonly ToolField[]> = {
  ...moreToolFields,
  inst: [purpose, money('p', 10000), money('d', 0), money('m', 1000), months('k', 12, 84)],
  loan: [purpose, money('a', 100000), percent('r', 14), years('y', 3, 20), percent('e', 2, [0, 15, 0.5])],
  buy: [purpose, money('p', 12000)],
  debt: [money('a', 50000), percent('r', 30), money('m', 3000), money('x', 500)],
  cert: [money('a', 100000), percent('r', 18), months('m', 12, 60), money('b', 96000, { note: true }), { ...percent('w', 18.5, undefined, 'certificate'), example: true }],
  rent: [money('p', 3000000), money('m', 12000), percent('r', 20, undefined, 'safeReturn')],
  goal: [money('t', 120000), months('k', 24, 120), money('h', 0), percent('i', 12, [0, 50, 0.5], 'inflation')],
  gam: [money('m', 2000), months('k', 12, 36, 2), { key: 'p', kind: 'turn', start: 3 }, percent('r', 20, undefined, 'fixedIncome')],
  inf: [money('a', 100000), percent('i', 12, [0, 50, 0.5], 'inflation'), years('y', 5, 30)],
  zak: [money('a', 0, { mine: 'savings' }), money('g', 5600, { mine: 'gold' }), { key: 'd', kind: 'debts', start: 0 }],
  free: [money('m', 0, { mine: 'spending' })],
};
