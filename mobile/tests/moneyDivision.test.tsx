import type { EmergencyDto } from '@meezan/core/contracts/assistant/EmergencyDto';
import type { HomeDto } from '@meezan/core/contracts/money/HomeDto';
import type { MoneyWriteResultDto } from '@meezan/core/contracts/money/MoneyWriteResultDto';
import { act, renderHook } from '@testing-library/react-native';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import type { ReactNode } from 'react';
import { useHomeNumbers } from '@/features/home/hooks/useHomeNumbers';
import { api } from '@/lib/apiClient';
import { mockServer } from '@/lib/mock/mockTransport';
import { useOutbox } from '@/lib/offline/outboxStore';
import { useSession } from '@/lib/session/sessionStore';

const home = () => api.get<HomeDto>('/home');
const parts = ({ division: d }: HomeDto) => [d?.reserved, d?.emergency?.amount, d?.emergency?.moved, d?.left];
const client = new QueryClient();
const wrapper = ({ children }: { children: ReactNode }) => <QueryClientProvider client={client}>{children}</QueryClientProvider>;
const receive = (amount: number, kind = 'salary') => api.post<MoneyWriteResultDto>('/money/payments', { clientId: `${kind}-${amount}`, kind, amount, on: new Date().toISOString().slice(0, 10), destination: 'keep' });

beforeEach(() => {
  mockServer.delay = 0;
  mockServer.use('new');
  useSession.getState().save({ accessToken: `h.${btoa('{"sub":"mona"}')}.s`, refreshToken: 'r', expiresAt: '2099-01-01T00:00:00Z' });
});
afterEach(() => { useOutbox.setState({ waiting: [] }); client.clear(); });

it('divides nothing before money is recorded, then everything that arrived', async () => {
  expect((await home()).division).toBeUndefined();
  expect((await receive(8000)).inHand).toBe(8000);
  expect(parts(await home())).toEqual([0, 1600, 0, 6400]);
});

it('names the same amount on home, in the assistant and on the emergency page, and only once a month', async () => {
  await receive(8000);
  const [h, fund] = [await home(), await api.get<EmergencyDto>('/assistant/emergency')];
  expect([h.nextStep.code, h.nextStep.amount, fund.suggestedTransfer]).toEqual(['fillEmergency', 1600, 1600]);
  await api.post('/money/savings/transfer', { amount: 1600 });
  expect(parts(await home())).toEqual([0, 0, 1600, 6400]);
  expect((await home()).nextStep.code).not.toBe('fillEmergency');
  await receive(1000, 'bonus');
  expect(parts(await home())).toEqual([0, 200, 1600, 7200]);
});

it('takes expenses that wait on the phone from the month first, then from the emergency part', async () => {
  await receive(8000);
  const data = await home();
  const wait = (amount: number) => act(() => useOutbox.setState({ waiting: [{ clientId: 'w', amount, categoryId: 1, on: data.period.start }] as never }));
  const { result } = await renderHook(() => useHomeNumbers(data), { wrapper });
  await wait(1000);
  expect([result.current.inHand, result.current.division?.emergency?.amount, result.current.division?.left]).toEqual([7000, 1600, 5400]);
  await wait(7000);
  expect([result.current.division?.emergency?.amount, result.current.division?.left, result.current.division?.emergency?.facts.at(-1)]).toEqual([1000, 0, 'spent']);
  await wait(8200);
  expect([result.current.inHand, result.current.division?.left, result.current.toCover]).toEqual([-200, -200, 200]);
});
