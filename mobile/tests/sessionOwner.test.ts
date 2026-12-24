import { api } from '@/lib/apiClient';
import { cairoToday } from '@/lib/dates/cairoToday';
import { mockServer } from '@/lib/mock/mockTransport';
import { useOutbox } from '@/lib/offline/outboxStore';
import { useReturnPath } from '@/lib/session/returnPathStore';
import { useSession } from '@/lib/session/sessionStore';
import { userIdOf } from '@/lib/session/userIdOf';

const token = (sub: string) => `h.${btoa(JSON.stringify({ sub }))}.s`;
const signIn = (sub: string) => useSession.getState().save({ accessToken: token(sub), refreshToken: `r-${sub}`, expiresAt: '2099-01-01T00:00:00Z' });
const expense = (clientId: string) => ({ clientId, amount: 85, categoryId: 105, on: cairoToday() });
const posts = () => mockServer.calls.filter((c) => c.method === 'POST' && c.path === '/money/expenses').length;

beforeEach(() => {
  mockServer.delay = 0;
  mockServer.offline = false;
  mockServer.calls.length = 0;
  signIn('mona');
  useOutbox.getState().clear();
});

describe('unsent expenses belong to one user', () => {
  it('reads the user from the token', () => {
    expect(userIdOf({ accessToken: token('u-1'), refreshToken: '', expiresAt: '' })).toBe('u-1');
    expect(userIdOf({ accessToken: 'not a token', refreshToken: '', expiresAt: '' })).toBeNull();
  });

  it('never shows or sends them from another account on the same phone', async () => {
    mockServer.offline = true;
    await useOutbox.getState().add(expense('hers'));
    useSession.getState().save(null);
    expect(useOutbox.getState().waiting).toHaveLength(0);
    mockServer.offline = false;
    mockServer.calls.length = 0;
    signIn('ali');
    expect(useOutbox.getState().waiting).toHaveLength(0);
    await useOutbox.getState().flush();
    expect(posts()).toBe(0);
    signIn('mona');
    expect(useOutbox.getState().waiting.map((x) => x.clientId)).toEqual(['hers']);
    await expect(useOutbox.getState().flush()).resolves.toBe(1);
    expect(posts()).toBe(1);
  });

  it('keeps them when the session ends because the refresh was refused', async () => {
    mockServer.offline = true;
    await useOutbox.getState().add(expense('kept'));
    mockServer.offline = false;
    mockServer.endSession = true;
    await expect(api.get('/home')).rejects.toMatchObject({ status: 401 });
    mockServer.endSession = false;
    expect(useSession.getState()).toMatchObject({ status: 'out', ended: 'expired' });
    signIn('mona');
    expect(useOutbox.getState().waiting.map((x) => x.clientId)).toEqual(['kept']);
  });
});

describe('the page to return to', () => {
  it('is used once, and only for pages inside the app', () => {
    useReturnPath.getState().remember('/budget');
    expect(useReturnPath.getState().take()).toBe('/budget');
    expect(useReturnPath.getState().take()).toBeNull();
    useReturnPath.getState().remember('https://example.com');
    expect(useReturnPath.getState().take()).toBeNull();
  });
});
