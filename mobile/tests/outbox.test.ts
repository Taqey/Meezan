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
  mockServer.refuseNext = 0;
  mockServer.use('over');
  useSession.getState().save({ accessToken: `h.${btoa('{"sub":"mona"}')}.s`, refreshToken: 'r', expiresAt: '2099-01-01T00:00:00Z' });
  useOutbox.getState().clear();
});

describe('expense outbox', () => {
  it('sends at once when there is a network', async () => {
    const before = (await api.get<HomeDto>('/home')).inHand;
    const { result } = await useOutbox.getState().add(expense('one'));
    expect(result?.inHand).toBe(before - 85);
    expect(useOutbox.getState().waiting).toHaveLength(0);
  });

  it('keeps the expense on the phone without a network and sends it later', async () => {
    mockServer.offline = true;
    await expect(useOutbox.getState().add(expense('two'))).resolves.toEqual({ saved: false });
    expect(outboxStorage.list('mona')).toHaveLength(1);
    mockServer.offline = false;
    await expect(useOutbox.getState().flush()).resolves.toBe(1);
    expect(outboxStorage.list('mona')).toHaveLength(0);
    expect(mockServer.read().expenses.filter((x) => x.clientId === 'two')).toHaveLength(1);
  });

  it('never records the same expense twice', async () => {
    await useOutbox.getState().add(expense('three'));
    await useOutbox.getState().add(expense('three'));
    expect(mockServer.read().expenses.filter((x) => x.clientId === 'three')).toHaveLength(1);
  });

  it('keeps waiting when the server has a problem', async () => {
    mockServer.failNext = 1;
    await expect(useOutbox.getState().add(expense('four'))).resolves.toEqual({ saved: false });
    expect(useOutbox.getState().waiting).toHaveLength(1);
  });

  it('sends an expense once when saving and syncing start together', async () => {
    mockServer.calls.length = 0;
    const saving = useOutbox.getState().add(expense('both'));
    const syncing = useOutbox.getState().flush();
    const [saved] = await Promise.all([saving, syncing]);
    expect(saved.saved).toBe(true);
    expect(mockServer.calls.filter((c) => c.method === 'POST')).toHaveLength(1);
    expect(useOutbox.getState().waiting).toHaveLength(0);
  });

  it('takes a 409 for its own id as already saved', async () => {
    mockServer.refuseNext = 409;
    await expect(useOutbox.getState().add(expense('mine'))).resolves.toEqual({ saved: true });
    expect(outboxStorage.list('mona')).toHaveLength(0);
  });

  it('gives up on an expense the server refuses, and says so', async () => {
    mockServer.refuseNext = 422;
    await expect(useOutbox.getState().add(expense('bad'))).rejects.toMatchObject({ status: 422 });
    expect(outboxStorage.list('mona')).toHaveLength(0);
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
