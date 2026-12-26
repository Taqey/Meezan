import { renderHook } from '@testing-library/react-native';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import type { ReactNode } from 'react';
import { useMoneyInQuestions } from '@/features/home/hooks/useMoneyInQuestions';

const wrap = () => {
  const client = new QueryClient({ defaultOptions: { queries: { retry: false } } });
  return ({ children }: { children: ReactNode }) => <QueryClientProvider client={client}>{children}</QueryClientProvider>;
};

describe('deficit coverage in useMoneyInQuestions', () => {
  it('skips destination question when bonus amount is within current deficit', async () => {
    const { result } = await renderHook(() => useMoneyInQuestions(0, [], 0, 10000, 2000), { wrapper: wrap() });
    const questions = result.current({ source: 'bonus', amount: 1500 });
    expect(questions.map((q) => q.key)).toEqual(['source', 'amount']);
  });

  it('asks destination with remainder note when bonus exceeds current deficit', async () => {
    const { result } = await renderHook(() => useMoneyInQuestions(0, [], 0, 10000, 2000), { wrapper: wrap() });
    const questions = result.current({ source: 'bonus', amount: 3500 });
    expect(questions.map((q) => q.key)).toEqual(['source', 'amount', 'destination']);
    expect(questions[2]?.note).toBeTruthy();
  });

  it('asks destination normally when there is no deficit', async () => {
    const { result } = await renderHook(() => useMoneyInQuestions(0, [], 0, 10000, 0), { wrapper: wrap() });
    const questions = result.current({ source: 'other', amount: 1000 });
    expect(questions.map((q) => q.key)).toEqual(['source', 'amount', 'destination']);
    expect(questions[2]?.note).toBeUndefined();
  });
});
