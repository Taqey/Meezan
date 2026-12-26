import type { SessionDto } from '@meezan/core/contracts/account/SessionDto';
import { createApi } from '@/lib/api/createApi';
import { useLock } from '@/lib/lock/lockStore';
import { useSession } from '@/lib/session/sessionStore';
import { userKv } from '@/lib/session/userKv';

const signIn = (sub: string) => useSession.getState().save({ accessToken: `h.${btoa(JSON.stringify({ sub }))}.s`, refreshToken: 'r', expiresAt: '2099-01-01T00:00:00Z' });

describe('what stays on the phone', () => {
  it('belongs to the person who wrote it', () => {
    signIn('mona');
    userKv.set('note', '1');
    signIn('ali');
    expect(userKv.get('note')).toBeNull();
    signIn('mona');
    expect(userKv.get('note')).toBe('1');
  });

  it('is removed with the account', () => {
    signIn('mona');
    userKv.keep('kept', () => undefined);
    userKv.set('kept', '1');
    userKv.forget();
    expect(userKv.get('kept')).toBeNull();
  });

  it('clears cache keys on OTA/build stamp change without touching user preferences', () => {
    signIn('mona');
    const reloadCache = jest.fn();
    userKv.keep('prefFlag', () => undefined);
    userKv.keep('derivedCache', reloadCache, { cache: true });
    userKv.set('prefFlag', 'keep-me');
    userKv.set('derivedCache', 'stale-v1');

    expect(userKv.syncCacheStamp('ota-2026-12-26-a')).toBe(true);
    expect(userKv.get('derivedCache')).toBeNull();
    expect(userKv.get('prefFlag')).toBe('keep-me');
    expect(reloadCache).toHaveBeenCalledTimes(1);

    userKv.set('derivedCache', 'fresh-v2');
    expect(userKv.syncCacheStamp('ota-2026-12-26-a')).toBe(false);
    expect(userKv.get('derivedCache')).toBe('fresh-v2');

    expect(userKv.syncCacheStamp('ota-2026-12-26-b')).toBe(true);
    expect(userKv.get('derivedCache')).toBeNull();
    expect(userKv.get('prefFlag')).toBe('keep-me');
  });

  it('never asks one person for the PIN of another', async () => {
    signIn('mona');
    await useLock.getState().turnOn('123456', false);
    signIn('mona');
    expect(useLock.getState().enabled).toBe(true);
    signIn('ali');
    await new Promise((done) => setTimeout(done, 0));
    expect(useLock.getState().enabled).toBe(false);
  });
});

describe('a refresh that does not work', () => {
  const old: SessionDto = { accessToken: 'a', refreshToken: 'r', expiresAt: '2000-01-01T00:00:00Z' };
  const setup = (status: number) => {
    const onSession = jest.fn();
    const api = createApi({ transport: async () => ({ status, body: {} }), lang: () => 'ar', session: () => old, onSession, onNeedsDetails: () => undefined, onReach: () => undefined });
    return { api, onSession };
  };

  it('ends the session only when the token is refused', async () => {
    const refused = setup(401);
    await expect(refused.api.get('/home')).rejects.toMatchObject({ status: 401 });
    expect(refused.onSession).toHaveBeenCalledWith(null);
  });

  it('keeps the session when the server is busy or broken', async () => {
    for (const status of [429, 500, 503]) {
      const broken = setup(status);
      await expect(broken.api.get('/home')).rejects.toMatchObject({ status });
      expect(broken.onSession).not.toHaveBeenCalled();
    }
  });
});
