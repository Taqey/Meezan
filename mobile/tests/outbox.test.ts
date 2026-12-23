import type { HomeDto } from '@meezan/core/contracts/money/HomeDto';
import { api } from '@/lib/apiClient';
import { cairoToday } from '@/lib/dates/cairoToday';
import { mockServer } from '@/lib/mock/mockTransport';
import { outboxStorage } from '@/lib/offline/outboxStorage';
import { useOutbox } from '@/lib/offline/outboxStore';
import { useSession } from '@/lib/session/sessionStore';

const expense = (clientId: string, amount = 85) => ({ clientId, amount, categoryId: 105, on: cairoToday() });

beforeEach(() => {
  mockServer.delay = 0;
  mockServer.offline = false;
  mockServer.failNext = 0;
  mockServer.use('over');
  useOutbox.getState().clear();
  useSession.getState().save({ accessToken: 'a', refreshToken: 'r', expiresAt: '2099-01-01T00:00:00Z' });
});

describe('expense outbox', () => {
  it('sends at once when there is a network', async () => {
    const before = (await api.get<HomeDto>('/home')).inHand;
    const result = await useOutbox.getState().add(expense('one'));
    expect(result?.inHand).toBe(before - 85);
    expect(useOutbox.getState().waiting).toHaveLength(0);
  });

  it('keeps the expense on the phone without a network and sends it later', async () => {
    mockServer.offline = true;
    await expect(useOutbox.getState().add(expense('two'))).resolves.toBeUndefined();
    expect(outboxStorage.list()).toHaveLength(1);
    mockServer.offline = false;
    await expect(useOutbox.getState().flush()).resolves.toBe(1);
    expect(outboxStorage.list()).toHaveLength(0);
    expect(mockServer.read().expenses.filter((x) => x.clientId === 'two')).toHaveLength(1);
  });

  it('never records the same expense twice', async () => {
    await useOutbox.getState().add(expense('three'));
    await useOutbox.getState().add(expense('three'));
    expect(mockServer.read().expenses.filter((x) => x.clientId === 'three')).toHaveLength(1);
  });

  it('keeps waiting when the server has a problem', async () => {
    mockServer.failNext = 1;
    await expect(useOutbox.getState().add(expense('four'))).resolves.toBeUndefined();
    expect(useOutbox.getState().waiting).toHaveLength(1);
  });

  it('shares one round between callers', async () => {
    mockServer.offline = true;
    await useOutbox.getState().add(expense('five'));
    mockServer.offline = false;
    mockServer.calls.length = 0;
    await Promise.all([useOutbox.getState().flush(), useOutbox.getState().flush()]);
    expect(mockServer.calls.filter((c) => c.method === 'POST')).toHaveLength(1);
  });
});
