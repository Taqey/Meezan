import { focusManager, QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { useEffect, useState } from 'react';
import type { ReactNode } from 'react';
import { AppState, Platform } from 'react-native';
import { ApiError } from '@/lib/api/ApiError';
import { usePreferences } from '@/lib/preferences/preferencesStore';

export function QueryProvider({ children }: { children: ReactNode }) {
  const [client] = useState(() => new QueryClient({
    defaultOptions: { queries: { staleTime: 30_000, gcTime: 30 * 60_000, networkMode: 'always', retry: (count, error) => count < 1 && !(error instanceof ApiError && error.status >= 400 && error.status < 500) } },
  }));
  const lang = usePreferences((s) => s.lang);
  const [known, setKnown] = useState(lang);
  useEffect(() => {
    if (Platform.OS === 'web') return;
    const watch = AppState.addEventListener('change', (state) => focusManager.setFocused(state === 'active'));
    return () => watch.remove();
  }, []);
  // Names come from the server in the user's language.
  useEffect(() => { if (known !== lang) { setKnown(lang); void client.invalidateQueries(); } }, [client, known, lang]);
  return <QueryClientProvider client={client}>{children}</QueryClientProvider>;
}
