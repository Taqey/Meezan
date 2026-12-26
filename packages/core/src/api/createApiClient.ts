import { ApiError } from './ApiError';
import type { AuthSession } from './AuthSession';
import type { TokenStorage } from './TokenStorage';
import { unwrapApiResponse } from './unwrapApiResponse';

export interface ApiRequestOptions extends RequestInit {
  auth?: boolean;
  skipCache?: boolean;
}

export interface ApiClient {
  request<T>(path: string, options?: ApiRequestOptions): Promise<T>;
  clearGetCache(): void;
}

export function createApiClient(baseUrl: string, storage: TokenStorage): ApiClient {
  const getCache = new Map<string, Promise<unknown>>();
  let refreshPromise: Promise<AuthSession | null> | null = null;

  async function refreshSession(): Promise<AuthSession | null> {
    if (refreshPromise) return refreshPromise;
    const current = storage.getSession();
    if (!current?.refreshToken) return null;

    refreshPromise = (async () => {
      try {
        const res = await fetch(`${baseUrl}/api/auth/refresh`, {
          method: 'POST',
          headers: { 'Content-Type': 'application/json' },
          body: JSON.stringify({ refreshToken: current.refreshToken }),
        });
        if (!res.ok) {
          storage.setSession(null);
          return null;
        }
        const raw = await res.json();
        const data = unwrapApiResponse<AuthSession>(raw);
        if (!data?.accessToken || !data?.refreshToken || !data?.user) {
          storage.setSession(null);
          return null;
        }
        storage.setSession(data);
        return data;
      } catch {
        return null;
      } finally {
        refreshPromise = null;
      }
    })();

    return refreshPromise;
  }

  async function executeFetch<T>(path: string, options: ApiRequestOptions = {}): Promise<T> {
    const { auth = false, skipCache: _skipCache, headers, ...rest } = options;
    const session = auth ? storage.getSession() : null;

    const isFormData = typeof FormData !== 'undefined' && rest.body instanceof FormData;
    const buildHeaders = (token?: string): HeadersInit => ({
      ...(isFormData ? {} : { 'Content-Type': 'application/json' }),
      ...(token ? { Authorization: `Bearer ${token}` } : {}),
      ...(headers || {}),
    });

    let res = await fetch(`${baseUrl}${path}`, {
      ...rest,
      headers: buildHeaders(session?.accessToken),
    });

    if (auth && res.status === 401 && session?.refreshToken) {
      const refreshed = await refreshSession();
      if (refreshed?.accessToken) {
        res = await fetch(`${baseUrl}${path}`, {
          ...rest,
          headers: buildHeaders(refreshed.accessToken),
        });
      }
    }

    if (!res.ok) {
      let message = `HTTP ${res.status}`;
      let traceId: string | undefined;
      try {
        const body = (await res.json()) as { message?: string; traceId?: string };
        if (body?.message) message = body.message;
        if (typeof body?.traceId === 'string' && body.traceId) traceId = body.traceId;
      } catch {
        // Ignore non-JSON error responses
      }
      throw new ApiError(message, res.status, traceId);
    }

    if (res.status === 204) return undefined as T;
    const raw = await res.json();
    return unwrapApiResponse<T>(raw);
  }

  return {
    request<T>(path: string, options: ApiRequestOptions = {}): Promise<T> {
      const method = (options.method || 'GET').toUpperCase();
      if (method === 'GET' && !options.auth && !options.skipCache) {
        const cached = getCache.get(path) as Promise<T> | undefined;
        if (cached) return cached;
        const pending = executeFetch<T>(path, options).catch((err) => {
          getCache.delete(path);
          throw err;
        });
        getCache.set(path, pending);
        return pending;
      }
      return executeFetch<T>(path, options);
    },
    clearGetCache(): void {
      getCache.clear();
    },
  };
}
