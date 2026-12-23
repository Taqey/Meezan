import type { ExpenseBody } from '@meezan/core/contracts/money/ExpenseBody';
import type { MoneyWriteResultDto } from '@meezan/core/contracts/money/MoneyWriteResultDto';
import { create } from 'zustand';
import { ApiError } from '@/lib/api/ApiError';
import { api } from '@/lib/apiClient';
import { outboxStorage } from './outboxStorage';

interface OutboxState {
  waiting: ExpenseBody[];
  /** Written on the phone first. The result comes back when the server answered, undefined when it has to wait. */
  add(expense: ExpenseBody): Promise<MoneyWriteResultDto | undefined>;
  drop(clientId: string): void;
  /** Sends what is waiting, in order. Returns how many went through. */
  flush(): Promise<number>;
  clear(): void;
}

let sending: Promise<number> | null = null;

/** Expenses survive a missing network: the client id makes a retry the same expense, never a second one. */
export const useOutbox = create<OutboxState>((set, get) => {
  const drop = (clientId: string) => {
    outboxStorage.remove(clientId);
    set({ waiting: get().waiting.filter((x) => x.clientId !== clientId) });
  };
  const send = async (expense: ExpenseBody): Promise<MoneyWriteResultDto | undefined> => {
    try {
      const result = await api.post<MoneyWriteResultDto>('/money/expenses', expense);
      drop(expense.clientId);
      return result;
    } catch (error) {
      const refused = error instanceof ApiError && error.status >= 400 && error.status < 500 && ![401, 408, 429].includes(error.status);
      if (refused) { drop(expense.clientId); throw error; }
      return undefined;
    }
  };
  return {
    waiting: outboxStorage.list(),
    add: async (expense) => {
      outboxStorage.put(expense);
      set({ waiting: [...get().waiting.filter((x) => x.clientId !== expense.clientId), expense] });
      return send(expense);
    },
    drop,
    flush: () => {
      sending ??= (async () => {
        let sent = 0;
        for (const expense of get().waiting) {
          const result = await send(expense).catch(() => undefined);
          if (!result) { if (get().waiting.some((x) => x.clientId === expense.clientId)) break; continue; }
          sent++;
        }
        return sent;
      })().finally(() => { sending = null; });
      return sending;
    },
    clear: () => { outboxStorage.clear(); set({ waiting: [] }); },
  };
});
