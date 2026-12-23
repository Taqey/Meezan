import type { PaginationDto } from './PaginationDto';

export type PaginatedOrList<T> =
  | PaginationDto<T>
  | { items?: T[]; totalItems?: number; totalCount?: number; totalPages?: number }
  | T[]
  | null
  | undefined;
