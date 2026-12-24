import type { EmergencyDto } from '@meezan/core/contracts/assistant/EmergencyDto';
import type { HomeDto } from '@meezan/core/contracts/money/HomeDto';
import type { MoneyWriteResultDto } from '@meezan/core/contracts/money/MoneyWriteResultDto';
import { act, renderHook } from '@testing-library/react-native';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import type { ReactNode } from 'react';
import { addMonths } from '@meezan/core/money/dates/addMonths';
import { useHomeNumbers } from '@/features/home/hooks/useHomeNumbers';
import { api } from '@/lib/apiClient';
import { cairoToday } from '@/lib/dates/cairoToday';
import { monthIndex } from '@/lib/dates/monthIndex';
import { mockServer } from '@/lib/mock/mockTransport';
import { debtBody } from '@/lib/money/debtBody';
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
  await api.post('/money/emergency/transfer', { amount: 1600 });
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

const commit = (body: object) => api.post<{ id: number }>('/money/commitments', { type: 'mobile', amount: 1500, everyMonths: 1, nextDue: cairoToday(), dueDayKnown: true, alreadyReserved: 0, paymentsLeft: 8, ...body });
const tasks = async () => (await home()).division?.tasks.map((x) => [x.type, x.kind, x.isDone]);

it('keeps what is done in its place until the month ends, and takes it back exactly', async () => {
  await receive(20000);
  const phone = await commit({});
  await commit({ type: 'school', amount: 15000, everyMonths: 12, nextDue: addMonths(cairoToday(), 6), paymentsLeft: 3 });
  const before = await home();
  expect(await tasks()).toEqual([['mobile', 'pay', false], ['school', 'setAside', false]]);
  await api.post(`/money/commitments/${phone.id}/payment`);
  expect(await tasks()).toEqual([['mobile', 'pay', true], ['school', 'setAside', false]]);
  expect((await home()).inHand).toBe(18500);
  await api.delete(`/money/commitments/${phone.id}/payment`);
  expect((await home()).division).toEqual(before.division);
});

it('never counts borrowed money or the emergency fund as income', async () => {
  await receive(8000);
  await api.put('/money/emergency', { amount: 2000 });
  await api.post('/money/cover', { from: 'emergency', amount: 500 });
  const { id } = await api.post<MoneyWriteResultDto>('/money/cover', { from: 'borrow', amount: 3000, debt: debtBody('person', { amount: 3000 }, cairoToday()) });
  const now = await home();
  expect([now.inHand, now.limits.income, now.division?.tasks.length, now.division?.emergency?.amount, now.division?.emergency?.taken]).toEqual([11500, 8000, 0, 0, 500]);
  await api.delete(`/money/movements/${id}`);
  expect((await home()).inHand).toBe(8500);
});

it('writes a debt from a few answers, or as one payment next month', () => {
  expect(debtBody('person', { amount: 900, terms: 'later' }, '2026-12-24')).toMatchObject({ type: 'borrowed', amount: 900, everyMonths: 0, nextDue: '2027-01-24', paymentsLeft: 1 });
  expect(debtBody('card', { amount: 1000, terms: 'now', left: 3, rate: 30, next: monthIndex('2027-02-01'), day: 5 }, '2026-12-24')).toMatchObject({ type: 'creditCard', amount: 334, everyMonths: 1, nextDue: '2027-02-05', dueDayKnown: true, paymentsLeft: 3, yearlyRate: 30 });
  expect(debtBody('loan', { amount: 6000, terms: 'now', every: 1, repay: 1100, left: 6, next: monthIndex('2027-01-01'), day: 0 }, '2026-12-24')).toMatchObject({ amount: 1100, cashPrice: 6000, paymentsTotal: 6, dueDayKnown: false });
  expect(debtBody('savings', { amount: 1 }, '2026-12-24')).toBeUndefined();
});
