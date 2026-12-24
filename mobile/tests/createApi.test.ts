import type { SessionDto } from '@meezan/core/contracts/account/SessionDto';
import { ApiError } from '@/lib/api/ApiError';
import { createApi } from '@/lib/api/createApi';
import type { TransportRequest, TransportResponse } from '@/lib/api/Transport';

const session = (n: number): SessionDto => ({ accessToken: `a${n}`, refreshToken: `r${n}`, expiresAt: '2099-01-01T00:00:00Z' });

function setup(answer: (r: TransportRequest) => TransportResponse | Promise<TransportResponse>, start: SessionDto | null = session(1)) {
  let current = start;
  const reached: boolean[] = [];
  const sent: TransportRequest[] = [];
  const api = createApi({ transport: async (r) => { sent.push(r); return answer(r); }, lang: () => 'ar', session: () => current, onSession: (s) => { current = s; }, onNeedsDetails: () => undefined, onReach: (x) => reached.push(x) });
  return { api, sent, reached, session: () => current };
}

describe('createApi', () => {
  it('unwraps the envelope and sends the language and the token', async () => {
    const { api, sent } = setup(() => ({ status: 200, body: { message: '', traceId: 't', data: { ok: 1 } } }));
    await expect(api.get('/home')).resolves.toEqual({ ok: 1 });
    expect(sent[0]?.headers).toMatchObject({ 'Accept-Language': 'ar', Authorization: 'Bearer a1' });
  });

  it('refreshes once for many expired requests and repeats each of them', async () => {
    const { api, sent, session: now } = setup(async (r) => {
      if (r.path === '/auth/refresh') { await new Promise((done) => setTimeout(done, 10)); return { status: 200, body: { data: session(2) } }; }
      return r.headers.Authorization === 'Bearer a2' ? { status: 200, body: { data: r.path } } : { status: 401, body: {} };
    });
    await expect(Promise.all([api.get('/a'), api.get('/b'), api.get('/c')])).resolves.toEqual(['/a', '/b', '/c']);
    expect(sent.filter((r) => r.path === '/auth/refresh')).toHaveLength(1);
    expect(now()?.accessToken).toBe('a2');
  });

  it('ends the session when the refresh is refused', async () => {
    const { api, session: now } = setup(() => ({ status: 401, body: { message: 'no', traceId: 't1' } }));
    await expect(api.get('/a')).rejects.toMatchObject({ status: 401 });
    expect(now()).toBeNull();
  });

  it('keeps the session when the network drops during a refresh', async () => {
    const { api, session: now } = setup((r) => { if (r.path === '/auth/refresh') throw new TypeError('offline'); return { status: 401, body: {} }; });
    await expect(api.get('/a')).rejects.toMatchObject({ status: 0 });
    expect(now()?.accessToken).toBe('a1');
  });

  it('answers a 304 from what it already has', async () => {
    const { api, sent } = setup((r) => (r.headers['If-None-Match'] === '"1"' ? { status: 304 } : { status: 200, etag: '"1"', body: { data: [1, 2] } }));
    await api.get('/list');
    await expect(api.get('/list')).resolves.toEqual([1, 2]);
    expect(sent[1]?.headers['If-None-Match']).toBe('"1"');
  });

  it('gives errors their message, status, trace id and code', async () => {
    const { api } = setup(() => ({ status: 422, body: { message: 'غلط', traceId: 't9', code: 'bad' } }));
    const error = await api.post('/x', {}).catch((e: unknown) => e);
    expect(error).toBeInstanceOf(ApiError);
    expect(error).toMatchObject({ message: 'غلط', status: 422, traceId: 't9', code: 'bad' });
  });

  it('says when the server was not reached', async () => {
    const { api, reached } = setup(() => { throw new TypeError('offline'); });
    await expect(api.get('/a')).rejects.toMatchObject({ status: 0 });
    expect(reached).toEqual([false]);
  });

  it('repeats a key for every value of a list', async () => {
    const { api, sent } = setup(() => ({ status: 200, body: {} }));
    await api.get('/market/stocks', { query: { sectorId: [1, 2], q: '', page: 1 } });
    expect(sent[0]?.path).toBe('/market/stocks?sectorId=1&sectorId=2&page=1');
  });
});
