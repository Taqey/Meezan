import type { ExpenseBody } from '@meezan/core/contracts/money/ExpenseBody';
import { kv } from '@/lib/storage/kv';

const KEY = 'expenseOutbox';
const read = (): ExpenseBody[] => JSON.parse(kv.get(KEY) ?? '[]') as ExpenseBody[];
const write = (list: ExpenseBody[]) => kv.set(KEY, JSON.stringify(list));

/** Expenses written on this device and not yet confirmed by the server. */
export const outboxStorage = {
  list: read,
  put: (x: ExpenseBody): void => write([...read().filter((y) => y.clientId !== x.clientId), x]),
  remove: (clientId: string): void => write(read().filter((x) => x.clientId !== clientId)),
  clear: (): void => write([]),
};
