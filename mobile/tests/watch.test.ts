import { useOutbox } from '@/lib/offline/outboxStore';
import { api } from '@/lib/apiClient';
import { mockServer } from '@/lib/mock/mockTransport';
import { useSession } from '@/lib/session/sessionStore';
import { isOldPrice } from '@/features/markets/hooks/isOldPrice';

it('treats a price as old after seven days', () => {
  expect(isOldPrice('2026-12-17', '2026-12-24')).toBe(false);
  expect(isOldPrice('2026-12-16', '2026-12-24')).toBe(true);
  expect(isOldPrice(undefined, '2026-12-24')).toBe(false);
});

it('names what was wrong when two-step verification is turned off', async () => {
  mockServer.delay = 0;
  mockServer.use('year');
  useSession.getState().save({ accessToken: `h.${btoa('{"sub":"mona"}')}.s`, refreshToken: 'r', expiresAt: '2099-01-01T00:00:00Z' });
  expect(useOutbox.getState().waiting).toHaveLength(0);
  await expect(api.post('/auth/2fa/disable', { password: 'wrong', code: '123456' })).rejects.toMatchObject({ code: 'wrongPassword' });
  await expect(api.post('/auth/2fa/disable', { password: 'right', code: '000000' })).rejects.toMatchObject({ code: 'wrongCode' });
});
