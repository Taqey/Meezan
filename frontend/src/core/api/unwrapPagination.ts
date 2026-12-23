import type { PaginatedOrList } from './PaginatedOrList';
import type { PaginationDto } from './PaginationDto';

export function unwrapPagination<T>(payload: PaginatedOrList<T>): PaginationDto<T> {
  if (Array.isArray(payload)) {
    return {
      items: payload,
      totalItems: payload.length,
      totalPages: payload.length > 0 ? 1 : 0,
    };
  }

  if (payload && typeof payload === 'object' && Array.isArray(payload.items)) {
    const items = payload.items;
    const totalItems =
      typeof payload.totalItems === 'number'
        ? payload.totalItems
        : 'totalCount' in payload && typeof payload.totalCount === 'number'
        ? payload.totalCount
        : items.length;
    const totalPages =
      typeof payload.totalPages === 'number'
        ? payload.totalPages
        : totalItems > 0
        ? 1
        : 0;
    return { items, totalItems, totalPages };
  }

  return { items: [], totalItems: 0, totalPages: 0 };
}
