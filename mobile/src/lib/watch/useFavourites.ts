import type { FavouriteDto } from '@meezan/core/contracts/account/FavouriteDto';
import type { FavouriteKind } from '@meezan/core/contracts/account/FavouriteKind';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { api } from '@/lib/apiClient';
import { useErrorText } from '@/lib/errors/useErrorText';
import { keys } from '@/lib/queries/keys';
import { toast } from '@/lib/toast/toast';
import { useLocale } from '@/providers/useLocale';

export type Watched = Pick<FavouriteDto, 'kind' | 'code' | 'name' | 'logo' | 'price' | 'changePct'>;

/** Saved stocks and funds. The star answers at once and goes back if saving fails. */
export function useFavourites() {
  const { t } = useLocale();
  const client = useQueryClient();
  const errorText = useErrorText();
  const query = useQuery({ queryKey: keys.favourites, queryFn: ({ signal }) => api.get<FavouriteDto[]>('/favourites', { signal }) });
  const has = (kind: FavouriteKind, code: string) => !!query.data?.some((x) => x.kind === kind && x.code === code);
  const save = useMutation({
    scope: { id: 'favourites' },
    mutationFn: ({ item, on }: { item: Watched; on: boolean }) => (on ? api.post('/favourites', { kind: item.kind, code: item.code }) : api.delete(`/favourites/${item.kind}/${encodeURIComponent(item.code)}`)),
    onSuccess: (_, { item }) => { if (item.kind === 'stock') void client.invalidateQueries({ queryKey: keys.favouriteDividends }); },
    onError: (error) => { toast(errorText(error)); void client.invalidateQueries({ queryKey: keys.favourites }); },
  });
  const set = (item: Watched, on: boolean) => {
    client.setQueryData<FavouriteDto[]>(keys.favourites, (list = []) => [...list.filter((x) => !(x.kind === item.kind && x.code === item.code)), ...(on ? [item] : [])]);
    save.mutate({ item, on });
  };
  const toggle = (item: Watched) => {
    const on = !has(item.kind, item.code);
    set(item, on);
    toast(t(on ? 'favourites.added' : 'favourites.removed'), on ? undefined : { undo: () => set(item, true) });
  };
  return { query, has, toggle };
}
