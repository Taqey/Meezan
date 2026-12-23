import type { ApiHttpResponse } from './ApiHttpResponse';

function isApiHttpResponse(payload: unknown): payload is ApiHttpResponse<unknown> {
  return (
    typeof payload === 'object' &&
    payload !== null &&
    'traceId' in payload &&
    'data' in payload
  );
}

export function unwrapApiResponse<T>(payload: unknown): T {
  if (isApiHttpResponse(payload)) {
    return payload.data as T;
  }
  return payload as T;
}
