import type { SessionDto } from '@meezan/core/contracts/account/SessionDto';
import type { Lang } from '@meezan/core/contracts/common/Lang';
import { ApiError } from './ApiError';
import type { Transport, TransportRequest, TransportResponse } from './Transport';

export type QueryValue = string | number | boolean | readonly (string | number)[] | undefined;

export interface ApiDeps {
  transport: Transport;
  lang(): Lang;
  session(): SessionDto | null;
  /** Called with the new session after a refresh, or null when it ended. */
  onSession(session: SessionDto | null): void;
  /** The account has to be completed first. The session is still good. */
  onNeedsDetails(): void;
  /** Tells whether the server answers, for the offline states. */
  onReach(reached: boolean): void;
}

export interface Api {
  get<T>(path: string, options?: { query?: Record<string, QueryValue>; signal?: AbortSignal }): Promise<T>;
  /** Message-only writes give undefined. */
  post<T = void>(path: string, body?: unknown): Promise<T>;
  put<T = void>(path: string, body?: unknown): Promise<T>;
  delete<T = void>(path: string, body?: unknown): Promise<T>;
  /** A file as text. */
  text(path: string, query?: Record<string, QueryValue>): Promise<string>;
  forget(): void;
}

const EARLY = 30_000;

export function createApi(deps: ApiDeps): Api {
  const seen = new Map<string, { etag: string; data: unknown }>();
  let refreshing: Promise<SessionDto | null> | null = null;

  const reach = async (request: TransportRequest): Promise<TransportResponse> => {
    try {
      const response = await deps.transport(request);
      deps.onReach(true);
      return response;
    } catch (cause) {
      if (request.signal?.aborted) throw cause;
      deps.onReach(false);
      throw new ApiError('', 0);
    }
  };

  /** One refresh at a time: every waiting request shares it. */
  const refresh = (): Promise<SessionDto | null> => {
    refreshing ??= (async () => {
      const current = deps.session();
      if (!current) return null;
      const response = await reach({ method: 'POST', path: '/auth/refresh', headers: { 'Accept-Language': deps.lang() }, body: { refreshToken: current.refreshToken } });
      const refused = response.status === 400 || response.status === 401 || response.status === 403;
      // A busy or broken server does not sign anyone out; only a refused token does.
      if (response.status !== 200 && !refused) throw failure(response);
      const next = refused ? null : unwrap<SessionDto>(response.body);
      // The person may have left, or someone else signed in, while this was on its way.
      if (deps.session()?.refreshToken !== current.refreshToken) return deps.session();
      deps.onSession(next);
      return next;
    })().finally(() => { refreshing = null; });
    return refreshing;
  };

  const send = async (method: TransportRequest['method'], path: string, body?: unknown, signal?: AbortSignal): Promise<TransportResponse> => {
    const open = path.startsWith('/auth/') && path !== '/auth/password' && !/^\/auth\/2fa\/(setup|enable|disable)$/.test(path);
    let session = open ? null : deps.session();
    if (session && Date.parse(session.expiresAt) - Date.now() < EARLY) session = await refresh();
    const key = `${deps.lang()} ${path}`;
    const known = method === 'GET' ? seen.get(key) : undefined;
    const attempt = (token?: string) => reach({
      method, path, body, signal,
      headers: { 'Accept-Language': deps.lang(), ...(token ? { Authorization: `Bearer ${token}` } : {}), ...(known ? { 'If-None-Match': known.etag } : {}) },
    });
    let response = await attempt(session?.accessToken);
    if (response.status === 401 && session) {
      const next = await refresh();
      if (next) response = await attempt(next.accessToken);
    }
    if (response.status === 304 && known) return { status: 200, body: { data: known.data } };
    if (response.status >= 400) {
      const error = failure(response);
      if (error.code === 'detailsRequired') deps.onNeedsDetails();
      throw error;
    }
    if (method === 'GET' && response.etag) seen.set(key, { etag: response.etag, data: unwrap(response.body) });
    return response;
  };

  return {
    get: async <T>(path: string, options?: { query?: Record<string, QueryValue>; signal?: AbortSignal }) => unwrap<T>((await send('GET', path + search(options?.query), undefined, options?.signal)).body),
    post: async <T>(path: string, body?: unknown) => unwrap<T>((await send('POST', path, body)).body),
    put: async <T>(path: string, body?: unknown) => unwrap<T>((await send('PUT', path, body)).body),
    delete: async <T>(path: string, body?: unknown) => unwrap<T>((await send('DELETE', path, body)).body),
    text: async (path, query) => String((await send('GET', path + search(query))).body ?? ''),
    forget: () => seen.clear(),
  };
}

/** The envelope is { message, traceId, data }. */
function unwrap<T>(body: unknown): T {
  return (body && typeof body === 'object' && 'data' in body ? body.data : undefined) as T;
}

function failure({ status, body }: TransportResponse): ApiError {
  const { message, traceId, code } = (body && typeof body === 'object' ? body : {}) as { message?: string; traceId?: string; code?: string };
  return new ApiError(message ?? '', status, traceId, code);
}

function search(query?: Record<string, QueryValue>): string {
  const parts: string[] = [];
  for (const [key, value] of Object.entries(query ?? {})) {
    if (value === undefined || value === '') continue;
    for (const one of Array.isArray(value) ? value : [value]) parts.push(`${encodeURIComponent(key)}=${encodeURIComponent(String(one))}`);
  }
  return parts.length ? `?${parts.join('&')}` : '';
}
