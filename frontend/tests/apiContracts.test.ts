import { describe, expect, it } from 'vitest';
import { ApiError } from '@meezan/core/api/ApiError';
import { formatApiError } from '@meezan/core/api/formatApiError';
import { unwrapApiResponse } from '@meezan/core/api/unwrapApiResponse';
import { unwrapPagination } from '@meezan/core/api/unwrapPagination';

describe('API Contracts', () => {
  it('unwraps ApiHttpResponse<T> and passes through legacy payloads', () => {
    expect(unwrapApiResponse({ message: 'ok', traceId: 't-1', data: { id: 42 } })).toEqual({ id: 42 });
    expect(unwrapApiResponse({ id: 99 })).toEqual({ id: 99 });
  });

  it('normalizes PaginationDto<T> and plain arrays', () => {
    expect(unwrapPagination([1, 2, 3])).toEqual({
      items: [1, 2, 3],
      totalItems: 3,
      totalPages: 1,
    });
    expect(unwrapPagination({ items: ['a'], totalItems: 10, totalPages: 5 })).toEqual({
      items: ['a'],
      totalItems: 10,
      totalPages: 5,
    });
  });

  it('formats ApiError with optional TraceId', () => {
    const err = new ApiError('Bad Request', 400, 'trace-123');
    expect(formatApiError(err, 'Fallback', false)).toBe('Bad Request');
    expect(formatApiError(err, 'Fallback', true)).toBe('Bad Request (TraceId: trace-123)');
  });
});
