import type { ExpenseBody } from '@meezan/core/contracts/money/ExpenseBody';
import type { MoneyWriteResultDto } from '@meezan/core/contracts/money/MoneyWriteResultDto';
import { create } from 'zustand';
import { ApiError } from '@/lib/api/ApiError';
import { api } from '@/lib/apiClient';
import { outboxStorage } from './outboxStorage';

/** `saved` is false while the expense still waits for a network. */
export interface SendOutcome {
  saved: boolean;
  result?: MoneyWriteResultDto;
}

interface OutboxState {
  waiting: ExpenseBody[];
  /** Written on the phone first, then sent. Throws only when the server refuses the expense. */
  add(expense: ExpenseBody): Promise<SendOutcome>;
  /** The request of an expense that is on its way right now. */
  onItsWay(clientId: string): Promise<SendOutcome> | undefined;
  drop(clientId: string): void;
  /** Sends what is waiting, in order. Returns how many went through. */
  flush(): Promise<number>;
  clear(): void;
}

/** One request per expense: saving and syncing at the same moment share it. */
const sending = new Map<string, Promise<SendOutcome>>();
let round: Promise<number> | null = null;

const RETRY = [401, 408, 429];

/** Expenses survive a missing network: the client id makes a retry the same expense, never a second one. */
export const useOutbox = create<OutboxState>((set, get) => {
  const drop = (clientId: string) => {
    outboxStorage.remove(clientId);
    set({ waiting: get().waiting.filter((x) => x.clientId !== clientId) });
  };
  const post = async (expense: ExpenseBody): Promise<SendOutcome> => {
    try {
      const result = await api.post<MoneyWriteResultDto>('/money/expenses', expense);
      drop(expense.clientId);
      return { saved: true, result };
    } catch (error) {
      const status = error instanceof ApiError ? error.status : 0;
      // The id is ours, so a conflict means an earlier try already arrived.
      if (status === 409) { drop(expense.clientId); return { saved: true }; }
      if (status >= 400 && status < 500 && !RETRY.includes(status)) { drop(expense.clientId); throw error; }
      return { saved: false };
    }
  };
  const send = (expense: ExpenseBody): Promise<SendOutcome> => {
    const known = sending.get(expense.clientId);
    if (known) return known;
    const request = post(expense).finally(() => sending.delete(expense.clientId));
    sending.set(expense.clientId, request);
    return request;
  };
  return {
    waiting: outboxStorage.list(),
    add: async (expense) => {
      outboxStorage.put(expense);
      set({ waiting: [...get().waiting.filter((x) => x.clientId !== expense.clientId), expense] });
      return send(expense);
    },
    onItsWay: (clientId) => sending.get(clientId),
    drop,
    flush: () => {
      round ??= (async () => {
        let sent = 0;
        for (const expense of get().waiting) {
          const outcome = await send(expense).catch(() => null);
          if (outcome?.saved) sent++;
          else if (outcome) break;
        }
        return sent;
      })().finally(() => { round = null; });
      return round;
    },
    clear: () => { outboxStorage.clear(); set({ waiting: [] }); },
  };
});
