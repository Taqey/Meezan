import { usePreferences } from '@/lib/preferences/preferencesStore';
import { useSession } from '@/lib/session/sessionStore';
import { useConnection } from './api/connectionStore';
import { createApi } from './api/createApi';
import { httpTransport } from './api/httpTransport';
import type { Transport } from './api/Transport';

const DEFAULT_URL = 'http://localhost:5080';

function transport(): Transport {
  // The mock server is left out of the bundle unless it was asked for.
  // eslint-disable-next-line @typescript-eslint/no-require-imports
  if (process.env.EXPO_PUBLIC_API === 'mock') return (require('./mock/mockTransport') as typeof import('./mock/mockTransport')).mockTransport;
  return httpTransport(process.env.EXPO_PUBLIC_API_URL ?? DEFAULT_URL);
}

/** Every request of the app goes through here. */
export const api = createApi({
  transport: transport(),
  lang: () => usePreferences.getState().lang,
  session: () => useSession.getState().session,
  onSession: (session) => useSession.getState().save(session),
  onNeedsDetails: () => useSession.getState().setNeedsDetails(true),
  onReach: (reached) => useConnection.getState().set(reached),
});
