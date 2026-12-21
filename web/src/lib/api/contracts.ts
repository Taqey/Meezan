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

/** 2FA login challenge payload matching TwoFactorLoginChallengeDto. */
export interface LoginChallengePayload {
  requiresTwoFactor?: boolean;
  challengeToken: string;
  hasPhone?: boolean;
  hasEmail?: boolean;
}

/** Login payload matching LoginOutcomeDto ({ session, challenge }) or legacy flat shape. */
export interface LoginOutcomePayload<TSession = unknown> {
  session?: TSession | null;
  challenge?: LoginChallengePayload | null;
  requiresTwoFactor?: boolean;
  challengeToken?: string;
  hasPhone?: boolean;
  hasEmail?: boolean;
  accessToken?: string;
  refreshToken?: string;
  user?: unknown;
}

export type ParsedLoginOutcome<TSession> =
  | {
      kind: 'challenge';
      challengeToken: string;
      hasPhone: boolean;
      hasEmail: boolean;
    }
  | {
      kind: 'session';
      session: TSession;
    };

function isValidSessionShape<TSession extends { accessToken: string; refreshToken: string; user: unknown }>(
  value: unknown
): value is TSession {
  if (!value || typeof value !== 'object') return false;
  const candidate = value as Record<string, unknown>;
  return (
    typeof candidate.accessToken === 'string' &&
    candidate.accessToken.length > 0 &&
    typeof candidate.refreshToken === 'string' &&
    candidate.refreshToken.length > 0 &&
    candidate.user !== null &&
    typeof candidate.user === 'object'
  );
}

/** Normalizes /api/auth/login response from LoginOutcomeDto or legacy flat payloads. */
export function parseLoginOutcome<
  TSession extends { accessToken: string; refreshToken: string; user: unknown }
>(payload: unknown): ParsedLoginOutcome<TSession> {
  if (!payload || typeof payload !== 'object') {
    throw new Error('استجابة تسجيل الدخول غير مكتملة من الخادم.');
  }

  const data = payload as LoginOutcomePayload<TSession>;

  if (data.challenge && typeof data.challenge.challengeToken === 'string' && data.challenge.challengeToken.length > 0) {
    return {
      kind: 'challenge',
      challengeToken: data.challenge.challengeToken,
      hasPhone: Boolean(data.challenge.hasPhone),
      hasEmail: data.challenge.hasEmail !== false,
    };
  }

  if (isValidSessionShape<TSession>(data.session)) {
    return { kind: 'session', session: data.session };
  }

  if (data.requiresTwoFactor && typeof data.challengeToken === 'string' && data.challengeToken.length > 0) {
    return {
      kind: 'challenge',
      challengeToken: data.challengeToken,
      hasPhone: Boolean(data.hasPhone),
      hasEmail: data.hasEmail !== false,
    };
  }

  if (isValidSessionShape<TSession>(data)) {
    return { kind: 'session', session: data };
  }

  throw new Error('استجابة تسجيل الدخول غير مكتملة من الخادم.');
}
