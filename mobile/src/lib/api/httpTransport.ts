import type { Transport } from './Transport';

const TIMEOUT = 20_000;

export function httpTransport(baseUrl: string): Transport {
  return async ({ method, path, headers, body, signal }) => {
    const limit = new AbortController();
    const timer = setTimeout(() => limit.abort(), TIMEOUT);
    signal?.addEventListener('abort', () => limit.abort());
    try {
      const response = await fetch(`${baseUrl}/api/v1${path}`, {
        method, signal: limit.signal,
        headers: body === undefined ? headers : { ...headers, 'Content-Type': 'application/json' },
        body: body === undefined ? undefined : JSON.stringify(body),
      });
      const text = await response.text();
      const json = (response.headers.get('content-type') ?? '').includes('json');
      return { status: response.status, etag: response.headers.get('etag') ?? undefined, body: json && text ? JSON.parse(text) : text };
    } finally {
      clearTimeout(timer);
    }
  };
}
