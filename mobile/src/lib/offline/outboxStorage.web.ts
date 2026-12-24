import type { ExpenseBody } from '@meezan/core/contracts/money/ExpenseBody';
import { kv } from '@/lib/storage/kv';

const KEY = 'userExpenseOutbox';
type Row = ExpenseBody & { userId: string };
const read = (): Row[] => JSON.parse(kv.get(KEY) ?? '[]') as Row[];
const write = (list: Row[]) => kv.set(KEY, JSON.stringify(list));

/** Expenses written on this device and not yet confirmed by the server. Every row belongs to one user. */
export const outboxStorage = {
  list: (userId: string): ExpenseBody[] => read().filter((x) => x.userId === userId).map(({ userId: _, ...x }) => x),
  put: (userId: string, x: ExpenseBody): void => write([...read().filter((y) => y.clientId !== x.clientId), { ...x, userId }]),
  remove: (clientId: string): void => write(read().filter((x) => x.clientId !== clientId)),
  clear: (userId: string): void => write(read().filter((x) => x.userId !== userId)),
};
