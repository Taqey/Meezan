import type { Transport, TransportRequest, TransportResponse } from '@/lib/api/Transport';
import type { MockHandler } from './MockContext';
import { MockError } from './MockError';
import type { MockState } from './MockState';
import { accountRoutes } from './routes/accountRoutes';
import { assistantRoutes } from './routes/assistantRoutes';
import { marketRoutes } from './routes/marketRoutes';
import { moneyRoutes } from './routes/moneyRoutes';
import { scenario } from './scenarios';
import type { ScenarioName } from './scenarios';

const table: { method: string; pattern: RegExp; handler: MockHandler; open: boolean }[] = Object.entries({ ...accountRoutes, ...moneyRoutes, ...assistantRoutes, ...marketRoutes })
  .sort(([a], [b]) => a.split(':').length - b.split(':').length)
  .map(([route, handler]) => {
    const [method = '', path = ''] = route.split(' ');
    return { method, handler, open: /^\/(market|legal|assumptions)/.test(path) || (/^\/auth\//.test(path) && !/\/auth\/(password|2fa\/(setup|enable|disable))$/.test(path)), pattern: new RegExp(`^${path.replace(/:\w+/g, '([^/]+)')}$`) };
  });

/** A screenshot run can ask for another starting point before the page loads. */
const asked = globalThis.sessionStorage?.getItem('mock.scenario') as ScenarioName | null | undefined;
let state: MockState = scenario(asked ?? 'year');

/** For tests and screenshots only. */
export const mockServer = {
  delay: 260,
  offline: false,
  /** Refuses every token, refresh included. */
  endSession: false,
  failNext: 0,
  /** A status to refuse the next request with. */
  refuseNext: 0,
  calls: [] as { method: string; path: string }[],
  use: (name: ScenarioName) => { state = scenario(name); },
  read: () => state,
};

/** Answers like the real API: same paths, same envelope, same status codes. */
export const mockTransport: Transport = async (request) => {
  if (mockServer.delay) await new Promise((done) => setTimeout(done, mockServer.delay));
  if (mockServer.offline) throw new TypeError('Network request failed');
  mockServer.calls.push({ method: request.method, path: request.path });
  return answer(request);
};

function answer({ method, path, headers, body }: TransportRequest): TransportResponse {
  const lang = headers['Accept-Language'] === 'en' ? 'en' : 'ar';
  const traceId = `mock-${mockServer.calls.length}`;
  const [route = '', search = ''] = path.split('?');
  const signedIn = headers.Authorization !== undefined;
  if (mockServer.failNext > 0) { mockServer.failNext--; return { status: 500, body: { message: lang === 'ar' ? 'حصلت مشكلة عندنا. جرّب تاني.' : 'Something went wrong on our side. Try again.', traceId } }; }
  if (mockServer.refuseNext) { const status = mockServer.refuseNext; mockServer.refuseNext = 0; return { status, body: { message: String(status), traceId } }; }
  const found = table.find((x) => x.method === method && x.pattern.test(route));
  if (!found) return { status: 404, body: { message: `${method} ${route}`, traceId } };
  if (mockServer.endSession && (!found.open || route === '/auth/refresh')) return { status: 401, body: { message: '', traceId } };
  if (!found.open && !signedIn) return { status: 401, body: { message: '', traceId } };
  if (state.needsDetails && !found.open && route !== '/me' && !route.startsWith('/auth/')) return { status: 409, body: { message: lang === 'ar' ? 'كمّل بياناتك الأول.' : 'Complete your details first.', traceId, code: 'detailsRequired' } };
  try {
    const params = (found.pattern.exec(route) ?? []).slice(1).map(decodeURIComponent);
    const data = found.handler({ state, lang, body: structuredCopy(body), query: new URLSearchParams(search), params, signedIn, replace: (next) => { state = next; } });
    if (route === '/me/export') return { status: 200, body: data };
    return { status: 200, body: { message: '', traceId, ...(data === undefined ? {} : { data: structuredCopy(data) }) } };
  } catch (error) {
    if (error instanceof MockError) return { status: error.status, body: { message: error.message, traceId, code: error.code } };
    throw error;
  }
}

/** Through JSON, so undefined values disappear exactly as they do on the wire. */
const structuredCopy = <T>(value: T): T => (value === undefined ? value : (JSON.parse(JSON.stringify(value)) as T));
