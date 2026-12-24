import type { SessionDto } from '@meezan/core/contracts/account/SessionDto';
import { create } from 'zustand';
import { secureStorage } from '@/lib/storage/secureStorage';

const KEY = 'meezan.session';

type SessionEnd = 'left' | 'deleted' | 'expired';

interface SessionState {
  status: 'loading' | 'out' | 'in';
  session: SessionDto | null;
  /** Why there is no session: the user left or deleted the account, or the server ended it. */
  ended: SessionEnd | null;
  load(): Promise<void>;
  save(session: SessionDto | null, ended?: SessionEnd): void;
  /** An account from the old site answers a few questions before anything personal opens. */
  setNeedsDetails(needs: boolean): void;
}

/** Tokens live in the phone's encrypted storage; memory holds a copy for requests. */
export const useSession = create<SessionState>((set, get) => ({
  status: 'loading',
  session: null,
  ended: null,
  load: async () => {
    let session: SessionDto | null = null;
    try {
      session = JSON.parse((await secureStorage.get(KEY)) ?? 'null') as SessionDto | null;
    } catch {
      session = null;
    }
    set({ session, status: session ? 'in' : 'out' });
  },
  save: (session, ended = 'expired') => {
    set({ session, status: session ? 'in' : 'out', ended: session ? null : ended });
    void (session ? secureStorage.set(KEY, JSON.stringify(session)) : secureStorage.remove(KEY));
  },
  setNeedsDetails: (needs) => {
    const { session, save } = get();
    if (session && !!session.needsDetails !== needs) save({ ...session, needsDetails: needs || undefined });
  },
}));
