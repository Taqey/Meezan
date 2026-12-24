import type { ExpenseBody } from '@meezan/core/contracts/money/ExpenseBody';
import type { MoneyWriteResultDto } from '@meezan/core/contracts/money/MoneyWriteResultDto';
import { create } from 'zustand';
import { ApiError } from '@/lib/api/ApiError';
import { api } from '@/lib/apiClient';
import { useSession } from '@/lib/session/sessionStore';
import { userIdOf } from '@/lib/session/userIdOf';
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

const me = () => userIdOf(useSession.getState().session);
const mine = () => { const user = me(); return user ? outboxStorage.list(user) : []; };

/** Expenses survive a missing network: the client id makes a retry the same expense, never a second one. They stay with the user who wrote them. */
export const useOutbox = create<OutboxState>((set, get) => {
  const drop = (clientId: string) => {
    outboxStorage.remove(clientId);
    set({ waiting: get().waiting.filter((x) => x.clientId !== clientId) });
  };
  const post = async (expense: ExpenseBody, owner: string | null): Promise<SendOutcome> => {
    if (!owner || owner !== me()) return { saved: false };
    try {
      const result = await api.post<MoneyWriteResultDto>('/money/expenses', expense);
      drop(expense.clientId);
      return { saved: true, result };
    } catch (error) {
      const status = error instanceof ApiError ? error.status : 0;
      // Another conflict: the account is not complete yet, so the expense keeps waiting.
      if (error instanceof ApiError && error.code === 'detailsRequired') return { saved: false };
      // The id is ours, so a conflict means an earlier try already arrived.
      if (status === 409) { drop(expense.clientId); return { saved: true }; }
      if (status >= 400 && status < 500 && !RETRY.includes(status)) { drop(expense.clientId); throw error; }
      return { saved: false };
    }
  };
  const send = (expense: ExpenseBody): Promise<SendOutcome> => {
    const known = sending.get(expense.clientId);
    if (known) return known;
    const request = post(expense, me()).finally(() => sending.delete(expense.clientId));
    sending.set(expense.clientId, request);
    return request;
  };
  return {
    waiting: mine(),
    add: async (expense) => {
      const user = me();
      if (!user) return { saved: false };
      outboxStorage.put(user, expense);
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
    clear: () => { const user = me(); if (user) outboxStorage.clear(user); set({ waiting: [] }); },
  };
});

/** Another account sees its own waiting expenses only. */
useSession.subscribe((now, before) => {
  if (userIdOf(now.session) !== userIdOf(before.session)) useOutbox.setState({ waiting: mine() });
});
