export function appendUniqueByKey<T, K extends string | number>(
  existing: T[],
  incoming: T[],
  getKey: (item: T) => K
): T[] {
  const seen = new Set<K>(existing.map(getKey));
  const next = [...existing];
  for (const item of incoming) {
    const key = getKey(item);
    if (!seen.has(key)) {
      seen.add(key);
      next.push(item);
    }
  }
  return next;
}

export function sliceLocalPages<T>(
  allItems: T[],
  page: number,
  pageSize = 20
): { displayed: T[]; hasMore: boolean } {
  const safePage = Math.max(1, page);
  const count = safePage * pageSize;
  return {
    displayed: allItems.slice(0, count),
    hasMore: count < allItems.length,
  };
}

export function computeFundsInfiniteState<T>({
  apiItems,
  apiTotal,
  startaOnlyItems,
  page,
  pageSize = 20,
}: {
  apiItems: T[];
  apiTotal: number;
  startaOnlyItems: T[];
  page: number;
  pageSize?: number;
}): {
  displayed: T[];
  totalCount: number;
  hasMore: boolean;
  needsBackendForPage: (targetPage: number) => boolean;
} {
  const apiPages = Math.ceil(Math.max(0, apiTotal) / pageSize);
  const needsBackendForPage = (targetPage: number) => targetPage <= apiPages;

  let displayed: T[];
  if (apiPages === 0) {
    const startaLimit = Math.max(1, page) * pageSize;
    displayed = startaOnlyItems.slice(0, startaLimit);
  } else if (page <= apiPages) {
    displayed = apiItems;
  } else {
    const extraPages = page - apiPages;
    const startaLimit = extraPages * pageSize;
    displayed = [...apiItems, ...startaOnlyItems.slice(0, startaLimit)];
  }

  const totalCount = Math.max(0, apiTotal) + startaOnlyItems.length;
  const hasMore =
    apiPages === 0
      ? displayed.length < startaOnlyItems.length
      : page < apiPages || displayed.length < totalCount;

  return {
    displayed,
    totalCount,
    hasMore,
    needsBackendForPage,
  };
}
