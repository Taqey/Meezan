import { ApiError, unwrapApiResponse } from './api/contracts';

export {
  ApiError,
  formatApiError,
  isApiHttpResponse,
  parseLoginOutcome,
  unwrapApiResponse,
  unwrapPagination,
  unwrapPaginationItems,
  type ApiErrorResponse,
  type ApiHttpMessageResponse,
  type ApiHttpResponse,
  type LoginChallengePayload,
  type LoginOutcomePayload,
  type PaginatedOrList,
  type PaginationDto,
  type ParsedLoginOutcome,
} from './api/contracts';

export const API_BASE =
  process.env.NEXT_PUBLIC_API_URL || 'https://meezaan.runasp.net';

const ACCESS_KEY = 'meezan_access_token';
const REFRESH_KEY = 'meezan_refresh_token';
const USER_KEY = 'meezan_user';

export interface AuthUser {
  id: string;
  email: string;
  fullName: string;
  roles: string[];
  twoFactorEnabled?: boolean;
  phoneNumber?: string | null;
  emailConfirmed?: boolean;
}

export interface AuthSession {
  accessToken: string;
  refreshToken: string;
  user: AuthUser;
}

export function getStoredSession(): AuthSession | null {
  if (typeof window === 'undefined') return null;
  try {
    const accessToken = localStorage.getItem(ACCESS_KEY);
    const refreshToken = localStorage.getItem(REFRESH_KEY);
    const rawUser = localStorage.getItem(USER_KEY);
    if (!accessToken || !refreshToken || !rawUser) return null;
    return {
      accessToken,
      refreshToken,
      user: JSON.parse(rawUser) as AuthUser,
    };
  } catch {
    return null;
  }
}

export function saveStoredSession(session: AuthSession | null): void {
  if (typeof window === 'undefined') return;
  if (!session) {
    localStorage.removeItem(ACCESS_KEY);
    localStorage.removeItem(REFRESH_KEY);
    localStorage.removeItem(USER_KEY);
    return;
  }
  localStorage.setItem(ACCESS_KEY, session.accessToken);
  localStorage.setItem(REFRESH_KEY, session.refreshToken);
  localStorage.setItem(USER_KEY, JSON.stringify(session.user));
}

let refreshPromise: Promise<AuthSession | null> | null = null;

export async function refreshAccessToken(): Promise<AuthSession | null> {
  if (refreshPromise) return refreshPromise;
  const current = getStoredSession();
  if (!current?.refreshToken) return null;

  refreshPromise = (async () => {
    try {
      const res = await fetch(`${API_BASE}/api/auth/refresh`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ refreshToken: current.refreshToken }),
      });
      if (!res.ok) {
        saveStoredSession(null);
        return null;
      }
      const raw = await res.json();
      const data = unwrapApiResponse<AuthSession>(raw);
      if (!data?.accessToken || !data?.refreshToken || !data?.user) {
        saveStoredSession(null);
        return null;
      }
      const next: AuthSession = {
        accessToken: data.accessToken,
        refreshToken: data.refreshToken,
        user: data.user,
      };
      saveStoredSession(next);
      return next;
    } catch {
      return null;
    } finally {
      refreshPromise = null;
    }
  })();

  return refreshPromise;
}

async function apiFetchUncached<T = unknown>(
  path: string,
  init: RequestInit & { auth?: boolean } = {}
): Promise<T> {
  const { auth = false, headers, ...rest } = init;
  const session = auth ? getStoredSession() : null;

  const buildHeaders = (token?: string): HeadersInit => ({
    'Content-Type': 'application/json',
    ...(token ? { Authorization: `Bearer ${token}` } : {}),
    ...(headers || {}),
  });

  let res = await fetch(`${API_BASE}${path}`, {
    ...rest,
    headers: buildHeaders(session?.accessToken),
  });

  if (auth && res.status === 401 && session?.refreshToken) {
    const refreshed = await refreshAccessToken();
    if (refreshed?.accessToken) {
      res = await fetch(`${API_BASE}${path}`, {
        ...rest,
        headers: buildHeaders(refreshed.accessToken),
      });
    }
  }

  if (!res.ok) {
    let msg = `HTTP ${res.status}`;
    let traceId: string | undefined;
    try {
      const err = await res.json();
      if (err?.message) msg = err.message;
      if (typeof err?.traceId === 'string' && err.traceId) traceId = err.traceId;
    } catch {
      // ignore non-json error body
    }
    throw new ApiError(msg, res.status, traceId);
  }

  if (res.status === 204) return undefined as T;
  const raw = await res.json();
  return unwrapApiResponse<T>(raw);
}


// ---- Client-side GET cache: makes tab/page switches and back-navigation instant ----
const GET_TTL_MS = 120_000;
const getCache = new Map<string, { t: number; p: Promise<unknown> }>();

export function clearApiGetCache(prefix?: string) {
  if (!prefix) {
    getCache.clear();
    return;
  }
  for (const k of getCache.keys()) {
    if (k.startsWith(prefix)) getCache.delete(k);
  }
}

export function apiFetch<T = unknown>(
  path: string,
  init: RequestInit & { auth?: boolean } = {}
): Promise<T> {
  const method = (init.method || 'GET').toUpperCase();
  if (init.auth || method !== 'GET' || typeof window === 'undefined') {
    return apiFetchUncached<T>(path, init);
  }
  const hit = getCache.get(path);
  if (hit && Date.now() - hit.t < GET_TTL_MS) return hit.p as Promise<T>;
  const p = apiFetchUncached<T>(path, init);
  getCache.set(path, { t: Date.now(), p });
  p.catch(() => getCache.delete(path));
  return p;
}

const staticJsonCache = new Map<string, Promise<unknown>>();

/** Fetch a static /public JSON once per session (shared across pages). */
export function fetchStaticJson<T>(url: string): Promise<T | null> {
  let p = staticJsonCache.get(url);
  if (!p) {
    p = fetch(url)
      .then((r) => (r.ok ? r.json() : null))
      .catch(() => null);
    staticJsonCache.set(url, p);
  }
  return p as Promise<T | null>;
}
