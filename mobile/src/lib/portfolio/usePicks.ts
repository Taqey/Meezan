import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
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
  const save = useMutation({
    scope: { id: 'picks' },
    mutationFn: (next: string[]) => api.put<Picks>('/portfolio/picks', { tickers: next }),
    onError: (error) => { toast(errorText(error)); void client.invalidateQueries({ queryKey: keys.picks }); },
  });
  const toggle = (ticker: string) => {
    const now = client.getQueryData<Picks>(keys.picks)?.tickers ?? tickers;
    const on = !now.includes(ticker);
    const next = on ? [...now, ticker] : now.filter((x) => x !== ticker);
    client.setQueryData<Picks>(keys.picks, { tickers: next });
    save.mutate(next);
    return on;
  };
  return {
    tickers,
    has: (ticker: string) => tickers.includes(ticker),
    toggle: (ticker: string) => { const on = toggle(ticker); toast(t(on ? 'stocks.added' : 'stocks.removed')); },
    label: (ticker: string, name: string) => t(tickers.includes(ticker) ? 'stocks.remove' : 'stocks.add', { name: isolateName(name) }),
  };
}
