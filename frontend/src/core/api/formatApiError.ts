import { ApiError } from './ApiError';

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
