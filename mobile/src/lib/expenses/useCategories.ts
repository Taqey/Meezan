import type { CategoryDto } from '@meezan/core/contracts/money/CategoryDto';
import { useQuery } from '@tanstack/react-query';
import { useMemo } from 'react';
import { api } from '@/lib/apiClient';
import { keys } from '@/lib/queries/keys';

export interface CategoryBook {
  all: CategoryDto[];
  parents: CategoryDto[];
  childrenOf(id: number): CategoryDto[];
  byId(id: number): CategoryDto | undefined;
  parentOf(id: number): CategoryDto | undefined;
}

const book = (all: CategoryDto[]): CategoryBook => {
  const map = new Map(all.map((c) => [c.id, c]));
  return {
    all,
    parents: all.filter((c) => c.parentId === undefined),
    childrenOf: (id) => all.filter((c) => c.parentId === id),
    byId: (id) => map.get(id),
    parentOf: (id) => map.get(map.get(id)?.parentId ?? -1),
  };
};

/** The category tree, with quick lookups. */
export function useCategories() {
  const query = useQuery({ queryKey: keys.categories, staleTime: Infinity, queryFn: ({ signal }) => api.get<CategoryDto[]>('/money/categories', { signal }) });
  const value = useMemo(() => book(query.data ?? []), [query.data]);
  return { ...value, query };
}
