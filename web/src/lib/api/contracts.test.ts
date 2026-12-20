import { describe, expect, it } from 'vitest';
import {
  ApiError,
  formatApiError,
  isApiHttpResponse,
  unwrapApiResponse,
  unwrapPagination,
  unwrapPaginationItems,
} from './contracts';

describe('API response envelope helpers', () => {
  it('unwraps ApiHttpResponse<T> envelopes', () => {
    const payload = {
      message: 'Retrieved successfully',
      traceId: 'trace-123',
      data: { id: 42, name: 'COMI' },
    };

    expect(isApiHttpResponse(payload)).toBe(true);
    expect(unwrapApiResponse<{ id: number; name: string }>(payload)).toEqual({
      id: 42,
      name: 'COMI',
    });
  });

  it('unwraps ApiHttpResponse with null data as null', () => {
    const payload = { message: 'Empty', traceId: 'trace-null', data: null };

    expect(isApiHttpResponse(payload)).toBe(true);
    expect(unwrapApiResponse<unknown>(payload)).toBeNull();
  });

  it('passes through ApiHttpMessageResponse and legacy un-enveloped JSON', () => {
    const messageOnly = { message: 'Saved', traceId: 'trace-msg' };
    const legacy = { items: [1, 2, 3], totalCount: 3 };

    expect(isApiHttpResponse(messageOnly)).toBe(false);
    expect(unwrapApiResponse(messageOnly)).toEqual(messageOnly);
    expect(isApiHttpResponse(legacy)).toBe(false);
    expect(unwrapApiResponse(legacy)).toEqual(legacy);
  });
});

describe('Pagination normalization helpers', () => {
  it('normalizes PaginationDto<T>', () => {
    const page = { items: ['a', 'b'], totalItems: 10, totalPages: 5 };

    expect(unwrapPagination(page)).toEqual(page);
    expect(unwrapPaginationItems(page)).toEqual(['a', 'b']);
  });

  it('normalizes legacy { items, totalCount } payloads', () => {
    const legacy = { items: [1, 2], totalCount: 20, totalPages: 2 };

    expect(unwrapPagination(legacy)).toEqual({
      items: [1, 2],
      totalItems: 20,
      totalPages: 2,
    });
  });

  it('normalizes raw arrays and empty/null values', () => {
    expect(unwrapPagination(['x', 'y'])).toEqual({
      items: ['x', 'y'],
      totalItems: 2,
      totalPages: 1,
    });
    expect(unwrapPagination([])).toEqual({ items: [], totalItems: 0, totalPages: 0 });
    expect(unwrapPagination(null)).toEqual({ items: [], totalItems: 0, totalPages: 0 });
    expect(unwrapPagination(undefined)).toEqual({ items: [], totalItems: 0, totalPages: 0 });
    expect(unwrapPaginationItems(null)).toEqual([]);
  });
});

describe('ApiError and formatApiError', () => {
  it('includes TraceId only when requested and present', () => {
    const err = new ApiError('فشل الحفظ', 500, 'abc-trace-99');

    expect(err.name).toBe('ApiError');
    expect(err.status).toBe(500);
    expect(err.traceId).toBe('abc-trace-99');
    expect(formatApiError(err, 'fallback')).toBe('فشل الحفظ');
    expect(formatApiError(err, 'fallback', true)).toBe('فشل الحفظ (TraceId: abc-trace-99)');
    expect(formatApiError(new Error('plain error'), 'fallback', true)).toBe('plain error');
    expect(formatApiError('unknown', 'fallback', true)).toBe('fallback');
  });
});
