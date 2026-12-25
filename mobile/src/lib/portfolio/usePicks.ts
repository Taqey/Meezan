import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { useCallback } from 'react';
import { api } from '@/lib/apiClient';
import { useErrorText } from '@/lib/errors/useErrorText';
import { isolateName } from '@/lib/i18n/isolateName';
import { keys } from '@/lib/queries/keys';
import { toast } from '@/lib/toast/toast';
import { useLocale } from '@/providers/useLocale';

interface Picks {
  tickers: string[];
}

/** The stocks the user chose for the simplifier. The tap shows at once and is taken back if saving fails. */
export function usePicks() {
  const { t } = useLocale();
  const client = useQueryClient();
  const errorText = useErrorText();
  const query = useQuery({ queryKey: keys.picks, queryFn: ({ signal }) => api.get<Picks>('/portfolio/picks', { signal }) });
  const tickers = query.data?.tickers ?? [];
  const { mutate } = useMutation({
    scope: { id: 'picks' },
    mutationFn: (next: string[]) => api.put<Picks>('/portfolio/picks', { tickers: next }),
    onError: (error) => { toast(errorText(error)); void client.invalidateQueries({ queryKey: keys.picks }); },
  });
  // Stays the same function, so a tap redraws one row and not the whole list.
  const toggle = useCallback((ticker: string) => {
    const now = client.getQueryData<Picks>(keys.picks)?.tickers ?? [];
    const on = !now.includes(ticker);
    const next = on ? [...now, ticker] : now.filter((x) => x !== ticker);
    client.setQueryData<Picks>(keys.picks, { tickers: next });
    mutate(next);
    toast(t(on ? 'stocks.added' : 'stocks.removed'));
  }, [client, mutate, t]);
  /** Puts one share in the place of another without a message. Either may be missing. */
  const swap = useCallback((out?: string, into?: string) => {
    const now = client.getQueryData<Picks>(keys.picks)?.tickers ?? [];
    const next = [...now.filter((x) => x !== out && x !== into), ...(into ? [into] : [])];
    client.setQueryData<Picks>(keys.picks, { tickers: next });
    mutate(next);
  }, [client, mutate]);
  return {
    tickers,
    swap,
    has: (ticker: string) => tickers.includes(ticker),
    toggle,
    label: (ticker: string, name: string) => t(tickers.includes(ticker) ? 'stocks.remove' : 'stocks.add', { name: isolateName(name) }),
  };
}
