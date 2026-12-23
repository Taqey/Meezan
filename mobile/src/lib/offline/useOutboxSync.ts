import { useEffect } from 'react';
import { AppState } from 'react-native';
import { useConnection } from '@/lib/api/connectionStore';
import { useRefreshMoney } from '@/lib/queries/useRefreshMoney';
import { useSession } from '@/lib/session/sessionStore';
import { useOutbox } from './outboxStore';

const EVERY = 15_000;

/** Tries the waiting expenses again when the network is back, when the app opens, and now and then. */
export function useOutboxSync(): void {
  const waiting = useOutbox((s) => s.waiting.length);
  const inside = useSession((s) => s.status === 'in');
  const online = useConnection((s) => s.online);
  const refresh = useRefreshMoney();
  useEffect(() => {
    if (!inside || !waiting) return;
    const send = () => void useOutbox.getState().flush().then((sent) => { if (sent) refresh(); });
    if (online) send();
    const timer = setInterval(send, EVERY);
    const watch = AppState.addEventListener('change', (state) => { if (state === 'active') send(); });
    return () => { clearInterval(timer); watch.remove(); };
  }, [inside, online, refresh, waiting]);
}
