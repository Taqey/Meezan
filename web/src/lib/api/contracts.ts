/** Standard backend envelope matching Meezan.WebApi.Contracts.Common.ApiHttpResponse<T>. */
export interface ApiHttpResponse<T> {
  message: string;
  traceId: string;
  data: T | null;
}

/** Standard backend message-only envelope matching ApiHttpMessageResponse. */
export interface ApiHttpMessageResponse {
  message: string;
  traceId: string;
}

/** Standard backend error envelope matching ApiErrorResponse. */
export interface ApiErrorResponse {
  message: string;
  traceId: string;
}

/** Standard backend pagination DTO matching Meezan.Application.Common.Models.Dto.PaginationDto<T>. */
export interface PaginationDto<T> {
  totalPages: number;
  totalItems: number;
  items: T[];
}

/** Accepts either PaginationDto<T>, legacy { items, totalCount }, or a plain array T[]. */
export type PaginatedOrList<T> =
  | PaginationDto<T>
  | { items?: T[]; totalItems?: number; totalCount?: number; totalPages?: number }
  | T[]
  | null
  | undefined;

export class ApiError extends Error {
  readonly status: number;
  readonly traceId?: string;

  constructor(message: string, status: number, traceId?: string) {
    super(message);
    this.name = 'ApiError';
    this.status = status;
    this.traceId = traceId;
  }
}

export function formatApiError(
  err: unknown,
  fallback: string,
  includeTraceId = false
): string {
  const message = err instanceof Error && err.message ? err.message : fallback;
  if (includeTraceId && err instanceof ApiError && err.traceId) {
    return `${message} (TraceId: ${err.traceId})`;
  }
  return message;
}

export function isApiHttpResponse(
  payload: unknown
): payload is ApiHttpResponse<unknown> {
  return (
    typeof payload === 'object' &&
    payload !== null &&
    'traceId' in payload &&
    'data' in payload
  );
}

/** Unwraps ApiHttpResponse<T> into T while passing through legacy un-enveloped payloads. */
export function unwrapApiResponse<T>(payload: unknown): T {
  if (isApiHttpResponse(payload)) {
    return payload.data as T;
  }
  return payload as T;
}

/** Normalizes PaginationDto<T>, legacy { items, totalCount }, or T[] into PaginationDto<T>. */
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

export function unwrapPaginationItems<T>(payload: PaginatedOrList<T>): T[] {
  return unwrapPagination<T>(payload).items;
}
